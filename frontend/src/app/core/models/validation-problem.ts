/** ProblemDetails body of a 400 response; `errors` is keyed by field, for example `medications[0].drugId`. */
export interface ValidationProblem {
  title: string;
  status: number;
  errors: Record<string, string[]>;
}

export function isValidationProblem(body: unknown): body is ValidationProblem {
  return typeof body === 'object' && body !== null && 'errors' in body;
}
