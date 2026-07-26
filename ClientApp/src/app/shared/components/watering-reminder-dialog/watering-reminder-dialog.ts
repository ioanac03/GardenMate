import { Component, Inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { MatIconModule } from '@angular/material/icon';
import { MAT_DIALOG_DATA, MatDialogRef } from '@angular/material/dialog';

export interface WateringReminderDialogData {
  plantName: string;
  currentInterval: number | null;
  lastWatered?: string | null; 
}

export interface WateringReminderResult {
  action: 'save' | 'remove';
  intervalDays?: number;
  
}

@Component({
  selector: 'app-watering-reminder-dialog',
  standalone: true,
  imports: [CommonModule, FormsModule, MatIconModule],
  templateUrl: './watering-reminder-dialog.html',
  styleUrl: './watering-reminder-dialog.scss',
})
export class WateringReminderDialog {
  intervalDays: number;

  // preseturi rapide (zile)
  presets = [
    { label: 'Daily', days: 1 },
    { label: 'Every 3 days', days: 3 },
    { label: 'Weekly', days: 7 },
    { label: 'Every 2 weeks', days: 14 },
  ];

  constructor(
    private dialogRef: MatDialogRef<WateringReminderDialog>,
    @Inject(MAT_DIALOG_DATA) public data: WateringReminderDialogData
  ) {
    this.intervalDays = data.currentInterval ?? 7;
  }

  get lastWateredText(): string | null {
  if (!this.data.lastWatered) return null;

  const last = new Date(this.data.lastWatered);
  const now = new Date();
  const diffDays = Math.floor((now.getTime() - last.getTime()) / (1000 * 60 * 60 * 24));

  if (diffDays <= 0) return 'today';
  if (diffDays === 1) return 'yesterday';
  return `${diffDays} days ago`;
  }

  

  selectPreset(days: number): void {
    this.intervalDays = days;
  }

  save(): void {
    if (this.intervalDays < 1) return;
    this.dialogRef.close({ action: 'save', intervalDays: this.intervalDays });
  }

  remove(): void {
    this.dialogRef.close({ action: 'remove' });
  }

  cancel(): void {
    this.dialogRef.close(null);
  }
}