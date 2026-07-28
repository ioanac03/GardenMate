import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatIconModule } from '@angular/material/icon';
import {
  WateringReminderService,
  WateringReminder,
} from '../../../../services/watering-reminder.service';
import { UsersService } from '../../../../services/users.service';
import { AuthService } from '../../../../services/auth.service';

@Component({
  selector: 'app-watering-toasts',
  standalone: true,
  imports: [CommonModule, MatIconModule],
  templateUrl: './watering-toasts.html',
  styleUrl: './watering-toasts.scss',
})
export class WateringToastsComponent implements OnInit {
  reminders: WateringReminder[] = [];

  constructor(
    private reminderService: WateringReminderService,
    private usersService: UsersService,
    private authService: AuthService,
    private cdr: ChangeDetectorRef,
  ) {}

  ngOnInit(): void {
    this.checkReminders();
    // reverifică din oră în oră cât timp aplicația e deschisă

    setInterval(() => this.checkReminders(), 10 * 1000);
    // aici 60*60*1000 ca sa verofice din ora in ora
  }

  private checkReminders(): void {
    const userId = this.authService.getUserId();
    console.log('TOAST userId:', userId);
    if (!userId) return;

    this.usersService.getUserById(userId).subscribe({
      next: (user) => {
        const plants = user.plants ?? [];
        console.log(
          'TOAST plants:',
          plants.map((p) => p.id),
        );

        this.reminders = this.reminderService.getDueReminders(plants);
        console.log('TOAST due reminders:', this.reminders);
        this.cdr.detectChanges();
      },
    });
  }

  watered(reminder: WateringReminder): void {
    this.reminderService.markWatered(reminder.plantId);
    this.reminders = this.reminders.filter((r) => r.plantId !== reminder.plantId);
  }

  dismiss(reminder: WateringReminder): void {
    // ascunde doar pentru sesiunea asta (nu resetează cronometrul)
    this.reminders = this.reminders.filter((r) => r.plantId !== reminder.plantId);
  }
}
