import { Component, OnInit, OnDestroy ,HostListener, ElementRef} from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink,Router  } from '@angular/router';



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
  imports: [CommonModule, RouterLink],
  templateUrl: './dashboard.html',
  styleUrls: ['./dashboard.scss'],
})
export class DashboardComponent implements OnInit, OnDestroy {
  sidebarOpen = false;
  userMenuOpen = false;
  isAuthenticated = true;
  username = 'Username';
  constructor(private router: Router,private elementRef: ElementRef) {}

  actions: ActionCard[] = [
    { title: 'See tips', image: 'https://images.unsplash.com/photo-1416879595882-3373a0480b5b?w=600&q=80' },
    { title: 'Add a photo', image: 'https://images.unsplash.com/photo-1466781783364-36c955e42a7f?w=600&q=80' },
    { title: 'My garden', image: 'https://images.unsplash.com/photo-1585320806297-9794b3e4eeae?w=600&q=80' },
    { title: 'Community', image: 'https://images.unsplash.com/photo-1490750967868-88aa4486c946?w=600&q=80' },
  ];

  photos: UserPhoto[] = [
    { image: 'https://images.unsplash.com/photo-1524055988636-436cfa46e59e?w=1600&q=80', username: 'Ana Popescu' },
    { image: 'https://images.unsplash.com/photo-1416879595882-3373a0480b5b?w=1600&q=80', username: 'Mihai Ionescu' },
    { image: 'https://images.unsplash.com/photo-1466781783364-36c955e42a7f?w=1600&q=80', username: 'Elena Dumitru' },
  ];

  currentIndex = 0;
  private intervalId?: ReturnType<typeof setInterval>;

  ngOnInit(): void {
    this.intervalId = setInterval(() => this.next(), 5000);
  }

  ngOnDestroy(): void {
    if (this.intervalId) clearInterval(this.intervalId);
  }

  next(): void {
    this.currentIndex = (this.currentIndex + 1) % this.photos.length;
  }

  prev(): void {
    this.currentIndex =
      (this.currentIndex - 1 + this.photos.length) % this.photos.length;
  }

  goTo(index: number): void {
    this.currentIndex = index;
  }

  toggleSidebar(): void {
    this.sidebarOpen = !this.sidebarOpen;
  }
  toggleUserMenu(): void {
    this.userMenuOpen = !this.userMenuOpen;
  }
 

  logout(): void {
    this.userMenuOpen = false;
   
    this.router.navigate(['/']);
  }
   @HostListener('document:click', ['$event'])
  onDocumentClick(event: MouseEvent): void {
    const target = event.target as HTMLElement;
    if (this.userMenuOpen && !this.elementRef.nativeElement.querySelector('.user-menu').contains(target)) {
      this.userMenuOpen = false;
    }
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