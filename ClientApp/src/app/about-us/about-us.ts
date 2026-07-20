import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { HeaderComponent } from '../shared/components/header/header';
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
  imports: [CommonModule,HeaderComponent],
  templateUrl: './about-us.html',
  styleUrls: ['./about-us.scss'],
})
export class AboutUs {


  team: TeamMember[] = [
    {
      name: 'Stefania',
      role: 'Technical Lead',
      description: 'A condus echipa și a asigurat calitatea codului.',
      image: '/team/stefania.jpeg',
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
      image: '/team/teodor.jpeg',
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

 
}