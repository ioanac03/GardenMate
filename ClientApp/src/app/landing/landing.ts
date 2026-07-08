import { Component, OnInit, OnDestroy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';

interface Slide {
  image: string;
}

@Component({
  selector: 'app-landing',
  standalone: true,
  imports: [CommonModule,RouterLink],
  templateUrl: './landing.html',
  styleUrls: ['./landing.scss'],
})
export class LandingComponent implements OnInit, OnDestroy {
  slides: Slide[] = [
    { image: 'https://images.unsplash.com/photo-1526397751294-331021109fbd?w=1200&q=80' },
    { image: 'https://images.unsplash.com/photo-1585320806297-9794b3e4eeae?w=1600&q=80' },
    { image: 'https://images.unsplash.com/photo-1466781783364-36c955e42a7f?w=1600&q=80' },
    { image: 'https://images.unsplash.com/photo-1490750967868-88aa4486c946?w=1600&q=80' },
    { image: 'https://images.unsplash.com/photo-1501004318641-b39e6451bec6?w=1600&q=80' },
    { image: 'https://images.unsplash.com/photo-1567428051128-5f09a0200655?q=80&w=1170&auto=format&fit=crop&ixlib=rb-4.1.0&ixid=M3wxMjA3fDB8MHxwaG90by1wYWdlfHx8fGVufDB8fHx8fA%3D%3D'}
  ];

  currentIndex = 0;
  sidebarOpen = false;
  isAuthenticated = false;
  showPassword = false;
  private intervalId?: ReturnType<typeof setInterval>;

  ngOnInit(): void {
    this.intervalId = setInterval(() => this.next(), 5000);
  }

  ngOnDestroy(): void {
    if (this.intervalId) clearInterval(this.intervalId);
  }

  next(): void {
    this.currentIndex = (this.currentIndex + 1) % this.slides.length;
  }

  prev(): void {
    this.currentIndex =
      (this.currentIndex - 1 + this.slides.length) % this.slides.length;
  }

  goTo(index: number): void {
    this.currentIndex = index;
  }

  toggleSidebar(): void {
    this.sidebarOpen = !this.sidebarOpen;
  }

  togglePassword(): void {
    this.showPassword = !this.showPassword;
  }
}