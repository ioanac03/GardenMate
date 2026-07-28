// gallery-modal/gallery-modal.ts
import { Component, Inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatDialogRef, MAT_DIALOG_DATA, MatDialogModule } from '@angular/material/dialog';
import { MatButtonModule } from '@angular/material/button';
import { ImageModel } from '../../../../models/image.interface';
@Component({
  selector: 'app-gallery-modal',
  standalone: true,
  imports: [CommonModule, MatDialogModule, MatButtonModule],
  templateUrl: './gallery-modal.html',
  styleUrl: './gallery-modal.scss',
})
export class GalleryModal {
  constructor(
    public dialogRef: MatDialogRef<GalleryModal>,
    @Inject(MAT_DIALOG_DATA) public data: { images: ImageModel[]; baseUrl: string },
  ) {}

  onSelectImage(image: ImageModel): void {
    this.dialogRef.close(image); // trimitem imaginea întreagă (are id-ul înăuntru)
  }

  onClose(): void {
    this.dialogRef.close(null);
  }

  getImageUrl(image: ImageModel): string {
    return `${this.data.baseUrl}${image.filePath}`;
  }
}
