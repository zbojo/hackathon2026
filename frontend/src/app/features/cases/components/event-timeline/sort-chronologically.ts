import { TimelineEvent } from '../../../../core/models/patient-case';

/** Oldest first; events on the same day keep the order in which they were recorded. */
export function sortChronologically(events: readonly TimelineEvent[]): TimelineEvent[] {
  return [...events].sort((a, b) => a.date.localeCompare(b.date));
}
