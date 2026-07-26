import { ComponentFixture, TestBed } from '@angular/core/testing';

import { RegionPickerDialog } from './region-picker-dialog';

describe('RegionPickerDialog', () => {
  let component: RegionPickerDialog;
  let fixture: ComponentFixture<RegionPickerDialog>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [RegionPickerDialog],
    }).compileComponents();

    fixture = TestBed.createComponent(RegionPickerDialog);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
