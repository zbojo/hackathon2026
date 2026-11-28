export type HypothesisKind =
  'cascade' | 'interaction' | 'burden' | 'unreportedSubstance' | 'disease';

export type HypothesisStatus = 'confirmed' | 'rejected' | 'open';

export type EvidenceSource = 'timeline' | 'SIDER' | 'FAERS' | 'naranjo' | 'DDInter' | 'ACB' | 'lab';

export interface EvidenceStep {
  step: string;
  source: EvidenceSource;
  reference: string | null;
}

export type CascadeNodeType = 'drug' | 'adverseEffect';

export interface CascadeNode {
  type: CascadeNodeType;
  label: string;
}

export interface Hypothesis {
  title: string;
  kind: HypothesisKind;
  status: HypothesisStatus;
  score: number;
  rejectionReason: string | null;
  evidence: EvidenceStep[];
  cascade: CascadeNode[] | null;
}

export interface ObviousHypothesis {
  title: string;
  confidence: number;
}

export interface CaseAnalysis {
  obviousHypothesis: ObviousHypothesis;
  hypotheses: Hypothesis[];
  questionsForPatient: string[];
  disclaimer: string;
}
