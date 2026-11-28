import { Hypothesis, HypothesisStatus } from '../../core/models/case-analysis';

/** Rejected ideas are crossed out first, open ones follow, the confirmed cause comes last. */
const REVEAL_RANK: Record<HypothesisStatus, number> = {
  rejected: 0,
  open: 1,
  confirmed: 2,
};

export function orderForReveal(hypotheses: readonly Hypothesis[]): Hypothesis[] {
  return [...hypotheses].sort(
    (a, b) => REVEAL_RANK[a.status] - REVEAL_RANK[b.status] || a.score - b.score,
  );
}

export function findConfirmed(hypotheses: readonly Hypothesis[]): Hypothesis | null {
  return orderForReveal(hypotheses.filter((h) => h.status === 'confirmed')).at(-1) ?? null;
}
