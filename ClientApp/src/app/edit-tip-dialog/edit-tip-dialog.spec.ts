import { ComponentFixture, TestBed } from '@angular/core/testing';

import { EditTipDialog } from './edit-tip-dialog';

describe('EditTipDialog', () => {
  let component: EditTipDialog;
  let fixture: ComponentFixture<EditTipDialog>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [EditTipDialog],
    }).compileComponents();

    fixture = TestBed.createComponent(EditTipDialog);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
