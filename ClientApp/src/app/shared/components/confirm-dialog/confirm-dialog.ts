import {
  AfterViewInit,
  Component,
  ElementRef,
  EventEmitter,
  Input,
  Output,
  ViewChild
} from '@angular/core';
import { CommonModule } from '@angular/common';
import { ConfirmDialogData } from './confirm-dialog.model';

@Component({
  selector: 'app-confirm-dialog',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './confirm-dialog.html',
  styleUrls: ['./confirm-dialog.scss']
})
export class ConfirmDialog implements AfterViewInit {
  @Input() data!: ConfirmDialogData;
  @Output() closed = new EventEmitter<boolean>();

  @ViewChild('dialogEl') dialogElRef!: ElementRef<HTMLDialogElement>;

  ngAfterViewInit(): void {
    if (this.data.width) {
      this.dialogElRef.nativeElement.style.width = this.data.width;
    }
    this.dialogElRef.nativeElement.showModal();
  }

  cancel(): void {
    this.close(false);
  }

  confirm(): void {
    this.close(true);
  }

  // închide la click pe backdrop (în afara .confirm-dialog__inner)
  onBackdropClick(event: MouseEvent): void {
    if (event.target === this.dialogElRef.nativeElement) {
      this.close(false);
    }
  }

  // se declanșează automat la Esc, înainte de închiderea nativă
  onCancelEvent(event: Event): void {
    event.preventDefault();
    this.cancel();
  }

  private close(result: boolean): void {
    this.dialogElRef.nativeElement.close();
    this.closed.emit(result);
  }
}