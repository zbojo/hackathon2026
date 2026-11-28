import { HttpErrorResponse, HttpInterceptorFn, HttpResponse } from '@angular/common/http';
import { Observable, delay, of, throwError } from 'rxjs';
import { CaseSummary } from '../models/case-summary';
import { MOCK_CASES, MockCase } from './mock-cases';

/** Simulated latency of the analysis call, so the loading state is visible in the demo. */
const ANALYSIS_DELAY_MS = 1200;

const CASE_LIST_URL = /^\/api\/cases$/;
const CASE_URL = /^\/api\/cases\/([^/]+)$/;
const ANALYSIS_URL = /^\/api\/cases\/([^/]+)\/analysis$/;

/**
 * Serves the case endpoints from in-memory demo data until the backend implements them.
 * Remove it from app.config.ts once GET /api/cases and POST /api/cases/{id}/analysis exist.
 */
export const mockBackendInterceptor: HttpInterceptorFn = (request, next) => {
  const url = request.url;

  if (request.method === 'GET' && CASE_LIST_URL.test(url)) {
    return respond(MOCK_CASES.map(toSummary));
  }

  const caseMatch = url.match(CASE_URL);
  if (request.method === 'GET' && caseMatch) {
    return withCase(caseMatch[1], (mock) => respond(mock.patientCase));
  }

  const analysisMatch = url.match(ANALYSIS_URL);
  if (request.method === 'POST' && analysisMatch) {
    return withCase(analysisMatch[1], (mock) =>
      respond(mock.analysis).pipe(delay(ANALYSIS_DELAY_MS)),
    );
  }

  return next(request);
};

function withCase<T>(
  encodedId: string,
  handle: (mock: MockCase) => Observable<HttpResponse<T>>,
): Observable<HttpResponse<T>> {
  const id = decodeURIComponent(encodedId);
  const mock = MOCK_CASES.find((candidate) => candidate.patientCase.id === id);
  return mock ? handle(mock) : notFound(id);
}

function respond<T>(body: T): Observable<HttpResponse<T>> {
  return of(new HttpResponse({ status: 200, body }));
}

function notFound(id: string): Observable<never> {
  return throwError(
    () =>
      new HttpErrorResponse({
        status: 404,
        statusText: 'Not Found',
        error: `Case ${id} not found`,
      }),
  );
}

function toSummary({ patientCase }: MockCase): CaseSummary {
  const { id, title, age, sex, chiefComplaint } = patientCase;
  return { id, title, age, sex, chiefComplaint };
}
