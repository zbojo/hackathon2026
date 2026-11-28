import { Component, computed, input } from '@angular/core';
import { DatePipe } from '@angular/common';
import { TimelineEvent } from '../../../../core/models/patient-case';
import { sortChronologically } from './sort-chronologically';

@Component({
  selector: 'app-event-timeline',
  imports: [DatePipe],
  templateUrl: './event-timeline.html',
  styleUrl: './event-timeline.scss',
})
export class EventTimeline {
  readonly events = input.required<TimelineEvent[]>();

  protected readonly sortedEvents = computed(() => sortChronologically(this.events()));
}
