import { Component, computed, input } from '@angular/core';
import { PercentPipe } from '@angular/common';
import { Hypothesis } from '../../../../core/models/case-analysis';
import { HYPOTHESIS_KIND_LABELS } from '../../hypothesis-kind-label';

@Component({
  selector: 'app-hypothesis-note',
  imports: [PercentPipe],
  templateUrl: './hypothesis-note.html',
  styleUrl: './hypothesis-note.scss',
})
export class HypothesisNote {
  readonly hypothesis = input.required<Hypothesis>();

  protected readonly kindLabel = computed(() => HYPOTHESIS_KIND_LABELS[this.hypothesis().kind]);
}
