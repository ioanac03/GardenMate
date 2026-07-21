import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Subject, tap } from 'rxjs';
import { PlantModel } from '../app/models/plant.interface';

@Injectable({
  providedIn: 'root',
})
export class PlantService {
  private readonly apiUrl = 'https://localhost:7294/api/Plant';

  private readonly plantsChanged = new Subject<void>();

  public readonly plantsChanged$ = this.plantsChanged.asObservable();

  constructor(private readonly http: HttpClient) {}

  //GET /api/Plant
  getAllPlants() {
    return this.http.get<PlantModel[]>(this.apiUrl);
  }

  //Get /api/Plant/id
  getPlantById(id: number) {
    return this.http.get<PlantModel>(`${this.apiUrl}/${id}`);
  }

  //POST /api/Plant
  createPlant(plant: PlantModel) {
    return this.http.post<PlantModel>(this.apiUrl, plant);
  }

  //PUT /api/Plant/id
  updatePlant(id: number, plant: Partial<PlantModel>) {
    return this.http.put<PlantModel>(`${this.apiUrl}/${id}`, plant);
  }

  //DELETE /api/Plant/id
  deletePlant(id: number) {
    return this.http
      .delete<void>(`${this.apiUrl}/${id}`)
      .pipe(tap(() => this.plantsChanged.next()));
  }
}
