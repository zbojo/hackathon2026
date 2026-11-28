import { CascadeNode } from '../../../../core/models/case-analysis';

/** The label on the arrow between two consecutive nodes of a prescribing cascade. */
export function cascadeRelation(from: CascadeNode, to: CascadeNode): string {
  if (from.type === 'drug') {
    return 'causes';
  }
  return to.type === 'drug' ? 'treated with' : 'leads to';
}
