import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Subject, tap } from 'rxjs';
import { CommentModel } from '../models/comment.interface';
import { CommentCreateModel } from '../models';

@Injectable({
  providedIn: 'root',
})
export class CommentService {
  private readonly apiUrl = 'https://localhost:7294/api/Comment';

  private readonly commentsChanged = new Subject<void>();

  public readonly commentsChanged$ = this.commentsChanged.asObservable();

  constructor(private readonly http: HttpClient) {}

  //GET /api/Comment
  getAllComments() {
    return this.http.get<CommentModel[]>(this.apiUrl);
  }

  //Get /api/Comment/id
  getCommentById(id: number) {
    return this.http.get<CommentModel>(`${this.apiUrl}/${id}`);
  }

  //POST /api/Comment
  createComment(comment: CommentCreateModel) {
    return this.http.post<CommentModel>(this.apiUrl, comment);
  }

  //PUT /api/Comment/id
  updateComment(id: number, comment: Partial<CommentModel>) {
    return this.http.put<CommentModel>(`${this.apiUrl}/${id}`, comment);
  }

  //DELETE /api/Comment/id
  deleteComment(id: string) {
    console.log(id);
    return this.http
      .delete<void>(`${this.apiUrl}/${id}`)
      .pipe(tap(() => this.commentsChanged.next()));
  }
}
