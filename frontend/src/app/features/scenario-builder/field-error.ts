import { AbstractControl } from '@angular/forms';
import { MAX_AGE } from './scenario-form';

export type ServerErrors = Record<string, string[]>;

/**
 * The message to show under a field: the server's message for `key` first,
 * then the client-side validation once the field was touched or the form submitted.
 */
export function fieldError(
  control: AbstractControl,
  key: string,
  serverErrors: ServerErrors,
  submitted: boolean,
): string | null {
  const serverMessage = serverErrors[key]?.[0];
  if (serverMessage) {
    return serverMessage;
  }
  if (control.valid || !(control.touched || submitted)) {
    return null;
  }
  if (control.hasError('required')) {
    return 'Required.';
  }
  if (control.hasError('min') || control.hasError('max')) {
    return `Must be between 0 and ${MAX_AGE}.`;
  }
  return 'Invalid value.';
}
