import { ApplicationRef, EnvironmentInjector, Injectable, createComponent } from '@angular/core';
import { Observable } from 'rxjs';
import { ConfirmDialog } from './confirm-dialog';
import { ConfirmDialogData } from './confirm-dialog.model';

@Injectable({ providedIn: 'root' })
export class ConfirmDialogService {
  constructor(
    private appRef: ApplicationRef,
    private injector: EnvironmentInjector
  ) {}

  /**
   * Deschide dialogul de confirmare.
   * Aceeași semnătură ca înainte: open(data, width?) -> Observable<boolean>
   */
  open(data: ConfirmDialogData, width = '400px'): Observable<boolean> {
    return new Observable<boolean>((subscriber) => {
      const componentRef = createComponent(ConfirmDialog, {
        environmentInjector: this.injector
      });

      componentRef.instance.data = { ...data, width: data.width || width };

      const subscription = componentRef.instance.closed.subscribe((result: boolean) => {
        subscriber.next(result);
        subscriber.complete();
        subscription.unsubscribe();
        this.appRef.detachView(componentRef.hostView);
        componentRef.destroy();
      });

      this.appRef.attachView(componentRef.hostView);

      const domElem = (componentRef.hostView as unknown as { rootNodes: HTMLElement[] }).rootNodes[0];
      document.body.appendChild(domElem);

      // cleanup dacă cineva face unsubscribe manual înainte de închidere
      return () => {
        subscription.unsubscribe();
      };
    });
  }
}