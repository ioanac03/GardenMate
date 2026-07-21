import { CommonModule } from '@angular/common';
import { Component } from '@angular/core';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatMenuModule } from '@angular/material/menu';
import { Router } from '@angular/router';
import {MatInputModule} from '@angular/material/input';
import { MatFormFieldModule} from '@angular/material/form-field';
import {MatSelectModule} from '@angular/material/select';
import { HeaderComponent } from '../shared/components/header/header';
@Component({
  selector: 'app-create-tip',
  imports:[CommonModule, MatMenuModule, MatButtonModule, MatIconModule,MatInputModule,MatFormFieldModule,MatSelectModule,HeaderComponent ],
  templateUrl: './create-tip.html',
  styleUrl: './create-tip.scss',
})
export class CreateTip {
  imagePreviewUrl: string | null = null;
  selectedFile: File | null = null;
  constructor(private router: Router) {}


  onAddPhoto(event: Event): void {
    const input = event.target as HTMLInputElement;
    
    if (input.files && input.files.length > 0) {
      this.selectedFile = input.files[0];

      // Citim fișierul local pentru a genera un URL temporar de afișare în acel pătrat mic
      const reader = new FileReader();
      reader.onload = () => {
        this.imagePreviewUrl = reader.result as string; 
      };
      reader.readAsDataURL(this.selectedFile);
    }
  }
  openGalleryModal(): void {
    console.log('Fereastra pentru selectarea unei imagini existente din galerie...');

  }
}
