import { CaseAnalysis } from '../models/case-analysis';
import { PatientCase } from '../models/patient-case';

export interface MockCase {
  patientCase: PatientCase;
  analysis: CaseAnalysis;
}

const DISCLAIMER = 'Decision support on synthetic data, not a medical diagnosis.';

const amlodipineCascade: MockCase = {
  patientCase: {
    id: 'amlodipine-furosemide-cascade',
    title: 'Palpitations and weakness in a 78-year-old woman',
    age: 78,
    sex: 'female',
    chiefComplaint: 'Palpitations, muscle weakness and swollen ankles',
    medications: [
      {
        drug: 'Amlodipine',
        dose: '10 mg once daily',
        start: '2026-01-10',
        end: null,
        reportedByPatient: true,
      },
      {
        drug: 'Furosemide',
        dose: '40 mg once daily',
        start: '2026-02-14',
        end: null,
        reportedByPatient: true,
      },
      {
        drug: 'Atorvastatin',
        dose: '20 mg once daily',
        start: '2023-05-02',
        end: null,
        reportedByPatient: true,
      },
      {
        drug: 'Paracetamol',
        dose: '500 mg as needed',
        start: '2025-11-01',
        end: null,
        reportedByPatient: true,
      },
    ],
    events: [
      { date: '2026-01-10', type: 'diagnosis', description: 'Hypertension, BP 168/94 mmHg' },
      { date: '2026-01-10', type: 'prescription', description: 'Amlodipine 10 mg started' },
      { date: '2026-02-14', type: 'symptom', description: 'Bilateral ankle swelling' },
      {
        date: '2026-02-14',
        type: 'diagnosis',
        description: 'Peripheral oedema, suspected heart failure',
      },
      { date: '2026-02-14', type: 'prescription', description: 'Furosemide 40 mg started' },
      { date: '2026-03-20', type: 'lab', description: 'Potassium 3.0 mmol/L (low)' },
      {
        date: '2026-03-28',
        type: 'symptom',
        description: 'Palpitations, muscle weakness, fatigue',
      },
      {
        date: '2026-03-28',
        type: 'lab',
        description: 'ECG: frequent ventricular ectopics, prominent U waves',
      },
      {
        date: '2026-03-29',
        type: 'lab',
        description: 'Echocardiogram: preserved ejection fraction',
      },
    ],
    labs: [
      {
        date: '2026-01-10',
        name: 'Potassium',
        value: 4.3,
        unit: 'mmol/L',
        referenceLow: 3.5,
        referenceHigh: 5.1,
      },
      {
        date: '2026-03-20',
        name: 'Potassium',
        value: 3.0,
        unit: 'mmol/L',
        referenceLow: 3.5,
        referenceHigh: 5.1,
      },
      {
        date: '2026-03-28',
        name: 'NT-proBNP',
        value: 110,
        unit: 'pg/mL',
        referenceLow: null,
        referenceHigh: 450,
      },
      {
        date: '2026-03-28',
        name: 'Creatine kinase',
        value: 95,
        unit: 'U/L',
        referenceLow: 26,
        referenceHigh: 192,
      },
    ],
  },
  analysis: {
    obviousHypothesis: { title: 'Heart failure with a new arrhythmia', confidence: 0.58 },
    hypotheses: [
      {
        title: 'Heart failure',
        kind: 'disease',
        status: 'rejected',
        score: 0.14,
        rejectionReason:
          'NT-proBNP is normal and the echocardiogram shows preserved ejection fraction; the oedema started five weeks after amlodipine.',
        evidence: [
          {
            step: 'NT-proBNP 110 pg/mL, below the 450 pg/mL cut-off',
            source: 'lab',
            reference: 'lab:NT-proBNP:2026-03-28',
          },
          {
            step: 'Echocardiogram: preserved ejection fraction',
            source: 'timeline',
            reference: 'event:lab:2026-03-29',
          },
        ],
        cascade: null,
      },
      {
        title: 'Primary cardiac arrhythmia',
        kind: 'disease',
        status: 'rejected',
        score: 0.18,
        rejectionReason:
          'Ventricular ectopics with U waves follow the potassium drop; the ECG pattern points to hypokalaemia, not a primary rhythm disorder.',
        evidence: [
          {
            step: 'Potassium 3.0 mmol/L eight days before the palpitations',
            source: 'lab',
            reference: 'lab:Potassium:2026-03-20',
          },
          {
            step: 'ECG shows prominent U waves',
            source: 'timeline',
            reference: 'event:lab:2026-03-28',
          },
        ],
        cascade: null,
      },
      {
        title: 'Atorvastatin and amlodipine interaction (myopathy)',
        kind: 'interaction',
        status: 'rejected',
        score: 0.09,
        rejectionReason:
          'Creatine kinase is normal and the combination has been stable for months; the weakness is explained by low potassium.',
        evidence: [
          {
            step: 'Atorvastatin + amlodipine listed as a minor interaction',
            source: 'DDInter',
            reference: 'atorvastatin|amlodipine',
          },
          {
            step: 'Creatine kinase 95 U/L, within range',
            source: 'lab',
            reference: 'lab:Creatine kinase:2026-03-28',
          },
        ],
        cascade: null,
      },
      {
        title: 'Unreported liquorice intake worsening the hypokalaemia',
        kind: 'unreportedSubstance',
        status: 'open',
        score: 0.41,
        rejectionReason: null,
        evidence: [
          {
            step: 'Low potassium together with blood pressure that stays high on treatment',
            source: 'lab',
            reference: 'lab:Potassium:2026-03-20',
          },
          {
            step: 'No liquorice, laxatives or supplements recorded; ask the patient',
            source: 'timeline',
            reference: null,
          },
        ],
        cascade: null,
      },
      {
        title: 'Prescribing cascade: amlodipine → ankle oedema → furosemide → hypokalaemia',
        kind: 'cascade',
        status: 'confirmed',
        score: 0.86,
        rejectionReason: null,
        evidence: [
          {
            step: 'Amlodipine 10 mg started on 10 January',
            source: 'timeline',
            reference: 'event:prescription:2026-01-10',
          },
          {
            step: 'Peripheral oedema is a common, dose-dependent effect of amlodipine',
            source: 'SIDER',
            reference: 'C0085649',
          },
          {
            step: 'Ankle swelling five weeks later was treated as a new disease with furosemide',
            source: 'timeline',
            reference: 'event:prescription:2026-02-14',
          },
          {
            step: 'Hypokalaemia is a labelled effect of furosemide',
            source: 'SIDER',
            reference: 'C0020621',
          },
          {
            step: 'Potassium fell from 4.3 to 3.0 mmol/L after furosemide',
            source: 'lab',
            reference: 'lab:Potassium:2026-03-20',
          },
          { step: 'Naranjo score 7 (probable)', source: 'naranjo', reference: null },
        ],
        cascade: [
          { type: 'drug', label: 'Amlodipine' },
          { type: 'adverseEffect', label: 'Ankle oedema' },
          { type: 'drug', label: 'Furosemide' },
          { type: 'adverseEffect', label: 'Hypokalaemia' },
          { type: 'adverseEffect', label: 'Palpitations, weakness' },
        ],
      },
    ],
    questionsForPatient: [
      'Did the ankle swelling start after the new blood pressure tablet?',
      'Do you eat liquorice sweets or drink liquorice or herbal teas?',
      'Do you take any laxatives, supplements or other medicines from the pharmacy?',
    ],
    disclaimer: DISCLAIMER,
  },
};

