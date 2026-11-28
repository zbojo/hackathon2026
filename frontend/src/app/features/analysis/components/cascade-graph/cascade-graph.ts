import { Component, input } from '@angular/core';
import { CascadeNode } from '../../../../core/models/case-analysis';
import { cascadeRelation } from './cascade-relation';

@Component({
  selector: 'app-cascade-graph',
  templateUrl: './cascade-graph.html',
  styleUrl: './cascade-graph.scss',
})
export class CascadeGraph {
  readonly nodes = input.required<CascadeNode[]>();

  protected readonly cascadeRelation = cascadeRelation;
}
