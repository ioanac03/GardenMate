import { ComponentFixture, TestBed } from '@angular/core/testing';

import { PlantRequiredModal } from './plant-required-modal';

describe('PlantRequiredModal', () => {
  let component: PlantRequiredModal;
  let fixture: ComponentFixture<PlantRequiredModal>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [PlantRequiredModal],
    }).compileComponents();

    fixture = TestBed.createComponent(PlantRequiredModal);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
