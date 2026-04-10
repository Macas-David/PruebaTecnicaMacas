import { ComponentFixture, TestBed } from '@angular/core/testing';

import { SalaCrud } from './sala-crud';

describe('SalaCrud', () => {
  let component: SalaCrud;
  let fixture: ComponentFixture<SalaCrud>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [SalaCrud]
    })
    .compileComponents();

    fixture = TestBed.createComponent(SalaCrud);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
