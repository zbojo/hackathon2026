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

/** Weaker ideas than this are noise on the board; the API still returns them. */
const MIN_BOARD_SCORE = 0.3;
const MAX_REJECTED_ON_BOARD = 4;
const MAX_OPEN_ON_BOARD = 2;

/**
 * Keeps the board readable: every disease the doctors considered, the confirmed cause,
 * and only the strongest of the other drug ideas, preferring those that come with a question for the patient.
 */
export function selectForBoard(hypotheses: readonly Hypothesis[]): Hypothesis[] {
  const asksThePatient = (h: Hypothesis) => (h.questionsForPatient.length > 0 ? 1 : 0);
  const drugIdeas = hypotheses
    .filter((h) => h.kind !== 'disease' && h.status !== 'confirmed' && h.score >= MIN_BOARD_SCORE)
    .sort((a, b) => asksThePatient(b) - asksThePatient(a) || b.score - a.score);
  const strongest = (status: HypothesisStatus, limit: number) =>
    drugIdeas.filter((h) => h.status === status).slice(0, limit);

  const kept = new Set<Hypothesis>([
    ...hypotheses.filter((h) => h.kind === 'disease' || h.status === 'confirmed'),
    ...strongest('rejected', MAX_REJECTED_ON_BOARD),
    ...strongest('open', MAX_OPEN_ON_BOARD),
  ]);
  return hypotheses.filter((h) => kept.has(h));
}
