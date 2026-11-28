import { TimelineEvent } from '../../../../core/models/patient-case';
import { sortChronologically } from './sort-chronologically';

describe('sortChronologically', () => {
  it('puts the oldest event first and keeps same-day order', () => {
    const events: TimelineEvent[] = [
      {
        date: '2026-02-14',
        type: 'symptom',
        description: 'Ankle swelling',
        term: 'Oedema peripheral',
      },
      { date: '2026-02-14', type: 'prescription', description: 'Furosemide started', term: null },
      { date: '2026-01-10', type: 'prescription', description: 'Amlodipine started', term: null },
    ];

    expect(sortChronologically(events).map((e) => e.description)).toEqual([
      'Amlodipine started',
      'Ankle swelling',
      'Furosemide started',
    ]);
  });
});
