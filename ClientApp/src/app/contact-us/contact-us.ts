import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { HeaderComponent } from '../shared/components/header/header';
import { SafePipe } from '../shared/pipes/safe.pipe';

@Component({
  selector: 'app-contact-us',
  standalone: true,
  imports: [CommonModule, HeaderComponent,SafePipe],
  templateUrl: './contact-us.html',
  styleUrl: './contact-us.scss'
})
export class ContactComponent {
  // 👇 pune aici link-ul de embed din Microsoft Forms
  // Il iei din Forms > Share > Embed > copiezi URL-ul din src="..."
  formsUrl = 'https://forms.office.com/Pages/ResponsePage.aspx?id=ymN9YDaf2EqfcYs-_DkusZxiKEHoL1dKj33RlBZ_1KhUOVUyUjVJODZBTlIyU1lBWEtDWURUNklMVS4u&embed=true';
}

