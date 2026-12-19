import { describe, expect, it } from 'vitest';
import { changedFields } from './changed-fields';

describe('changedFields', () => {
  it('preserves explicit clears, false and zero while omitting untouched fields', () => {
    const original = { title: 'Question', imagePath: 'image.png', active: true, order: 1, code: 'x' };
    const values = { ...original, imagePath: null as string | null, active: false, order: 0, code: '' };

    expect(changedFields(original, values)).toEqual({
      imagePath: null,
      active: false,
      order: 0,
      code: '',
    });
  });
});
