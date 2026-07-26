import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { MatDialogRef } from '@angular/material/dialog';

export type ClimateRegion =
  | 'Temperate'
  | 'Mediterranean'
  | 'Continental'
  | 'Tropical'
  | 'Arid';

@Component({
  selector: 'app-region-picker-dialog',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './region-picker-dialog.html',
  styleUrl: './region-picker-dialog.scss',
})
export class RegionPickerDialog {
  regions: { value: ClimateRegion; label: string; hint: string }[] = [
    { value: 'Temperate', label: 'Temperate', hint: 'Cold winters, warm summers' },
    { value: 'Mediterranean', label: 'Mediterranean', hint: 'Mild wet winters, dry summers' },
    { value: 'Continental', label: 'Continental', hint: 'Harsh winters, hot summers' },
    { value: 'Tropical', label: 'Tropical', hint: 'Warm and humid year-round' },
    { value: 'Arid', label: 'Arid', hint: 'Dry, low humidity' },
  ];

  selected: ClimateRegion = 'Temperate';

  constructor(private dialogRef: MatDialogRef<RegionPickerDialog>) {}

  confirm(): void {
    this.dialogRef.close(this.selected);
  }

  cancel(): void {
    this.dialogRef.close(null);
  }
}