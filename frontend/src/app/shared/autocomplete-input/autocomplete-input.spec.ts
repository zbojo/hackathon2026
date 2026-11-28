import { TestBed } from '@angular/core/testing';
import { of } from 'rxjs';
import { AutocompleteInput } from './autocomplete-input';
import { AutocompleteOption } from './autocomplete-option';

describe('AutocompleteInput', () => {
  it('suggests options and emits the picked one', async () => {
    vi.useFakeTimers();
    const fixture = TestBed.createComponent(AutocompleteInput);
    fixture.componentRef.setInput('search', () =>
      of([{ value: 'amlodipine', label: 'Amlodipine' }]),
    );
    const picked: (AutocompleteOption | null)[] = [];
    fixture.componentInstance.picked.subscribe((option) => picked.push(option));
    fixture.detectChanges();
    const input = (fixture.nativeElement as HTMLElement).querySelector('input')!;

    input.value = 'amlo';
    input.dispatchEvent(new Event('input'));
    vi.advanceTimersByTime(300);
    fixture.detectChanges();
    const option = (fixture.nativeElement as HTMLElement).querySelector('li')!;
    option.dispatchEvent(new MouseEvent('mousedown'));

    expect(picked).toEqual([null, { value: 'amlodipine', label: 'Amlodipine' }]);
    vi.useRealTimers();
  });
});
