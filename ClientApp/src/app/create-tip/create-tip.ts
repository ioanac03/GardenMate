import { CommonModule } from '@angular/common';
import { Component } from '@angular/core';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatMenuModule } from '@angular/material/menu';
import { Router, RouterLink } from '@angular/router';
import {MatInputModule} from '@angular/material/input';
import { MatFormFieldModule} from '@angular/material/form-field';
import {MatSelectModule} from '@angular/material/select';
@Component({
  selector: 'app-create-tip',
  imports:[CommonModule, RouterLink, MatMenuModule, MatButtonModule, MatIconModule,MatInputModule,MatFormFieldModule,MatSelectModule ],
  templateUrl: './create-tip.html',
  styleUrl: './create-tip.scss',
})
export class CreateTip {
  sidebarOpen = false;
  isAuthenticated = true;
  username = 'Username';
  imagePreviewUrl: string | null = null;
  selectedFile: File | null = null;

  constructor(private router: Router) {}

  logout(): void {
    this.router.navigate(['/']);
  }
  toggleSidebar(): void {
    this.sidebarOpen = !this.sidebarOpen;
  }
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
