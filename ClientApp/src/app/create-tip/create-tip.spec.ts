import { ComponentFixture, TestBed } from '@angular/core/testing';

import { CreateTip } from './create-tip';

describe('CreateTip', () => {
  let component: CreateTip;
  let fixture: ComponentFixture<CreateTip>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [CreateTip],
    }).compileComponents();

    fixture = TestBed.createComponent(CreateTip);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
