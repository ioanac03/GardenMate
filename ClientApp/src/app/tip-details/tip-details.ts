import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute } from '@angular/router';
import { MatMenuModule } from '@angular/material/menu';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { FormsModule } from '@angular/forms';
import { RouterLink, Router } from '@angular/router';

export interface Plant {
  id: string;
  idUser: string;
  name: string;
  soilType: string;
  plantingDate: string;
  tempMax: number;
  waterFrequency: string;
  location: string;
  plantType: string;
  difficulty: string;
}

export interface TipComment {
  id: string;
  idUser: string;
  idTip: string;
  description: string;
  date: string;
  username : string;
}

export interface UserTip {
  id: string;
  idUser: string;
  idImage: string | null;
  idPlant: string;
  title: string;
  username : string;
  category: string;
  date: string;
  season: string;
  instructions: string;
  tools: string;
  bestTiming: string;
  commonMistakes: string;
  plant: Plant;
  comments: TipComment[];
}

@Component({
  selector: 'app-tip-details',
  imports: [RouterLink,CommonModule, FormsModule, MatMenuModule, MatButtonModule, MatIconModule],
  templateUrl: './tip-details.html',
  styleUrl: './tip-details.scss',
})

export class TipDetailsComponent {
  newComment = '';
userTip:UserTip = {
    id: '1',
    idUser: '11111111-1111-1111-1111-111111111111',
    idImage: null,
    idPlant: 'a1b2c3d4-e5f6-47ae-a8b1-1234567890ab',
    title: 'How I saved my tomatoes',
    username: 'Ioana Popescu',
    category: 'Vegetables',
    date: '2026-07-04',
    season: 'Summer',
    instructions: 'Water daily',
    tools: 'Watering can',
    bestTiming: 'Morning',
    commonMistakes: 'Overwatering',
    plant: {
      id: 'a1b2c3d4-e5f6-47ae-a8b1-1234567890ab',
      idUser: '11111111-1111-1111-1111-111111111111',
      name: 'Test Planta',
      soilType: 'Clay',
      plantingDate: '2026-07-04',
      tempMax: 20,
      waterFrequency: 'Daily',
      location: 'Indoor',
      plantType: 'Succulent',
      difficulty: 'Easy',
    },
    comments: [
      {
        id: 'cd99c6f3-e16f-47ae-a8b1-8756568b2d68',
        idUser: '11111111-1111-1111-1111-111111111111',
        idTip: 'a1b2c3d4-e5f6-4789-a123-456789abcdef',
        
        description: 'This is a test comment.',
        date: '2026-07-03',
        username: 'Maria Popa',
      },
    ],
  }
constructor(private route: ActivatedRoute, private router: Router) {}

  ngOnInit() {
    const id = this.route.snapshot.paramMap.get('id');
    // apoi faci fetch la datele complete pe baza acestui id
  }

  sidebarOpen = false;
  toggleSidebar(): void {
    this.sidebarOpen = !this.sidebarOpen;
  }

 
  logout(): void {
    this.router.navigate(['/']);
  }
  editTip(): void {
    // TODO: navigare către pagina de edit
  }

  deleteTip(): void {
    // TODO: apel către service pentru ștergere
  }

  addComment(): void {
    const text = this.newComment.trim();
    if (!text) return;

    this.userTip.comments.push({
      id: crypto.randomUUID(),
      idUser: 'current-user-id', // în varianta reală, vine din auth service
      username : 'current-user', //în varianta reală, vine din auth service
      idTip: this.userTip.id,
      description: text,
      date: new Date().toISOString().split('T')[0],
    });

    this.newComment = '';
  }
  isExpanded: boolean = false;

  toggleDetails(): void {
    this.isExpanded = !this.isExpanded;
  }
}