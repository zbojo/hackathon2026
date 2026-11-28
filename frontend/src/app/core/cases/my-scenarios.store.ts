import { Injectable, signal } from '@angular/core';

const STORAGE_KEY = 'read-between-the-pills.my-scenarios';

/**
 * Ids of the scenarios this browser created. The API lists a custom scenario only to whoever sends its id,
 * so scenarios stay private on the public deployment.
 */
@Injectable({ providedIn: 'root' })
export class MyScenariosStore {
  private readonly idsSignal = signal<readonly string[]>(this.read());

  readonly ids = this.idsSignal.asReadonly();

  add(id: string): void {
    this.write([...this.idsSignal().filter((existing) => existing !== id), id]);
  }

  remove(id: string): void {
    this.write(this.idsSignal().filter((existing) => existing !== id));
  }

  private read(): string[] {
    try {
      const stored = JSON.parse(localStorage.getItem(STORAGE_KEY) ?? '[]');
      return Array.isArray(stored)
        ? stored.filter((id): id is string => typeof id === 'string')
        : [];
    } catch {
      return [];
    }
  }

  private write(ids: readonly string[]): void {
    localStorage.setItem(STORAGE_KEY, JSON.stringify(ids));
    this.idsSignal.set(ids);
  }
}
