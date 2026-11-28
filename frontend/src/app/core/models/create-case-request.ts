import { PatientCase } from './patient-case';

/** Body of POST /api/cases: a full case without the fields the server assigns. */
export type CreateCaseRequest = Omit<PatientCase, 'id' | 'isCustom'>;
