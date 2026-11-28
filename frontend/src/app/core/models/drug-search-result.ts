export interface DrugSearchResult {
  /** Knowledge-base id the analysis matches on, for example "amlodipine". */
  id: string;
  name: string;
  /** 0 to 3 on the Anticholinergic Cognitive Burden scale. */
  anticholinergicBurden: number;
}
