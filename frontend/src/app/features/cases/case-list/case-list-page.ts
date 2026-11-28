import { Component, inject } from '@angular/core';
import { rxResource } from '@angular/core/rxjs-interop';
import { CasesService } from '../../../core/cases/cases.service';
import { CaseCard } from '../components/case-card/case-card';

@Component({
  selector: 'app-case-list-page',
  imports: [CaseCard],
  templateUrl: './case-list-page.html',
  styleUrl: './case-list-page.scss',
})
export class CaseListPage {
  private readonly casesService = inject(CasesService);

  protected readonly cases = rxResource({ stream: () => this.casesService.getCases() });
}
