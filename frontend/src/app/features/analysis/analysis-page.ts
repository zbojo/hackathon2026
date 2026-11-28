import { Component, computed, effect, inject, input, signal } from '@angular/core';
import { rxResource } from '@angular/core/rxjs-interop';
import { RouterLink } from '@angular/router';
import { CasesService } from '../../core/cases/cases.service';
import { CascadeGraph } from './components/cascade-graph/cascade-graph';
import { EvidenceChain } from './components/evidence-chain/evidence-chain';
import { HouseWhiteboard } from './components/house-whiteboard/house-whiteboard';
import { PatientQuestions } from './components/patient-questions/patient-questions';
import { findConfirmed, orderForReveal, selectForBoard } from './reveal-order';

/** Pause between two hypotheses appearing on the whiteboard; long enough to read the rejection. */
const REVEAL_INTERVAL_MS = 2500;

@Component({
  selector: 'app-analysis-page',
  imports: [RouterLink, HouseWhiteboard, EvidenceChain, CascadeGraph, PatientQuestions],
  templateUrl: './analysis-page.html',
  styleUrl: './analysis-page.scss',
})
export class AnalysisPage {
  private readonly casesService = inject(CasesService);

  /** Bound from the `:id` route parameter. */
  readonly id = input.required<string>();

  protected readonly patientCase = rxResource({
    params: () => this.id(),
    stream: ({ params: id }) => this.casesService.getCase(id),
  });

  protected readonly analysis = rxResource({
    params: () => this.id(),
    stream: ({ params: id }) => this.casesService.analyze(id),
  });

  private readonly orderedHypotheses = computed(() =>
    orderForReveal(selectForBoard(this.analysis.value()?.hypotheses ?? [])),
  );
  private readonly revealedCount = signal(0);
  private readonly replayRequests = signal(0);

  protected readonly visibleHypotheses = computed(() =>
    this.orderedHypotheses().slice(0, this.revealedCount()),
  );
  protected readonly revealFinished = computed(
    () => this.revealedCount() >= this.orderedHypotheses().length,
  );
  protected readonly confirmed = computed(() => findConfirmed(this.orderedHypotheses()));

  constructor() {
    effect((onCleanup) => {
      const total = this.orderedHypotheses().length;
      this.replayRequests();
      this.revealedCount.set(0);
      if (total === 0) {
        return;
      }
      const timer = setInterval(() => {
        const next = Math.min(this.revealedCount() + 1, total);
        this.revealedCount.set(next);
        if (next === total) {
          clearInterval(timer);
        }
      }, REVEAL_INTERVAL_MS);
      onCleanup(() => clearInterval(timer));
    });
  }

  protected showAll(): void {
    this.revealedCount.set(this.orderedHypotheses().length);
  }

  protected replay(): void {
    this.replayRequests.update((count) => count + 1);
  }
}
