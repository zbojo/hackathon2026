import { Component, inject } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { catchError, map, of } from 'rxjs';
import { ApiService } from '../../core/api/api.service';

@Component({
  selector: 'app-home',
  template: `<p>API status: <strong>{{ apiStatus() }}</strong></p>`,
})
export class Home {
  private readonly api = inject(ApiService);

  protected readonly apiStatus = toSignal(
    this.api.ping().pipe(
      map((response) => response.message),
      catchError(() => of('unreachable')),
    ),
    { initialValue: 'checking…' },
  );
}
