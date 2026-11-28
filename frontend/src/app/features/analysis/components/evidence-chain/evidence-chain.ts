import { Component, input } from '@angular/core';
import { Hypothesis } from '../../../../core/models/case-analysis';
import { SourceBadge } from '../../../../shared/source-badge/source-badge';

@Component({
  selector: 'app-evidence-chain',
  imports: [SourceBadge],
  templateUrl: './evidence-chain.html',
  styleUrl: './evidence-chain.scss',
})
export class EvidenceChain {
  readonly hypothesis = input.required<Hypothesis>();
}
