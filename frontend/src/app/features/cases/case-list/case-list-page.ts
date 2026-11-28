import { Component, inject } from '@angular/core';
import { rxResource } from '@angular/core/rxjs-interop';
import { RouterLink } from '@angular/router';
import { CasesService } from '../../../core/cases/cases.service';
import { MyScenariosStore } from '../../../core/cases/my-scenarios.store';
import { CaseCard } from '../components/case-card/case-card';

@Component({
  selector: 'app-case-list-page',
  imports: [CaseCard, RouterLink],
  templateUrl: './case-list-page.html',
  styleUrl: './case-list-page.scss',
})
export class CaseListPage {
  private readonly casesService = inject(CasesService);
  private readonly myScenarios = inject(MyScenariosStore);

  protected readonly cases = rxResource({
    params: () => this.myScenarios.ids(),
    stream: ({ params: ids }) => this.casesService.getCases(ids),
  });
}
