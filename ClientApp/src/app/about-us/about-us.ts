import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { HeaderComponent } from '../shared/components/header/header';

interface TeamMember {
  name: string;
  role: string;
  description: string;
  image: string;
}

@Component({
  selector: 'app-about',
  standalone: true,
  imports: [CommonModule,HeaderComponent],
  templateUrl: './about-us.html',
  styleUrls: ['./about-us.scss'],
})
export class AboutUs {


  team: TeamMember[] = [
    {
      name: 'Stefania',
      role: 'Technical Lead / Backend Developer',
      description: 'Led the team and ensured code quality.',
      image: '/team/stefania.jpeg',
    },
    {
      name: 'Ioana ',
      role: 'Backend Developer',
      description: 'Developed the main application features and implemented the business logic.',
      image: '/team/ioana.jpeg',
    },
    {
      name: 'Teodor',
      role: 'Database Engineer',
      description: 'Designed and optimized the application database.',
      image: '/team/teodor.jpeg',
    },
    {
      name: 'Maria',
      role: 'Frontend Developer',
      description: 'Designed and optimized the application interface.',
      image: '/team/maria.jpeg',
    },
    {
      name: 'Denisa',
      role: 'UI/UX Designer',
      description: 'Created the visual design and user experience for the application.',
      image: '/team/denisa.jpeg',
    },
  ];

 
}