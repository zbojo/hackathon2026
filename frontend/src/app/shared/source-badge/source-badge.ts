import { Component, computed, input } from '@angular/core';
import { EvidenceSource } from '../../core/models/case-analysis';

const SOURCE_LABELS: Record<EvidenceSource, string> = {
  timeline: 'Timeline',
  SIDER: 'SIDER',
  FAERS: 'FAERS',
  naranjo: 'Naranjo',
  DDInter: 'DDInter',
  ACB: 'ACB scale',
  lab: 'Lab',
};

@Component({
  selector: 'app-source-badge',
  template: `<span class="badge" [attr.data-source]="source()" [title]="reference() ?? ''">{{
    label()
  }}</span>`,
  styleUrl: './source-badge.scss',
})
export class SourceBadge {
  readonly source = input.required<EvidenceSource>();
  readonly reference = input<string | null>(null);

  protected readonly label = computed(() => SOURCE_LABELS[this.source()]);
}
