import { Component, Inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MAT_DIALOG_DATA, MatDialogRef } from '@angular/material/dialog';

export interface ConfirmDeleteData {
  type: 'tip' | 'plant' | 'comment';
  name?: string ;
  icon?: string;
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
    return this.data.type === 'tip' ? 'Tip'
     : this.data.type === 'plant' ? 'Plant'
     : 'Comment';
  }

  get displayName(): string {
    return this.data.name
      ? `${this.itemName}: ${this.data.name}`
      : this.itemName;
  }

   get iconSrc(): string {
    if (this.data.icon) {
      return this.data.icon;
    }
    switch (this.data.type) {
      case 'tip':
        return 'tip-icon.ico';
      case 'comment':
        return 'comment-icon.ico';
      case 'plant':
      default:
        return 'plant-icon.ico';
    }
  }

  confirm(): void {
    this.dialogRef.close(true);
  }

  cancel(): void {
    this.dialogRef.close(false);
  }
}