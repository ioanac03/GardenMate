import { ComponentFixture, TestBed } from '@angular/core/testing';

import { TipDetails } from './tip-details';

describe('TipDetails', () => {
  let component: TipDetails;
  let fixture: ComponentFixture<TipDetails>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [TipDetails],
    }).compileComponents();

    fixture = TestBed.createComponent(TipDetails);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
