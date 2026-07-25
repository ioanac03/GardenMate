import { ComponentFixture, TestBed } from '@angular/core/testing';

import { WateringReminderDialog } from './watering-reminder-dialog';

describe('WateringReminderDialog', () => {
  let component: WateringReminderDialog;
  let fixture: ComponentFixture<WateringReminderDialog>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [WateringReminderDialog],
    }).compileComponents();

    fixture = TestBed.createComponent(WateringReminderDialog);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
