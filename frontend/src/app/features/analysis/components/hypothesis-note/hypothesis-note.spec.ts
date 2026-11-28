import { TestBed } from '@angular/core/testing';
import { Hypothesis } from '../../../../core/models/case-analysis';
import { HypothesisNote } from './hypothesis-note';

const rejected: Hypothesis = {
  title: 'Viral infection',
  kind: 'disease',
  status: 'rejected',
  score: 0.1,
  rejectionReason: 'CRP is normal',
  evidence: [],
  suspectedDrugIds: [],
  explainedFindings: [],
  questionsForPatient: [],
  isContributingFactor: false,
  cascade: null,
};

function render(hypothesis: Hypothesis): HTMLElement {
  const fixture = TestBed.createComponent(HypothesisNote);
  fixture.componentRef.setInput('hypothesis', hypothesis);
  fixture.detectChanges();
  return fixture.nativeElement as HTMLElement;
}

describe('HypothesisNote', () => {
  it('crosses out a rejected hypothesis and shows the reason', () => {
    const element = render(rejected);

    expect(element.querySelector('.strike')).not.toBeNull();
    expect(element.querySelector('.reason')?.textContent).toContain('CRP is normal');
  });

  it('does not cross out the confirmed hypothesis', () => {
    const element = render({ ...rejected, status: 'confirmed', rejectionReason: null });

    expect(element.querySelector('.strike')).toBeNull();
    expect(element.querySelector('.reason')).toBeNull();
  });
});
