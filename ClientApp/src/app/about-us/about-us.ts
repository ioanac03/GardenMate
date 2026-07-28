import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { HeaderComponent } from '../shared/components/header/header';

interface TeamMember {
  name: string;
  description: string;
  image: string;
}

@Component({
  selector: 'app-about',
  standalone: true,
  imports: [CommonModule, HeaderComponent],
  templateUrl: './about-us.html',
  styleUrls: ['./about-us.scss'],
})
export class AboutUs {
  team: TeamMember[] = [
    {
      name: 'Stefania',
      description: 'Taking charge of the backend and technical direction taught me the true depth of building a system from scratch. I loved tackling those core architecture challenges and jumping in wherever needed to bring our vision to life. It was a fantastic journey that I would easily recommend to anyone for the teamwork and the great people.',
      image: '/team/stefania.jpeg',
    },
    {
      name: 'Ioana ',
      description: 'Juggling backend logic and full-stack development gave me a clear view of how all the pieces fit together. I really enjoyed building the server-side foundation and bridging gaps across the stack to make everything click.',
      image: '/team/ioana.jpeg',
    },
    {
      name: 'Teodor',
      description: 'Stepping in as the group`s problem-solver let me tackle our toughest technical roadblocks and build rock-solid database schemas. I really enjoyed untangling messy bottlenecks and being the go-to person when things got tricky. It was a genuinely fun and rewarding experience all around.',
      image: '/team/teodor.jpeg',
    },
    {
      name: 'Maria',
      description: 'Focusing mostly on frontend and UI/UX let me shape our product`s look and feel. Seeing the app start to take shape gave me a huge surge of motivation to bring it all together. It was a really fun and rewarding creative adventure!',
      image: '/team/maria.jpeg',
    },
    {
      name: 'Denisa',
      description: 'The Centric experience showed me just how much I love frontend and UI/UX design. I learned how hard it is to build an app from scratch and turn a small idea into something great. It was an enjoyable journey that I would recommend to anyone for the experience, the trainers, and the colleagues.',
      image: '/team/denisa.jpeg',
    },
  ];
}
