import { Hypothesis, HypothesisStatus } from '../../core/models/case-analysis';
import { findConfirmed, orderForReveal } from './reveal-order';

function hypothesis(title: string, status: HypothesisStatus, score: number): Hypothesis {
  return {
    title,
    kind: 'disease',
    status,
    score,
    rejectionReason: null,
    evidence: [],
    suspectedDrugIds: [],
    explainedFindings: [],
    questionsForPatient: [],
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
