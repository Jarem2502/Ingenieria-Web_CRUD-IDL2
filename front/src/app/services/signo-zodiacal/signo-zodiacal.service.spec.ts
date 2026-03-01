import { TestBed } from '@angular/core/testing';
import { SignoZodiacalService } from './signo-zodiacal.service';

describe('SignoZodiacalService', () => {
  let service: SignoZodiacalService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(SignoZodiacalService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});