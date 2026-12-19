import { expect, it } from 'vitest';
import { applyCodeChanges } from './code-changes';

it('reports all invalid offsets in the same code change set', () => {
  const changes = [
    { rangeOffset: 7, rangeLength: 1, text: '' },
    { rangeOffset: -2, rangeLength: 0, text: '' },
  ];

  expect(() => applyCodeChanges('abc', [{ changes }])).toThrow(/offset 7.*offset -2/);
});
