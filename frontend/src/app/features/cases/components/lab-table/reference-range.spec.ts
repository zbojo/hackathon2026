import { LabResult } from '../../../../core/models/patient-case';
import { formatReferenceRange, isOutOfRange } from './reference-range';

function lab(value: number, referenceLow: number | null, referenceHigh: number | null): LabResult {
  return {
    date: '2026-03-20',
    name: 'Potassium',
    value,
    unit: 'mmol/L',
    referenceLow,
    referenceHigh,
  };
}

describe('isOutOfRange', () => {
  it('flags values below the lower limit', () => {
    expect(isOutOfRange(lab(3.0, 3.5, 5.1))).toBe(true);
  });

  it('flags values above the upper limit', () => {
    expect(isOutOfRange(lab(5.5, 3.5, 5.1))).toBe(true);
  });

  it('accepts values inside the range, including the limits', () => {
    expect(isOutOfRange(lab(3.5, 3.5, 5.1))).toBe(false);
  });

  it('ignores a missing limit', () => {
    expect(isOutOfRange(lab(1, null, 5))).toBe(false);
  });
});

describe('formatReferenceRange', () => {
  it('shows both limits', () => {
    expect(formatReferenceRange(lab(4, 3.5, 5.1))).toBe('3.5–5.1');
  });

  it('shows an upper limit only', () => {
    expect(formatReferenceRange(lab(4, null, 5))).toBe('< 5');
  });

  it('shows a dash when there is no range', () => {
    expect(formatReferenceRange(lab(4, null, null))).toBe('—');
  });
});