const atropineEyeDrops: MockCase = {
  patientCase: {
    id: 'atropine-eye-drops',
    title: 'Fever and agitation in a 7-year-old boy',
    age: 7,
    sex: 'male',
    chiefComplaint: 'Fever, flushed skin, agitation and a racing heart',
    medications: [
      {
        drug: 'Atropine 1% eye drops',
        dose: '1 drop in the right eye once daily',
        start: '2026-03-02',
        end: null,
        reportedByPatient: false,
      },
      {
        drug: 'Ibuprofen',
        dose: '200 mg once',
        start: '2026-03-04',
        end: '2026-03-04',
        reportedByPatient: true,
      },
    ],
    events: [
      {
        date: '2026-03-02',
        type: 'prescription',
        description: 'Atropine 1% eye drops started by the ophthalmologist for amblyopia',
      },
      { date: '2026-03-04', type: 'symptom', description: 'Fever 38.6 °C, flushed and dry skin' },
      {
        date: '2026-03-04',
        type: 'symptom',
        description: 'Agitation, confusion, dilated pupils, heart rate 142/min',
      },
      {
        date: '2026-03-04',
        type: 'symptom',
        description: 'Has not passed urine since the morning',
      },
      { date: '2026-03-04', type: 'diagnosis', description: 'Suspected viral infection' },
      { date: '2026-03-04', type: 'lab', description: 'CRP and white cell count within range' },
    ],
    labs: [
      {
        date: '2026-03-04',
        name: 'CRP',
        value: 3,
        unit: 'mg/L',
        referenceLow: null,
        referenceHigh: 5,
      },
      {
        date: '2026-03-04',
        name: 'White cell count',
        value: 8.1,
        unit: '10⁹/L',
        referenceLow: 4.5,
        referenceHigh: 13.5,
      },
    ],
  },
  analysis: {
    obviousHypothesis: { title: 'Viral infection', confidence: 0.62 },
    hypotheses: [
      {
        title: 'Viral infection',
        kind: 'disease',
        status: 'rejected',
        score: 0.11,
        rejectionReason:
          'CRP and white cell count are normal; dry skin, dilated pupils and urinary retention are not explained by an infection.',
        evidence: [
          { step: 'CRP 3 mg/L, within range', source: 'lab', reference: 'lab:CRP:2026-03-04' },
          {
            step: 'Dry skin and urinary retention despite fever',
            source: 'timeline',
            reference: 'event:symptom:2026-03-04',
          },
        ],
        cascade: null,
      },
      {
        title: 'Encephalitis',
        kind: 'disease',
        status: 'rejected',
        score: 0.07,
        rejectionReason:
          'No neck stiffness or focal signs, and the full symptom set matches the anticholinergic toxidrome better.',
        evidence: [
          {
            step: 'Confusion with mydriasis, dry skin and tachycardia',
            source: 'timeline',
            reference: 'event:symptom:2026-03-04',
          },
        ],
        cascade: null,
      },
      {
        title: 'Anticholinergic toxicity from atropine eye drops',
        kind: 'unreportedSubstance',
        status: 'confirmed',
        score: 0.87,
        rejectionReason: null,
        evidence: [
          {
            step: 'Atropine eye drops started two days before onset; not mentioned by the parents',
            source: 'timeline',
            reference: 'event:prescription:2026-03-02',
          },
          {
            step: 'Tachycardia, mydriasis, hyperthermia: anticholinergic triad',
            source: 'SIDER',
            reference: 'C0039231',
          },
          {
            step: 'Atropine has the highest anticholinergic burden score (3)',
            source: 'ACB',
            reference: 'atropine',
          },
          { step: 'Naranjo score 7 (probable)', source: 'naranjo', reference: null },
        ],
        cascade: null,
      },
    ],
    questionsForPatient: [
      'Is your child using any eye drops, and how exactly are they put in?',
      'Could your child have swallowed any medicine or eye drops?',
    ],
    disclaimer: DISCLAIMER,
  },
};

export const MOCK_CASES: readonly MockCase[] = [amlodipineCascade, atropineEyeDrops];
