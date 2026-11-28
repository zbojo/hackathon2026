import { Component, inject, input } from '@angular/core';
import { rxResource } from '@angular/core/rxjs-interop';
import { RouterLink } from '@angular/router';
import { CasesService } from '../../../core/cases/cases.service';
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

  /** Bound from the `:id` route parameter. */
  readonly id = input.required<string>();

  protected readonly patientCase = rxResource({
    params: () => this.id(),
    stream: ({ params: id }) => this.casesService.getCase(id),
  });
}
