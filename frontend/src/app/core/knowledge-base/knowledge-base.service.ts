import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { DrugSearchResult } from '../models/drug-search-result';

/** Look-ups for writing a scenario: drugs and MedDRA terms the analysis knows. */
@Injectable({ providedIn: 'root' })
export class KnowledgeBaseService {
  private readonly http = inject(HttpClient);

  searchDrugs(text: string): Observable<DrugSearchResult[]> {
    return this.http.get<DrugSearchResult[]>('/api/drugs', {
      params: new HttpParams().set('search', text),
    });
  }

  searchTerms(text: string): Observable<string[]> {
    return this.http.get<string[]>('/api/terms', { params: new HttpParams().set('search', text) });
  }
}
