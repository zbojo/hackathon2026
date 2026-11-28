export type Sex = 'female' | 'male';

export interface CaseSummary {
  id: string;
  title: string;
  age: number;
  sex: Sex;
  chiefComplaint: string;
  /** True for scenarios created in the app; only those can be deleted. */
  isCustom: boolean;
}
