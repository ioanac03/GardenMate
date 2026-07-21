import { ComponentFixture, TestBed } from '@angular/core/testing';

import { SelectPlantDialog } from './select-plant-dialog';

describe('SelectPlantDialog', () => {
  let component: SelectPlantDialog;
  let fixture: ComponentFixture<SelectPlantDialog>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [SelectPlantDialog],
    }).compileComponents();

    fixture = TestBed.createComponent(SelectPlantDialog);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
