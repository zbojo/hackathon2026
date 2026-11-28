import { TestBed } from '@angular/core/testing';
import { provideHttpClient, withInterceptors } from '@angular/common/http';
import { firstValueFrom } from 'rxjs';
import { CasesService } from '../cases/cases.service';
import { mockBackendInterceptor } from './mock-backend.interceptor';
import { MOCK_CASES } from './mock-cases';

describe('mockBackendInterceptor', () => {
  let service: CasesService;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [provideHttpClient(withInterceptors([mockBackendInterceptor]))],
    });
    service = TestBed.inject(CasesService);
  });

  it('lists every mock case as a summary', async () => {
    const cases = await firstValueFrom(service.getCases());

    expect(cases).toHaveLength(MOCK_CASES.length);
    expect(Object.keys(cases[0]).sort()).toEqual(['age', 'chiefComplaint', 'id', 'sex', 'title']);
  });

  it('returns the full case by id', async () => {
    const expected = MOCK_CASES[0].patientCase;

    const patientCase = await firstValueFrom(service.getCase(expected.id));

    expect(patientCase).toEqual(expected);
  });

  it('answers 404 for an unknown case', async () => {
    await expect(firstValueFrom(service.getCase('unknown'))).rejects.toMatchObject({ status: 404 });
  });
});
