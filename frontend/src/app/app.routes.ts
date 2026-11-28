import { Routes } from '@angular/router';

export const routes: Routes = [
  {
    path: '',
    loadComponent: () =>
      import('./features/cases/case-list/case-list-page').then((m) => m.CaseListPage),
  },
  {
    path: 'cases/:id',
    loadComponent: () =>
      import('./features/cases/case-detail/case-detail-page').then((m) => m.CaseDetailPage),
  },
  {
    path: 'cases/:id/analysis',
    loadComponent: () => import('./features/analysis/analysis-page').then((m) => m.AnalysisPage),
  },
  { path: '**', redirectTo: '' },
];
