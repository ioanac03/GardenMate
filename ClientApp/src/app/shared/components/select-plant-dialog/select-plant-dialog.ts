
import { Component, Inject, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MAT_DIALOG_DATA, MatDialogRef, MatDialogModule } from '@angular/material/dialog';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatSelectModule } from '@angular/material/select';
import { MatButtonModule } from '@angular/material/button';
import { UsersService } from '../../../../services/users.service'; // ajustează calea
import { PlantModel } from '../../../../models/plant.interface'; // ajustează calea

@Component({
  selector: 'app-select-plant-dialog',
  standalone: true,
  imports: [
    CommonModule,
    MatDialogModule,
    MatFormFieldModule,
    MatSelectModule,
    MatButtonModule,
  ],
  templateUrl: './select-plant-dialog.html',
  styleUrls: ['./select-plant-dialog.scss'],
})
export class SelectPlantDialogComponent implements OnInit {
  plants: PlantModel[] = [];
  selectedPlantId: string | null = null;

  constructor(
    private dialogRef: MatDialogRef<SelectPlantDialogComponent>,
    private usersService: UsersService,
    @Inject(MAT_DIALOG_DATA) public data: { userId: string },
  ) {}

  ngOnInit(): void {
    this.usersService.getUserById(this.data.userId).subscribe({
      next: (user) => {
        this.plants = user.plants ?? [];
      },
      error: (err) => {
        console.error('Error loading user plants:', err);
      },
    });
  }

  onPlantSelected(plantId: string): void {
    this.selectedPlantId = plantId;
  }

  confirm(): void {
    if (!this.selectedPlantId) return;
    this.dialogRef.close(this.selectedPlantId);
  }

  cancel(): void {
    this.dialogRef.close();
  }
}