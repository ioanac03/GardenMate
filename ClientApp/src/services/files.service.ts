import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { FileDownloadResult } from '../app/models/file-download-result.interface';

@Injectable({
  providedIn: 'root',
})
export class FileService {
  private readonly apiUrl = 'https://localhost:7294/api/File';

  constructor(private readonly http: HttpClient) {}

  // POST /api/File — matches UploadAsync, returns the generated file name
  uploadFile(file: File): Observable<string> {
    const formData = new FormData();
    formData.append('file', file, file.name);
    return this.http.post<string>(this.apiUrl, formData);
  }

  // GET /api/File/{fileName} — actual bytes, downloaded as a Blob
  getFile(fileName: string): Observable<Blob> {
    return this.http.get(`${this.apiUrl}/${fileName}`, {
      responseType: 'blob',
    });
  }

  // only add if you expose a metadata endpoint separate from the byte stream
  getFileInfo(fileName: string): Observable<FileDownloadResult> {
    return this.http.get<FileDownloadResult>(`${this.apiUrl}/${fileName}/info`);
  }

  downloadFile(fileName: string): void {
    this.getFile(fileName).subscribe((blob) => {
      const url = window.URL.createObjectURL(blob);
      const a = document.createElement('a');
      a.href = url;
      a.download = fileName;
      a.click();
      window.URL.revokeObjectURL(url);
    });
  }
}
