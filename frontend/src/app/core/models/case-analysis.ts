export type HypothesisKind =
  'disease' | 'adverseEffect' | 'cascade' | 'interaction' | 'burden' | 'unreportedSubstance';

export type HypothesisStatus = 'confirmed' | 'rejected' | 'open';

export type EvidenceSource =
  'timeline' | 'SIDER' | 'DDInter' | 'naranjo' | 'ACB' | 'toxidrome' | 'junior';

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
  /** 0 to 1. */
  score: number;
  suspectedDrugIds: string[];
  explainedFindings: string[];
  evidence: EvidenceStep[];
  rejectionReason: string | null;
  questionsForPatient: string[];
  /** May add to the confirmed cause rather than replace it; stays open so the doctor asks about it. */
  isContributingFactor: boolean;
  cascade: CascadeNode[] | null;
}

export interface ObviousHypothesis {
  title: string;
  /** Junior's confidence from 0 to 1; null when the backend runs without Claude. */
  confidence: number | null;
  reasoning: string | null;
}

export interface CaseAnalysis {
  obviousHypothesis: ObviousHypothesis;
  hypotheses: Hypothesis[];
  questionsForPatient: string[];
  /** House's closing verdict; null when the backend runs without Claude. */
  verdict: string | null;
  disclaimer: string;
}
