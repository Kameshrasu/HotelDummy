import { TestBed } from '@angular/core/testing';

import { Hotelcards } from './hotelcards';

describe('Hotelcards', () => {
  let service: Hotelcards;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(Hotelcards);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
