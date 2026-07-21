import { ChangeDetectorRef, Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute } from '@angular/router';
import { MatMenuModule } from '@angular/material/menu';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { FormsModule } from '@angular/forms';
import {  Router } from '@angular/router';
import { HeaderComponent } from '../shared/components/header/header';
import { CommentCreateModel, CommentModel, TipWithPlantModel } from '../models';
import { UsersService } from '../../services/users.service';
import { ImageService } from '../../services/images.service';
import { TipService } from '../../services/tips.service';
import { CommentService } from '../../services/comments.service';
import { AuthService } from '../../services/auth.service';
import { forkJoin } from 'rxjs';

export interface ExtendedTipWithPlantModel extends TipWithPlantModel {
  imageUrl?: string;
  username?: string;
  imageId?:  string; 
  userId?:  string;
  comments: ExtendedCommentModel[]; 

}
export interface ExtendedCommentModel extends CommentModel {
  username?: string;
}
@Component({
  selector: 'app-tip-details',
  imports: [CommonModule, FormsModule, MatMenuModule, MatButtonModule, MatIconModule,HeaderComponent],
  templateUrl: './tip-details.html',
  styleUrl: './tip-details.scss',
})


export class TipDetailsComponent {
  newComment = '';
  private readonly apiBaseUrl = 'https://localhost:7294';
  placeholderImage = 'https://plus.unsplash.com/premium_vector-1754386399250-e1add8d169e1?w=600&auto=format&fit=crop&q=60&ixlib=rb-4.1.0&ixid=M3wxMjA3fDB8MHxwaG90by1yZWxhdGVkfDkxfHx8ZW58MHx8fHx8';



  tip: ExtendedTipWithPlantModel = {
  id: "00000000-0000-0000-0000-000000000000",
  title: 'Se încarcă...',
  category: 0, // Număr pentru Enum (ex: CategoryEnum.Vegetables)
  season: 0,   // Număr pentru Enum (ex: SeasonEnum.Spring)
  idUser: "00000000-0000-0000-0000-000000000000",
  idImage: " 00000000-0000-0000-0000-000000000000",
  idPlant: "00000000-0000-0000-0000-000000000000",
  date: new Date().toISOString().split('T')[0], // Data curentă în format ISO
  instructions: 'Se încarcă...',
  imageUrl: this.placeholderImage, // Valoare fallback pentru imagine
  username: 'Loading...',          // Valoare fallback pentru user
  
  // Dacă modelul include și obiectul PlantModel
  plant: {
    id:"00000000-0000-0000-0000-000000000000",
    name: 'Se încarcă...',
    soilType: 0,        // Număr pentru Enum
    waterFrequency: 0,  // Număr pentru Enum
    location: 0,        // Număr pentru Enum
    plantType: 0,       // Număr pentru Enum
    difficulty: 0 ,      // Număr pentru Enum
    idUser:"00000000-0000-0000-0000-000000000000",
    plantingDate: 'Se încarcă...', 
    tempMax: 0
  },
  comments: [] 
};
  
constructor(private cdr: ChangeDetectorRef, private route: ActivatedRoute, private router: Router, private imageService: ImageService, public userService: UsersService,private tipService: TipService,private commentService: CommentService,public authService: AuthService) {}
hasValue(val: any): boolean {
  return val !== undefined && val !== null && val !== '';
}
ngOnInit() {
  const id = this.route.snapshot.paramMap.get('id');

  if (!id) return;

  // 1. Preluăm datele pentru un singur tip
  this.tipService.getById(id).subscribe({
    next: (tip) => {
      // Inițializăm obiectul cu valori de fallback/loading
      this.tip = {
        ...tip,
        imageUrl: this.placeholderImage,
        username: 'Loading...'
      };

      // 2. Fetch Imagine (dacă există imgId)
      const imgId = this.tip.idImage || (this.tip as any).imageId;
      if (imgId) {
        this.imageService.getImageById(imgId).subscribe({
          next: (img) => {
            if (img?.filePath) {
              const cleanPath = img.filePath.replace(/\\/g, '/');
              const formattedPath = cleanPath.startsWith('/') ? cleanPath : `/${cleanPath}`;
              this.tip.imageUrl = `${this.apiBaseUrl}${formattedPath}`;
              this.cdr.detectChanges();
            }
          }
        });
      }

      // 3. get username by id
      const userId = this.tip.idUser || (this.tip as any).userId;
      if (userId) {
        this.userService.getUsernameById(userId).subscribe({
          next: (username) => {
            this.tip.username = username; 
            this.cdr.detectChanges();
          }
        });
      }

      this.loadCommentUsernames();
    },
    error: (err) => {
      console.error('Eroare la încărcarea tip-ului:', err);
    }
  });
}

  editTip(): void {
    // TODO: navigare către pagina de edit
  }

  deleteTip(): void {
    // TODO: apel către service pentru ștergere
    this.tipService.deleteTip(this.tip.id).subscribe({
      next: () => {
        console.log('Tip șters cu succes'); 
        this.router.navigate(['/tips']);
      }
    });
  }

addComment(): void {
  const text = this.newComment.trim();
  if (!text) return;

  const userId = this.authService.getUserId();
  if (!userId) return;

  const newComment: CommentCreateModel = {
    idUser: userId,
    idTip: this.tip.id,
    description: text,
    date: new Date().toISOString().split('T')[0],
  };

  this.commentService.createComment(newComment).subscribe({
    next: (savedComment) => {
      const enrichedComment: ExtendedCommentModel = {
        ...savedComment,
        username: this.tip.username, // fallback rapid, optional
      };

      this.tip.comments.push(enrichedComment);
      this.newComment = '';

      // completezi cu username-ul REAL al userului curent (nu al autorului tip-ului)
      this.userService.getUsernameById(userId).subscribe({
        next: (username) => {
          enrichedComment.username = username;
          this.cdr.detectChanges();
        },
      });
    },
    error: (err) => {
      console.error('Eroare la adăugarea comentariului', err);
    },
  });
}
  private loadCommentUsernames(): void {
  if (!this.tip.comments || this.tip.comments.length === 0) return;
  this.tip.comments.sort(
    (a, b) => new Date(a.date).getTime() - new Date(b.date).getTime()
  );

 
  const usernameRequests = this.tip.comments.map((comment) =>
    this.userService.getUsernameById(comment.idUser)
  );

  forkJoin(usernameRequests).subscribe({
    next: (usernames) => {
      this.tip.comments.forEach((comment, i) => {
        comment.username = usernames[i];
      });
      this.cdr.detectChanges();
    },
    error: (err) => {
      console.error('Eroare la încărcarea username-urilor pentru comentarii', err);
    }
  });
}
  isExpanded: boolean = false;

  toggleDetails(): void {
    this.isExpanded = !this.isExpanded;
  }
}