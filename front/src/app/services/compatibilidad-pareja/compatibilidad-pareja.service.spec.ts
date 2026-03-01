import { TestBed } from '@angular/core/testing';
import { CompatibilidadParejaService } from './compatibilidad-pareja.service';

describe('CompatibilidadParejaService', () => {
  let service: CompatibilidadParejaService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(CompatibilidadParejaService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});