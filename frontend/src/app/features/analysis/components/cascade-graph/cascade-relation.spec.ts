import { CascadeNode } from '../../../../core/models/case-analysis';
import { cascadeRelation } from './cascade-relation';

const drug: CascadeNode = { type: 'drug', label: 'Amlodipine' };
const effect: CascadeNode = { type: 'adverseEffect', label: 'Ankle oedema' };

describe('cascadeRelation', () => {
  it('says a drug causes the next node', () => {
    expect(cascadeRelation(drug, effect)).toBe('causes');
  });

  it('says a side effect was treated with the next drug', () => {
    expect(cascadeRelation(effect, drug)).toBe('treated with');
  });

  it('says a side effect leads to the next side effect', () => {
    expect(cascadeRelation(effect, effect)).toBe('leads to');
  });
});
