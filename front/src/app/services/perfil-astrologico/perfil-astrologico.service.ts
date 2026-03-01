import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { PerfilAstrologicoDto } from '../../models/persona/PerfilAstrologicoDto.model';

@Injectable({
  providedIn: 'root'
})
export class PerfilAstrologicoService {

  http = inject(HttpClient);

  private apiUrl = 'https://localhost:7000/api/PerfilAstrologico';

  getAll(): Observable<PerfilAstrologicoDto[]> {
    return this.http.get<PerfilAstrologicoDto[]>(this.apiUrl);
  }
}