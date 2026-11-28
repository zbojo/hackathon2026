import { Component, input } from '@angular/core';
import { DatePipe } from '@angular/common';
import { LabResult } from '../../../../core/models/patient-case';
import { formatReferenceRange, isOutOfRange } from './reference-range';

@Component({
  selector: 'app-lab-table',
  imports: [DatePipe],
  templateUrl: './lab-table.html',
  styleUrl: './lab-table.scss',
})
export class LabTable {
  readonly labs = input.required<LabResult[]>();

  protected readonly isOutOfRange = isOutOfRange;
  protected readonly formatReferenceRange = formatReferenceRange;
}
