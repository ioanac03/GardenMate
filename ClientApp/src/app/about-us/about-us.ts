import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
// de implemmentat logout dupa ce vedem cum verificam starea utilizatorului (logat/nelogat)
interface TeamMember {
  name: string;
  role: string;
  description: string;
  image: string;
}

@Component({
  selector: 'app-about',
  standalone: true,
  imports: [CommonModule,RouterLink],
  templateUrl: './about-us.html',
  styleUrls: ['./about-us.scss'],
})
export class AboutUs {
  sidebarOpen = false;
  isAuthenticated = false;

  team: TeamMember[] = [
    {
      name: 'Stefania',
      role: 'Technical Lead',
      description: 'A condus echipa și a asigurat calitatea codului.',
      image: 'https://images.unsplash.com/photo-1494790108377-be9c29b29330?w=400&q=80',
    },
    {
      name: 'Ioana ',
      role: 'Backend Developer',
      description: 'A dezvoltat funcționalitățile principale ale aplicației și a implementat logica de afaceri.',
      image: '/team/ioana.jpeg',
    },
    {
      name: 'Teodor',
      role: 'Database Engineer',
      description: 'A proiectat și optimizat baza de date a aplicației.',
      image: 'https://images.unsplash.com/photo-1438761681033-6461ffad8d80?w=400&q=80',
    },
    {
      name: 'Maria',
      role: 'Frontend Developer',
      description: 'A proiectat și optimizat interfața aplicației.',
      image: '/team/maria.jpeg',
    },
    {
      name: 'Denisa',
      role: 'UI/UX Designer',
      description: 'A creat designul vizual și experiența utilizatorului pentru aplicație.',
      image: '/team/denisa.jpeg',
    },
  ];

  toggleSidebar(): void {
    this.sidebarOpen = !this.sidebarOpen;
  }
}