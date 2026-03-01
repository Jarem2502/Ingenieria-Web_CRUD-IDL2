import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { SignoZodiacalDto } from '../../models/persona/SignoZodiacalDto.model';

@Injectable({
  providedIn: 'root'
})
export class SignoZodiacalService {

  // inyectar el servicio de httpclient
  http = inject(HttpClient);

  private apiUrl = 'https://localhost:7000/api/SignoZodiacal';

  getAll(): Observable<SignoZodiacalDto[]> {
    return this.http.get<SignoZodiacalDto[]>(this.apiUrl);
  }
}