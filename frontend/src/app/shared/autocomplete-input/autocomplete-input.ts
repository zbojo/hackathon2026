import { Component, DestroyRef, effect, inject, input, output, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import {
  Subject,
  catchError,
  debounceTime,
  distinctUntilChanged,
  filter,
  of,
  switchMap,
} from 'rxjs';
import { AutocompleteOption, AutocompleteSearch } from './autocomplete-option';

const SEARCH_DEBOUNCE_MS = 250;
const MIN_QUERY_LENGTH = 2;

/**
 * A text box that suggests options from a search function.
 * Emits the picked option, or null as soon as the text no longer matches a picked option.
 */
@Component({
  selector: 'app-autocomplete-input',
  templateUrl: './autocomplete-input.html',
  styleUrl: './autocomplete-input.scss',
})
export class AutocompleteInput {
  readonly search = input.required<AutocompleteSearch>();
  readonly text = input('');
  readonly placeholder = input('');
  readonly invalid = input(false);
  readonly inputId = input<string | null>(null);
  readonly picked = output<AutocompleteOption | null>();

  protected readonly query = signal('');
  protected readonly options = signal<AutocompleteOption[]>([]);
  protected readonly open = signal(false);
  protected readonly highlighted = signal(0);
  /** False while the text was typed but no option was picked for it. */
  protected readonly confirmed = signal(true);

  private readonly typed = new Subject<string>();

  constructor() {
    // An empty value from the parent means "nothing picked yet"; it must not wipe what the user is typing.
    effect(() => {
      const text = this.text();
      if (text) {
        this.query.set(text);
        this.confirmed.set(true);
      }
    });

    this.typed
      .pipe(
        debounceTime(SEARCH_DEBOUNCE_MS),
        distinctUntilChanged(),
        filter((text) => text.length >= MIN_QUERY_LENGTH),
        switchMap((text) => this.search()(text).pipe(catchError(() => of([])))),
        takeUntilDestroyed(inject(DestroyRef)),
      )
      .subscribe((options) => {
        this.options.set(options);
        this.highlighted.set(0);
        this.open.set(options.length > 0);
      });
  }

  protected onInput(text: string): void {
    this.query.set(text);
    this.confirmed.set(text.trim() === '');
    this.picked.emit(null);
    this.typed.next(text.trim());
  }

  protected onKeydown(event: KeyboardEvent): void {
    if (!this.open()) {
      return;
    }
    const last = this.options().length - 1;
    switch (event.key) {
      case 'ArrowDown':
        this.highlighted.update((i) => Math.min(i + 1, last));
        break;
      case 'ArrowUp':
        this.highlighted.update((i) => Math.max(i - 1, 0));
        break;
      case 'Enter':
        this.pick(this.options()[this.highlighted()]);
        break;
      case 'Escape':
        this.open.set(false);
        break;
      default:
        return;
    }
    event.preventDefault();
  }

  protected pick(option: AutocompleteOption): void {
    this.query.set(option.label);
    this.confirmed.set(true);
    this.open.set(false);
    this.picked.emit(option);
  }

  protected close(): void {
    this.open.set(false);
  }
}
