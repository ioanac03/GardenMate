import { Injectable } from '@angular/core';
import { PlantModel } from '../models/plant.interface';

interface WateringConfig {
  intervalDays: number;   // la câte zile udă userul planta asta
  lastWatered: string;    // ISO date a ultimei udări
}

export interface WateringReminder {
  plantId: string;
  plantName: string;
  daysOverdue: number;
}

@Injectable({ providedIn: 'root' })
export class WateringReminderService {
  private readonly storageKey = 'wateringConfigs';

  // ---- citire/scriere config ----
  private getConfigs(): Record<string, WateringConfig> {
    const raw = localStorage.getItem(this.storageKey);
    return raw ? JSON.parse(raw) : {};
  }

  private saveConfigs(configs: Record<string, WateringConfig>): void {
    localStorage.setItem(this.storageKey, JSON.stringify(configs));
  }

  getConfig(plantId: string): WateringConfig | null {
    return this.getConfigs()[plantId] ?? null;
  }

  // setează intervalul (și pornește cronometrul de acum)
  setInterval(plantId: string, intervalDays: number): void {
    const configs = this.getConfigs();
    const existing = configs[plantId];
    configs[plantId] = {
      intervalDays,
     // lastWatered: existing?.lastWatered ?? new Date(Date.now() - 30 * 24 * 60 * 60 * 1000).toISOString(), //-> ca sa verificam ca merge
      lastWatered: existing?.lastWatered ?? new Date().toISOString(),
    };
    this.saveConfigs(configs);
  }


  markWatered(plantId: string): void {
    const configs = this.getConfigs();
    if (configs[plantId]) {
      configs[plantId].lastWatered = new Date().toISOString();
      this.saveConfigs(configs);
    }
  }

  // dezactivează reminderul pentru o plantă
  removeConfig(plantId: string): void {
    const configs = this.getConfigs();
    delete configs[plantId];
    this.saveConfigs(configs);
  }

  // calculează ce plante au nevoie de udare acum
  getDueReminders(plants: PlantModel[]): WateringReminder[] {
    const configs = this.getConfigs();
    const now = new Date();
    const reminders: WateringReminder[] = [];

    for (const plant of plants) {
      if (!plant.id) continue;
      const config = configs[plant.id];
      if (!config) continue; // planta nu are reminder setat

      const last = new Date(config.lastWatered);
      const diffMs = now.getTime() - last.getTime();
      const diffDays = Math.floor(diffMs / (1000 * 60 * 60 * 24));

      if (diffDays >= config.intervalDays) {
        reminders.push({
          plantId: plant.id,
          plantName: plant.name,
          daysOverdue: diffDays - config.intervalDays,
        });
      }
    }

    return reminders;
  }
}