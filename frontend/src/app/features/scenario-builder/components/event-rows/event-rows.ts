import { Component, input, output } from '@angular/core';
import { FormArray, ReactiveFormsModule } from '@angular/forms';
import { TimelineEventType } from '../../../../core/models/patient-case';
import { AutocompleteInput } from '../../../../shared/autocomplete-input/autocomplete-input';
import {
  AutocompleteOption,
  AutocompleteSearch,
} from '../../../../shared/autocomplete-input/autocomplete-option';
import { ServerErrors, fieldError } from '../../field-error';
import { EventForm, takesTerm } from '../../scenario-form';

@Component({
  selector: 'app-event-rows',
  imports: [ReactiveFormsModule, AutocompleteInput],
  templateUrl: './event-rows.html',
  styleUrl: '../rows.scss',
})
export class EventRows {
  readonly rows = input.required<FormArray<EventForm>>();
  readonly searchTerms = input.required<AutocompleteSearch>();
  readonly serverErrors = input<ServerErrors>({});
  readonly submitted = input(false);
  readonly add = output<void>();
  readonly remove = output<number>();

  protected readonly types: TimelineEventType[] = ['symptom', 'lab', 'diagnosis', 'prescription'];
  protected readonly takesTerm = takesTerm;

  protected error(row: EventForm, index: number, field: keyof EventForm['controls']) {
    return fieldError(
      row.controls[field],
      `events[${index}].${field}`,
      this.serverErrors(),
      this.submitted(),
    );
  }

  protected pickTerm(row: EventForm, option: AutocompleteOption | null): void {
    row.controls.term.setValue(option?.value ?? '');
    if (option && !row.controls.description.value) {
      row.controls.description.setValue(option.label);
    }
  }
}
