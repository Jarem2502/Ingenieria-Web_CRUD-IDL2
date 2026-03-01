import { TestBed } from '@angular/core/testing';
import { PerfilAstrologicoService } from './perfil-astrologico.service';

describe('PerfilAstrologicoService', () => {
  let service: PerfilAstrologicoService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(PerfilAstrologicoService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});