import { PatientCase } from '../../core/models/patient-case';
import { scenarioForm, takesTerm, toCreateCaseRequest } from './scenario-form';

const template: PatientCase = {
  id: 'amlodipine-furosemide-cascade',
  title: 'Palpitations in a 78-year-old woman',
  age: 78,
  sex: 'female',
  chiefComplaint: 'Palpitations',
  isCustom: false,
  medications: [
    {
      drug: 'Amlodipine',
      drugId: 'amlodipine',
      dose: '10 mg',
      start: '2026-01-10',
      end: null,
      reportedByPatient: true,
    },
  ],
  events: [
    {
      date: '2026-02-14',
      type: 'symptom',
      description: 'Ankle swelling',
      term: 'Oedema peripheral',
    },
  ],
  labs: [
    {
      date: '2026-03-20',
      name: 'Potassium',
      value: 3,
      unit: 'mmol/L',
      referenceLow: 3.5,
      referenceHigh: 5.1,
    },
  ],
};

describe('scenarioForm', () => {
  it('starts with one empty medication and one empty event', () => {
    const form = scenarioForm();

    expect(form.controls.medications.length).toBe(1);
    expect(form.controls.events.length).toBe(1);
    expect(form.controls.labs.length).toBe(0);
    expect(form.valid).toBe(false);
  });

  it('copies a template case and marks the title as a copy', () => {
    const form = scenarioForm(template);

    expect(form.controls.title.value).toBe('Copy of Palpitations in a 78-year-old woman');
    expect(form.controls.medications.at(0).controls.drugId.value).toBe('amlodipine');
    expect(form.valid).toBe(true);
  });

  it('rejects an age above the limit', () => {
    const form = scenarioForm(template);
    form.controls.age.setValue(130);

    expect(form.controls.age.hasError('max')).toBe(true);
  });
});

describe('toCreateCaseRequest', () => {
  it('round-trips a template without the server-assigned fields', () => {
    const request = toCreateCaseRequest(scenarioForm(template));

    expect(request).toEqual({
      title: 'Copy of Palpitations in a 78-year-old woman',
      age: 78,
      sex: 'female',
      chiefComplaint: 'Palpitations',
      medications: template.medications,
      events: template.events,
      labs: template.labs,
    });
  });

  it('turns empty optional fields into null', () => {
    const form = scenarioForm(template);
    form.controls.medications.at(0).patchValue({ dose: '  ', end: '' });

    const request = toCreateCaseRequest(form);

    expect(request.medications[0].dose).toBeNull();
    expect(request.medications[0].end).toBeNull();
  });

  it('drops the term of events that do not take one', () => {
    const form = scenarioForm(template);
    form.controls.events.at(0).controls.type.setValue('diagnosis');

    expect(toCreateCaseRequest(form).events[0].term).toBeNull();
  });
});

describe('takesTerm', () => {
  it('is true only for symptoms and labs', () => {
    expect(takesTerm('symptom')).toBe(true);
    expect(takesTerm('lab')).toBe(true);
    expect(takesTerm('diagnosis')).toBe(false);
    expect(takesTerm('prescription')).toBe(false);
  });
});
