import { Hypothesis, HypothesisStatus } from '../../core/models/case-analysis';
import { findConfirmed, orderForReveal, selectForBoard } from './reveal-order';

function hypothesis(
  title: string,
  status: HypothesisStatus,
  score: number,
  kind: Hypothesis['kind'] = 'disease',
): Hypothesis {
  return {
    title,
    kind,
    status,
    score,
    rejectionReason: null,
    evidence: [],
    suspectedDrugIds: [],
    explainedFindings: [],
    questionsForPatient: [],
    isContributingFactor: false,
    cascade: null,
  };
}

describe('orderForReveal', () => {
  it('shows rejected first, then open, and the confirmed cause last', () => {
    const ordered = orderForReveal([
      hypothesis('confirmed', 'confirmed', 0.9),
      hypothesis('open', 'open', 0.4),
      hypothesis('rejected', 'rejected', 0.1),
    ]);

    expect(ordered.map((h) => h.title)).toEqual(['rejected', 'open', 'confirmed']);
  });

  it('orders by ascending score within the same status', () => {
    const ordered = orderForReveal([
      hypothesis('stronger', 'rejected', 0.3),
      hypothesis('weaker', 'rejected', 0.1),
    ]);

    expect(ordered.map((h) => h.title)).toEqual(['weaker', 'stronger']);
  });

  it('does not change the input array', () => {
    const input = [hypothesis('b', 'confirmed', 0.9), hypothesis('a', 'rejected', 0.1)];

    orderForReveal(input);

    expect(input[0].title).toBe('b');
  });
});

describe('findConfirmed', () => {
  it('returns the confirmed hypothesis with the highest score', () => {
    const confirmed = findConfirmed([
      hypothesis('low', 'confirmed', 0.5),
      hypothesis('high', 'confirmed', 0.8),
      hypothesis('rejected', 'rejected', 0.95),
    ]);

    expect(confirmed?.title).toBe('high');
  });

  it('returns null when nothing is confirmed', () => {
    expect(findConfirmed([hypothesis('open', 'open', 0.4)])).toBeNull();
  });
});

describe('selectForBoard', () => {
  it('keeps diseases and the confirmed cause, and drops weak drug ideas', () => {
    const selected = selectForBoard([
      hypothesis('heart failure', 'rejected', 0, 'disease'),
      hypothesis('cascade', 'confirmed', 0.9, 'cascade'),
      hypothesis('weak', 'rejected', 0.1, 'adverseEffect'),
    ]);

    expect(selected.map((h) => h.title)).toEqual(['heart failure', 'cascade']);
  });

  it('prefers open ideas that come with a question for the patient', () => {
    const asks = {
      ...hypothesis('liquorice', 'open', 0.3, 'unreportedSubstance'),
      questionsForPatient: ['Liquorice?'],
    };
    const selected = selectForBoard([
      hypothesis('a', 'open', 0.9, 'adverseEffect'),
      hypothesis('b', 'open', 0.8, 'adverseEffect'),
      asks,
    ]);

    expect(selected.map((h) => h.title)).toEqual(['a', 'liquorice']);
  });

  it('keeps only the four strongest rejected drug ideas', () => {
    const rejected = [0.9, 0.8, 0.7, 0.6, 0.5].map((score) =>
      hypothesis(`r${score}`, 'rejected', score, 'adverseEffect'),
    );

    const selected = selectForBoard(rejected);

    expect(selected.map((h) => h.title)).toEqual(['r0.9', 'r0.8', 'r0.7', 'r0.6']);
  });
});
