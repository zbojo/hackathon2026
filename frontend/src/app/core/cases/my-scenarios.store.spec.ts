import { TestBed } from '@angular/core/testing';
import { MyScenariosStore } from './my-scenarios.store';

describe('MyScenariosStore', () => {
  beforeEach(() => localStorage.clear());

  it('remembers added ids across instances', () => {
    TestBed.inject(MyScenariosStore).add('custom-a');

    TestBed.resetTestingModule();

    expect(TestBed.inject(MyScenariosStore).ids()).toEqual(['custom-a']);
  });

  it('forgets removed ids', () => {
    const store = TestBed.inject(MyScenariosStore);
    store.add('custom-a');
    store.add('custom-b');

    store.remove('custom-a');

    expect(store.ids()).toEqual(['custom-b']);
  });

  it('ignores unreadable storage', () => {
    localStorage.setItem('read-between-the-pills.my-scenarios', 'not json');

    expect(TestBed.inject(MyScenariosStore).ids()).toEqual([]);
  });
});
