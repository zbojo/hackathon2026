import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { CaseAnalysis } from '../models/case-analysis';
import { CaseSummary } from '../models/case-summary';
import { CreateCaseRequest } from '../models/create-case-request';
import { PatientCase } from '../models/patient-case';

@Injectable({ providedIn: 'root' })
export class CasesService {
  private readonly http = inject(HttpClient);

  getCases(): Observable<CaseSummary[]> {
    return this.http.get<CaseSummary[]>('/api/cases');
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
