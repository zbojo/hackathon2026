import { Observable } from 'rxjs';

export interface AutocompleteOption {
  value: string;
  label: string;
  /** Extra text shown next to the label, for example an anticholinergic burden score. */
  hint?: string;
}

export type AutocompleteSearch = (text: string) => Observable<AutocompleteOption[]>;
