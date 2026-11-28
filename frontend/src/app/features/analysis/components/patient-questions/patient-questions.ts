import { Component, input } from '@angular/core';

@Component({
  selector: 'app-patient-questions',
  templateUrl: './patient-questions.html',
  styleUrl: './patient-questions.scss',
})
export class PatientQuestions {
  readonly questions = input.required<string[]>();
}
