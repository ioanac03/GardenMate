import { Component, Inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MAT_DIALOG_DATA, MatDialogRef } from '@angular/material/dialog';

export interface ConfirmDeleteData {
  type: 'tip' | 'plant';
}

@Component({
  selector: 'app-confirm-delete-modal',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './confirm-delete-modal.html',
  styleUrl: './confirm-delete-modal.scss',
})
export class ConfirmDeleteModal {
  constructor(
    private dialogRef: MatDialogRef<ConfirmDeleteModal>,
    @Inject(MAT_DIALOG_DATA) public data: ConfirmDeleteData
  ) {}

  get itemName(): string {
    return this.data.type === 'tip' ? 'Tip' : 'Plant';
  }

  confirm(): void {
    this.dialogRef.close(true);
  }

  cancel(): void {
    this.dialogRef.close(false);
  }
}