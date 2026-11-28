import { FormControl, Validators } from '@angular/forms';
import { fieldError } from './field-error';

describe('fieldError', () => {
  it('prefers the server message', () => {
    const control = new FormControl('x');

    expect(fieldError(control, 'title', { title: ['Too long.'] }, false)).toBe('Too long.');
  });

  it('stays quiet for an untouched field before submit', () => {
    const control = new FormControl('', Validators.required);

    expect(fieldError(control, 'title', {}, false)).toBeNull();
  });

  it('reports a required field after submit', () => {
    const control = new FormControl('', Validators.required);

    expect(fieldError(control, 'title', {}, true)).toBe('Required.');
  });
});
