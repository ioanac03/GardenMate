import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable, Subject, tap } from 'rxjs';
import { TipModel, TipWithPlantModel, TipCreateModel } from '../app/models';

@Injectable({
  providedIn: 'root',
})
export class TipService {
  private readonly apiUrl = 'https://localhost:7294/api/Tip';

  private readonly tipsChanged = new Subject<void>();
  public readonly tipsChanged$ = this.tipsChanged.asObservable();

  constructor(private readonly http: HttpClient) {}

  // GET /api/Tip — with nested Plant + Comments
  getAll(): Observable<TipWithPlantModel[]> {
    return this.http.get<TipWithPlantModel[]>(this.apiUrl);
  }

  // GET /api/Tip/{id} — with nested Plant + Comments
  getById(id: string): Observable<TipWithPlantModel> {
    return this.http.get<TipWithPlantModel>(`${this.apiUrl}/${id}`);
  }

  // GET /api/Tip/category/{category} — flat TipModel
  getByCategory(category: number): Observable<TipModel[]> {
    return this.http.get<TipModel[]>(`${this.apiUrl}/category/${category}`);
  }

  // GET /api/Tip/season/{season} — flat TipModel
  getBySeason(season: number): Observable<TipModel[]> {
    return this.http.get<TipModel[]>(`${this.apiUrl}/season/${season}`);
  }

  // GET /api/Tip/type/{plantType} — TipWithPlantModel
  getByType(plantType: number): Observable<TipWithPlantModel[]> {
    return this.http.get<TipWithPlantModel[]>(`${this.apiUrl}/type/${plantType}`);
  }

  // GET /api/Tip/difficulty/{difficulty} — TipWithPlantModel
  getByDifficulty(difficulty: number): Observable<TipWithPlantModel[]> {
    return this.http.get<TipWithPlantModel[]>(`${this.apiUrl}/difficulty/${difficulty}`);
  }

  // GET /api/Tip/plant/{plantId} — flat TipModel
  getByPlantId(plantId: string): Observable<TipModel[]> {
    return this.http.get<TipModel[]>(`${this.apiUrl}/plant/${plantId}`);
  }

  // GET /api/Tip/search?keyword= — flat TipModel
  searchByKeyword(keyword: string): Observable<TipModel[]> {
    //const params = new HttpParams().set('keyword', keyword);
    return this.http.get<TipModel[]>(`${this.apiUrl}/search/${ keyword }`);
  }

  // POST /api/Tip
  createTip(model: TipCreateModel): Observable<void> {
    return this.http.post<void>(this.apiUrl, model).pipe(tap(() => this.tipsChanged.next()));
  }

  // PUT /api/Tip/{id}
  updateTip(id: string, model: TipCreateModel): Observable<void> {
    return this.http
      .put<void>(`${this.apiUrl}/${id}`, model)
      .pipe(tap(() => this.tipsChanged.next()));
  }

  // DELETE /api/Tip/{id}
  deleteTip(id: string): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${id}`).pipe(tap(() => this.tipsChanged.next()));
  }
}
