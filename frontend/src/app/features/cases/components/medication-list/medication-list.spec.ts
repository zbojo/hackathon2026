import { TestBed } from '@angular/core/testing';
import { Medication } from '../../../../core/models/patient-case';
import { MedicationList } from './medication-list';

const medications: Medication[] = [
  {
    drug: 'Amlodipine',
    drugId: 'amlodipine',
    dose: '10 mg',
    start: '2026-01-10',
    end: null,
    reportedByPatient: true,
  },
  {
    drug: 'Atropine eye drops',
    drugId: 'atropine',
    dose: '1 drop',
    start: '2026-03-02',
    end: null,
    reportedByPatient: false,
  },
];

describe('MedicationList', () => {
  it('highlights only the medications the patient did not report', () => {
    const fixture = TestBed.createComponent(MedicationList);
    fixture.componentRef.setInput('medications', medications);
    fixture.detectChanges();

    const unreported = (fixture.nativeElement as HTMLElement).querySelectorAll('.unreported');
    expect(unreported).toHaveLength(1);
    expect(unreported[0].textContent).toContain('Atropine eye drops');
  });
});
