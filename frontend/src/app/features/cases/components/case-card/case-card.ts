import { Component, input } from '@angular/core';
import { RouterLink } from '@angular/router';
import { CaseSummary } from '../../../../core/models/case-summary';

@Component({
  selector: 'app-case-card',
  imports: [RouterLink],
  templateUrl: './case-card.html',
  styleUrl: './case-card.scss',
})
export class CaseCard {
  readonly patientCase = input.required<CaseSummary>();
}
