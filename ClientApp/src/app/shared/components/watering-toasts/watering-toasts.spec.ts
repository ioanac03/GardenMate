import { ComponentFixture, TestBed } from '@angular/core/testing';

import { WateringToasts } from './watering-toasts';

describe('WateringToasts', () => {
  let component: WateringToasts;
  let fixture: ComponentFixture<WateringToasts>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [WateringToasts],
    }).compileComponents();

    fixture = TestBed.createComponent(WateringToasts);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
