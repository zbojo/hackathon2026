import { HypothesisKind } from '../../core/models/case-analysis';

export const HYPOTHESIS_KIND_LABELS: Record<HypothesisKind, string> = {
  adverseEffect: 'Adverse drug effect',
  cascade: 'Prescribing cascade',
  interaction: 'Drug–drug interaction',
  burden: 'Cumulative burden',
  unreportedSubstance: 'Unreported substance',
  disease: 'Disease',
};
