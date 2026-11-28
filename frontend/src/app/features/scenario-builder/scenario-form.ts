import { FormArray, FormControl, FormGroup, Validators } from '@angular/forms';
import { CreateCaseRequest } from '../../core/models/create-case-request';
import { Sex } from '../../core/models/case-summary';
import {
  LabResult,
  Medication,
  PatientCase,
  TimelineEvent,
  TimelineEventType,
} from '../../core/models/patient-case';

/** Same limit as the backend validator. */
export const MAX_AGE = 120;

export type MedicationForm = FormGroup<{
  drugId: FormControl<string>;
  drug: FormControl<string>;
  dose: FormControl<string>;
  start: FormControl<string>;
  end: FormControl<string>;
  reportedByPatient: FormControl<boolean>;
}>;

export type EventForm = FormGroup<{
  date: FormControl<string>;
  type: FormControl<TimelineEventType>;
  description: FormControl<string>;
  term: FormControl<string>;
}>;

export type LabForm = FormGroup<{
  date: FormControl<string>;
  name: FormControl<string>;
  value: FormControl<number | null>;
  unit: FormControl<string>;
  referenceLow: FormControl<number | null>;
  referenceHigh: FormControl<number | null>;
}>;

export type ScenarioForm = FormGroup<{
  title: FormControl<string>;
  age: FormControl<number | null>;
  sex: FormControl<Sex>;
  chiefComplaint: FormControl<string>;
  medications: FormArray<MedicationForm>;
  events: FormArray<EventForm>;
  labs: FormArray<LabForm>;
}>;

const text = (value = '', required = false) =>
  new FormControl(value, { nonNullable: true, validators: required ? Validators.required : [] });

const number = (value: number | null, required = false) =>
  new FormControl<number | null>(value, required ? Validators.required : []);

export function medicationForm(medication?: Medication): MedicationForm {
  return new FormGroup({
    drugId: text(medication?.drugId, true),
    drug: text(medication?.drug, true),
    dose: text(medication?.dose ?? ''),
    start: text(medication?.start, true),
    end: text(medication?.end ?? ''),
    reportedByPatient: new FormControl(medication?.reportedByPatient ?? true, {
      nonNullable: true,
    }),
  });
}

export function eventForm(event?: TimelineEvent): EventForm {
  return new FormGroup({
    date: text(event?.date, true),
    type: new FormControl<TimelineEventType>(event?.type ?? 'symptom', { nonNullable: true }),
    description: text(event?.description, true),
    term: text(event?.term ?? ''),
  });
}

export function labForm(lab?: LabResult): LabForm {
  return new FormGroup({
    date: text(lab?.date, true),
    name: text(lab?.name, true),
    value: number(lab?.value ?? null, true),
    unit: text(lab?.unit, true),
    referenceLow: number(lab?.referenceLow ?? null),
    referenceHigh: number(lab?.referenceHigh ?? null),
  });
}

/** An empty scenario, or a copy of an existing case to start from. */
export function scenarioForm(template?: PatientCase): ScenarioForm {
  return new FormGroup({
    title: text(template ? `Copy of ${template.title}` : '', true),
    age: new FormControl<number | null>(template?.age ?? null, [
      Validators.required,
      Validators.min(0),
      Validators.max(MAX_AGE),
    ]),
    sex: new FormControl<Sex>(template?.sex ?? 'female', { nonNullable: true }),
    chiefComplaint: text(template?.chiefComplaint, true),
    medications: new FormArray(
      template ? template.medications.map(medicationForm) : [medicationForm()],
    ),
    events: new FormArray(template ? template.events.map(eventForm) : [eventForm()]),
    labs: new FormArray(template ? template.labs.map(labForm) : []),
  });
}

/** Symptoms and lab findings are what the analysis reads; only they carry a term. */
export function takesTerm(type: TimelineEventType): boolean {
  return type === 'symptom' || type === 'lab';
}

export function toCreateCaseRequest(form: ScenarioForm): CreateCaseRequest {
  const value = form.getRawValue();
  return {
    title: value.title.trim(),
    age: value.age ?? 0,
    sex: value.sex,
    chiefComplaint: value.chiefComplaint.trim(),
    medications: value.medications.map((m) => ({
      drugId: m.drugId,
      drug: m.drug,
      dose: m.dose.trim() || null,
      start: m.start,
      end: m.end || null,
      reportedByPatient: m.reportedByPatient,
    })),
    events: value.events.map((e) => ({
      date: e.date,
      type: e.type,
      description: e.description.trim(),
      term: takesTerm(e.type) && e.term ? e.term : null,
    })),
    labs: value.labs.map((l) => ({
      date: l.date,
      name: l.name.trim(),
      value: l.value ?? 0,
      unit: l.unit.trim(),
      referenceLow: l.referenceLow,
      referenceHigh: l.referenceHigh,
    })),
  };
}
