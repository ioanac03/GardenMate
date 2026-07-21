import { Component, OnInit, OnDestroy, ChangeDetectorRef,  ViewChild, inject, ElementRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router  } from '@angular/router';
import { MatMenuModule } from '@angular/material/menu';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { AuthService } from '../../services/auth.service';
import { HeaderComponent } from '../shared/components/header/header';




interface UserPhoto {
  image: string;
  username: string;
}

interface ActionCard {
  title: string;
  image: string;
}

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [CommonModule,  MatMenuModule, MatButtonModule, MatIconModule,HeaderComponent],
  templateUrl: './dashboard.html',
  styleUrls: ['./dashboard.scss'],
})
export class DashboardComponent implements OnInit, OnDestroy {
  sidebarOpen = false;
  isAuthenticated = true;
  username = 'Username';
  protected readonly authService = inject(AuthService);
  constructor(private router: Router,private cdr: ChangeDetectorRef) {}

  // ca sa poti face upload direct de pe cardul 'Upload'
  @ViewChild('photoInput') photoInputRef!: ElementRef<HTMLInputElement>;

  onCardClick(action: ActionCard): void {
  if (action.title === 'Add a photo') {
    this.photoInputRef.nativeElement.click();
    return;
  }

  const routeMap: Record<string, string> = {
    'See tips': '/tips',
    'My garden': '/my-account',
    'Community': '/community',
  };

  const route = routeMap[action.title];
  if (route) {
    this.router.navigate([route]);
  }
}


  actions: ActionCard[] = [
    { title: 'See tips', image: 'https://images.unsplash.com/photo-1416879595882-3373a0480b5b?w=600&q=80' },
    { title: 'Add a photo', image: 'https://images.unsplash.com/photo-1466781783364-36c955e42a7f?w=600&q=80' },
    { title: 'My garden', image: 'https://images.unsplash.com/photo-1585320806297-9794b3e4eeae?w=600&q=80' },
    { title: 'Community', image: 'https://images.unsplash.com/photo-1490750967868-88aa4486c946?w=600&q=80' },
  ];

  photos: UserPhoto[] = [
    { image: 'https://images.unsplash.com/photo-1524055988636-436cfa46e59e?w=1600&q=80', username: ' ' },
    { image: 'https://images.unsplash.com/photo-1416879595882-3373a0480b5b?w=1600&q=80', username: ' ' },
    { image: 'https://images.unsplash.com/photo-1466781783364-36c955e42a7f?w=1600&q=80', username: ' ' },
  ];

  currentIndex = 0;
  private intervalId?: ReturnType<typeof setInterval>;


  
  private startAutoSlide(): void {
    this.stopAutoSlide(); 
    this.intervalId = setInterval(() => {
      this.moveNext();
      this.cdr.detectChanges();
    }, 5000);
  }

  private stopAutoSlide(): void {
    if (this.intervalId) {
      clearInterval(this.intervalId);
      this.intervalId = undefined;
    }
  }

  ngOnInit(): void {
    this.startAutoSlide();
  }

  ngOnDestroy(): void {
    this.stopAutoSlide();
  }
  
 
  private moveNext(): void {
    if (this.currentIndex < this.photos.length - 1) {
      this.currentIndex++;
    } else {
      this.currentIndex = 0;
    }
  }

 

  next(): void {
    this.stopAutoSlide(); 
    this.moveNext();      
    this.startAutoSlide(); 
  }

  prev(): void {
    this.stopAutoSlide(); 
    if (this.currentIndex > 0) {
      this.currentIndex--;
    } else {
      this.currentIndex = this.photos.length - 1;
    }
    this.startAutoSlide(); 
  }
  
  goTo(index: number): void {
    this.currentIndex = index;
  }

  toggleSidebar(): void {
    this.sidebarOpen = !this.sidebarOpen;
  }
  
 

  logout(): void {
   
   
    this.router.navigate(['/']);
  }
  
  

  onAddPhoto(event: Event): void {
    const input = event.target as HTMLInputElement;
    if (input.files && input.files.length > 0) {
      const file = input.files[0];
      const reader = new FileReader();
      reader.onload = () => {
        this.photos.unshift({ image: reader.result as string, username: this.username });
        this.currentIndex = 0;
      };
      reader.readAsDataURL(file);
    }
  }
}