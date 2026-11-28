import { Component, computed, effect, inject, input, signal } from '@angular/core';
import { HttpErrorResponse } from '@angular/common/http';
import { rxResource } from '@angular/core/rxjs-interop';
import { ReactiveFormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { map } from 'rxjs';
import { CasesService } from '../../core/cases/cases.service';
import { MyScenariosStore } from '../../core/cases/my-scenarios.store';
import { KnowledgeBaseService } from '../../core/knowledge-base/knowledge-base.service';
import { isValidationProblem } from '../../core/models/validation-problem';
import { AutocompleteSearch } from '../../shared/autocomplete-input/autocomplete-option';
import { EventRows } from './components/event-rows/event-rows';
import { LabRows } from './components/lab-rows/lab-rows';
import { MedicationRows } from './components/medication-rows/medication-rows';
import { ServerErrors, fieldError } from './field-error';
import {
  MAX_AGE,
  ScenarioForm,
  eventForm,
  labForm,
  medicationForm,
  scenarioForm,
  toCreateCaseRequest,
} from './scenario-form';

@Component({
  selector: 'app-scenario-builder-page',
  imports: [ReactiveFormsModule, RouterLink, MedicationRows, EventRows, LabRows],
  templateUrl: './scenario-builder-page.html',
  styleUrl: './scenario-builder-page.scss',
})
export class ScenarioBuilderPage {
  private readonly casesService = inject(CasesService);
  private readonly knowledgeBase = inject(KnowledgeBaseService);
  private readonly router = inject(Router);
  private readonly myScenarios = inject(MyScenariosStore);

  /** Bound from the `?from=` query parameter: the id of a case to copy. */
  readonly from = input<string>();

  protected readonly maxAge = MAX_AGE;
  protected readonly form = signal<ScenarioForm>(scenarioForm());
  protected readonly submitted = signal(false);
  protected readonly saving = signal(false);
  protected readonly saveFailed = signal(false);
  protected readonly serverErrors = signal<ServerErrors>({});

  /** Server messages about a whole list, for example "add at least one finding with a term". */
  protected readonly listErrors = computed(() =>
    Object.entries(this.serverErrors())
      .filter(([key]) => ['medications', 'events', 'labs'].includes(key))
      .flatMap(([, messages]) => messages),
  );

  protected readonly template = rxResource({
    params: () => this.from(),
    stream: ({ params: id }) => this.casesService.getCase(id),
  });

  protected readonly searchDrugs: AutocompleteSearch = (text) =>
    this.knowledgeBase.searchDrugs(text).pipe(
      map((drugs) =>
        drugs.map((drug) => ({
          value: drug.id,
          label: drug.name,
          hint: drug.anticholinergicBurden ? `ACB ${drug.anticholinergicBurden}` : undefined,
        })),
      ),
    );

  protected readonly searchTerms: AutocompleteSearch = (text) =>
    this.knowledgeBase
      .searchTerms(text)
      .pipe(map((terms) => terms.map((term) => ({ value: term, label: term }))));

  constructor() {
    effect(() => {
      const template = this.template.value();
      if (template) {
        this.form.set(scenarioForm(template));
      }
    });

    effect((onCleanup) => {
      const subscription = this.form().valueChanges.subscribe(() => this.serverErrors.set({}));
      onCleanup(() => subscription.unsubscribe());
    });
  }

  protected error(field: 'title' | 'age' | 'chiefComplaint'): string | null {
    return fieldError(this.form().controls[field], field, this.serverErrors(), this.submitted());
  }

  protected addMedication(): void {
    this.form().controls.medications.push(medicationForm());
  }

  protected addEvent(): void {
    this.form().controls.events.push(eventForm());
  }

  protected addLab(): void {
    this.form().controls.labs.push(labForm());
  }

  protected save(): void {
    const form = this.form();
    this.submitted.set(true);
    this.saveFailed.set(false);
    if (form.invalid) {
      form.markAllAsTouched();
      return;
    }

    this.saving.set(true);
    this.casesService.createCase(toCreateCaseRequest(form)).subscribe({
      next: (created) => {
        this.myScenarios.add(created.id);
        this.router.navigate(['/cases', created.id]);
      },
      error: (response: HttpErrorResponse) => {
        this.saving.set(false);
        if (isValidationProblem(response.error)) {
          this.serverErrors.set(response.error.errors);
        } else {
          this.saveFailed.set(true);
        }
      },
    });
  }
}
