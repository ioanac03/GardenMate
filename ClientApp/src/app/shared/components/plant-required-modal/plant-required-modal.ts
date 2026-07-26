import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatDialogRef } from '@angular/material/dialog';
import { Router } from '@angular/router';

@Component({
  selector: 'app-plant-required-modal',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './plant-required-modal.html',
  styleUrl: './plant-required-modal.scss',
})
export class PlantRequiredModal {
  constructor(
    private dialogRef: MatDialogRef<PlantRequiredModal>,
    private router: Router
  ) {}

  close(): void {
  this.dialogRef.close();
  this.router.navigate(['/dashboard']);
}

  goToAddPlant(): void {
    this.dialogRef.close();
    this.router.navigate(['/my-account'], { queryParams: { openModal: 'addPlant' } });
  }
}