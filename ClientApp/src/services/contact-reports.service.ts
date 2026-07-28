import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';

import { ContactReport } from '../models/contact-report.interface';

@Injectable({
  providedIn: 'root'
})
export class ContactReportsService {
  private readonly apiUrl =
    'https://localhost:7294/api/contact-reports';

  constructor(private readonly http: HttpClient) {}

  getReports(): Observable<ContactReport[]> {
    return this.http.get<ContactReport[]>(this.apiUrl);
  }
}