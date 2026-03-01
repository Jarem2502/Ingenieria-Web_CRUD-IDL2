import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CompatibilidadParejaDto } from '../../models/persona/CompatibilidadParejaDto.model';

@Injectable({
  providedIn: 'root'
})
export class CompatibilidadParejaService {

  http = inject(HttpClient);

  private apiUrl = 'https://localhost:7000/api/CompatibilidadPareja';

  getAll(): Observable<CompatibilidadParejaDto[]> {
    return this.http.get<CompatibilidadParejaDto[]>(this.apiUrl);
  }
}