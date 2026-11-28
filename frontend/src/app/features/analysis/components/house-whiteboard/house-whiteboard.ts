import { Component, input } from '@angular/core';
import { PercentPipe } from '@angular/common';
import { Hypothesis, ObviousHypothesis } from '../../../../core/models/case-analysis';
import { HypothesisNote } from '../hypothesis-note/hypothesis-note';

@Component({
  selector: 'app-house-whiteboard',
  imports: [PercentPipe, HypothesisNote],
  templateUrl: './house-whiteboard.html',
  styleUrl: './house-whiteboard.scss',
})
export class HouseWhiteboard {
  readonly obviousHypothesis = input.required<ObviousHypothesis>();
  readonly visibleHypotheses = input.required<Hypothesis[]>();
  readonly obviousOverturned = input(false);
}
