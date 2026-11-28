import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { CaseAnalysis } from '../models/case-analysis';
import { CaseSummary } from '../models/case-summary';
import { CreateCaseRequest } from '../models/create-case-request';
import { PatientCase } from '../models/patient-case';

@Injectable({ providedIn: 'root' })
export class CasesService {
  private readonly http = inject(HttpClient);

  /** Demo cases plus the custom scenarios named by id; the API never lists anyone else's scenarios. */
  getCases(customCaseIds: readonly string[] = []): Observable<CaseSummary[]> {
    const params = customCaseIds.length
      ? new HttpParams().set('ids', customCaseIds.join(','))
      : undefined;
    return this.http.get<CaseSummary[]>('/api/cases', { params });
  }

  getCase(id: string): Observable<PatientCase> {
    return this.http.get<PatientCase>(`/api/cases/${encodeURIComponent(id)}`);
  }

  createCase(request: CreateCaseRequest): Observable<PatientCase> {
    return this.http.post<PatientCase>('/api/cases', request);
  }

  deleteCase(id: string): Observable<void> {
    return this.http.delete<void>(`/api/cases/${encodeURIComponent(id)}`);
  }

  analyze(id: string): Observable<CaseAnalysis> {
    return this.http.post<CaseAnalysis>(`/api/cases/${encodeURIComponent(id)}/analysis`, null);
  }
}
