import { Component, input, output } from '@angular/core';
import { FormArray, ReactiveFormsModule } from '@angular/forms';
import { ServerErrors, fieldError } from '../../field-error';
import { LabForm } from '../../scenario-form';

@Component({
  selector: 'app-lab-rows',
  imports: [ReactiveFormsModule],
  templateUrl: './lab-rows.html',
  styleUrl: '../rows.scss',
})
export class LabRows {
  readonly rows = input.required<FormArray<LabForm>>();
  readonly serverErrors = input<ServerErrors>({});
  readonly submitted = input(false);
  readonly add = output<void>();
  readonly remove = output<number>();

  protected error(row: LabForm, index: number, field: keyof LabForm['controls']) {
    return fieldError(
      row.controls[field],
      `labs[${index}].${field}`,
      this.serverErrors(),
      this.submitted(),
    );
  }
}
