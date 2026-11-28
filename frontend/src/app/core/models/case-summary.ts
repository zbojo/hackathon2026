export type Sex = 'female' | 'male';

export interface CaseSummary {
  id: string;
  title: string;
  age: number;
  sex: Sex;
  chiefComplaint: string;
}
