import { Component, inject, input, signal } from '@angular/core';
import { rxResource } from '@angular/core/rxjs-interop';
import { Router, RouterLink } from '@angular/router';
import { CasesService } from '../../../core/cases/cases.service';
import { MyScenariosStore } from '../../../core/cases/my-scenarios.store';
import { EventTimeline } from '../components/event-timeline/event-timeline';
import { LabTable } from '../components/lab-table/lab-table';
import { MedicationList } from '../components/medication-list/medication-list';

@Component({
  selector: 'app-case-detail-page',
  imports: [RouterLink, MedicationList, EventTimeline, LabTable],
  templateUrl: './case-detail-page.html',
  styleUrl: './case-detail-page.scss',
})
export class CaseDetailPage {
  private readonly casesService = inject(CasesService);
  private readonly router = inject(Router);
  private readonly myScenarios = inject(MyScenariosStore);

  /** Bound from the `:id` route parameter. */
  readonly id = input.required<string>();

  protected readonly deleting = signal(false);
  protected readonly deleteFailed = signal(false);

  protected readonly patientCase = rxResource({
    params: () => this.id(),
    stream: ({ params: id }) => this.casesService.getCase(id),
  });

  protected delete(id: string): void {
    if (!confirm('Delete this scenario? This cannot be undone.')) {
      return;
    }
    this.deleting.set(true);
    this.deleteFailed.set(false);
    this.casesService.deleteCase(id).subscribe({
      next: () => {
        this.myScenarios.remove(id);
        this.router.navigate(['/']);
      },
      error: () => {
        this.deleting.set(false);
        this.deleteFailed.set(true);
      },
    });
  }
}
