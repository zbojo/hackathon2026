import { CaseSummary } from './case-summary';

export interface Medication {
  /** As written in the record, for example "Atropine 1% eye drops". */
  drug: string;
  /** Knowledge-base id, for example "atropine". */
  drugId: string;
  dose: string | null;
  start: string;
  end: string | null;
  reportedByPatient: boolean;
}

export type TimelineEventType = 'symptom' | 'lab' | 'diagnosis' | 'prescription';

export interface TimelineEvent {
  date: string;
  type: TimelineEventType;
  description: string;
  /** MedDRA preferred term the analysis matches on; null when the event maps to none. */
  term: string | null;
}

export interface LabResult {
  date: string;
  name: string;
  value: number;
  unit: string;
  referenceLow: number | null;
  referenceHigh: number | null;
}

export interface PatientCase extends CaseSummary {
  medications: Medication[];
  events: TimelineEvent[];
  labs: LabResult[];
}
