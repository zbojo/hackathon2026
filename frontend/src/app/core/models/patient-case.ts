import { CaseSummary } from './case-summary';

export interface Medication {
  drug: string;
  dose: string;
  start: string;
  end: string | null;
  reportedByPatient: boolean;
}

export type TimelineEventType = 'symptom' | 'lab' | 'diagnosis' | 'prescription';

export interface TimelineEvent {
  date: string;
  type: TimelineEventType;
  description: string;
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
