import { Component, input, output } from '@angular/core';
import { FormArray, ReactiveFormsModule } from '@angular/forms';
import { AutocompleteInput } from '../../../../shared/autocomplete-input/autocomplete-input';
import {
  AutocompleteOption,
  AutocompleteSearch,
} from '../../../../shared/autocomplete-input/autocomplete-option';
import { ServerErrors, fieldError } from '../../field-error';
import { MedicationForm } from '../../scenario-form';

@Component({
  selector: 'app-medication-rows',
  imports: [ReactiveFormsModule, AutocompleteInput],
  templateUrl: './medication-rows.html',
  styleUrl: '../rows.scss',
})
export class MedicationRows {
  readonly rows = input.required<FormArray<MedicationForm>>();
  readonly searchDrugs = input.required<AutocompleteSearch>();
  readonly serverErrors = input<ServerErrors>({});
  readonly submitted = input(false);
  readonly add = output<void>();
  readonly remove = output<number>();

  protected error(row: MedicationForm, index: number, field: keyof MedicationForm['controls']) {
    return fieldError(
      row.controls[field],
      `medications[${index}].${field}`,
      this.serverErrors(),
      this.submitted(),
    );
  }

  protected pickDrug(row: MedicationForm, option: AutocompleteOption | null): void {
    row.patchValue({ drugId: option?.value ?? '', drug: option?.label ?? '' });
    row.controls.drugId.markAsTouched();
  }
}
