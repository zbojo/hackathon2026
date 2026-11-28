import { Component, input } from '@angular/core';
import { DatePipe } from '@angular/common';
import { Medication } from '../../../../core/models/patient-case';

@Component({
  selector: 'app-medication-list',
  imports: [DatePipe],
  templateUrl: './medication-list.html',
  styleUrl: './medication-list.scss',
})
export class MedicationList {
  readonly medications = input.required<Medication[]>();
}
