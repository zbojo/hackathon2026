import { LabResult } from '../../../../core/models/patient-case';

export function isOutOfRange(lab: LabResult): boolean {
  const belowLow = lab.referenceLow !== null && lab.value < lab.referenceLow;
  const aboveHigh = lab.referenceHigh !== null && lab.value > lab.referenceHigh;
  return belowLow || aboveHigh;
}

export function formatReferenceRange({ referenceLow, referenceHigh }: LabResult): string {
  if (referenceLow !== null && referenceHigh !== null) {
    return `${referenceLow}–${referenceHigh}`;
  }
  if (referenceHigh !== null) {
    return `< ${referenceHigh}`;
  }
  if (referenceLow !== null) {
    return `> ${referenceLow}`;
  }
  return '—';
}
