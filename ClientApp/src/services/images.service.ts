import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Subject, tap } from 'rxjs';
import { ImageModel } from '../app/models/image.interface';
import { ImageCreateModel } from '../app/models';

@Injectable({
  providedIn: 'root',
})
export class ImageService {
  private readonly apiUrl = 'https://localhost:7294/api/Image';

  private readonly imagesChanged = new Subject<void>();

  public readonly imagesChanged$ = this.imagesChanged.asObservable();

  constructor(private readonly http: HttpClient) {}

  //GET /api/Image
  getAllImages() {
    return this.http.get<ImageModel[]>(this.apiUrl);
  }

  //Get /api/Image/id
  getImageById(id: string) {
    return this.http.get<ImageModel>(`${this.apiUrl}/${id}`);
  }

  //POST /api/Image
  createImage(image: FormData) {
    return this.http.post<ImageModel>(`${this.apiUrl}/upload`, image);
  }

  //PUT /api/Image/id
  updateImage(id: number, image: Partial<ImageModel>) {
    return this.http.put<ImageModel>(`${this.apiUrl}/${id}`, image);
  }

  //DELETE /api/Image/id
  deleteImage(id: number) {
    return this.http
      .delete<void>(`${this.apiUrl}/${id}`)
      .pipe(tap(() => this.imagesChanged.next()));
  }
  uploadImage(file: File, userId: string, plantId: string) {
  const formData = new FormData();
  formData.append('file', file, file.name);
  formData.append('userId', userId);
  formData.append('plantId', plantId);
  return this.http.post<ImageCreateModel>(`${this.apiUrl}/upload`, formData);
}
}
