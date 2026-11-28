import { TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { CasesService } from './cases.service';

describe('CasesService', () => {
  let service: CasesService;
  let http: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting()],
    });
    service = TestBed.inject(CasesService);
    http = TestBed.inject(HttpTestingController);
  });

  afterEach(() => http.verify());

  it('loads the case list from /api/cases', () => {
    service.getCases().subscribe();
    expect(http.expectOne('/api/cases').request.method).toBe('GET');
  });

  it('loads one case by id', () => {
    service.getCase('case-1').subscribe();
    expect(http.expectOne('/api/cases/case-1').request.method).toBe('GET');
  });

  it('starts the analysis with a POST', () => {
    service.analyze('case-1').subscribe();
    expect(http.expectOne('/api/cases/case-1/analysis').request.method).toBe('POST');
  });
});
