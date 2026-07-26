import { ChangeDetectorRef, Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatIconModule } from '@angular/material/icon';
import { HeaderComponent } from '../shared/components/header/header';
import { TipService } from '../../services/tips.service';
import { UsersService } from '../../services/users.service';
import { forkJoin } from 'rxjs';

interface AdminStat {
  label: string;
  value: number;
  icon: string;
  color: 'sage' | 'rose' | 'ink';
}

@Component({
  selector: 'app-admin-dashboard',
  standalone: true,
  imports: [CommonModule, MatIconModule, HeaderComponent],
  templateUrl: './admin-dashboard.html',
  styleUrls: ['./admin-dashboard.scss'],
})
export class AdminDashboardComponent implements OnInit {
  loading = true;
  errorMessage = '';

  stats: AdminStat[] = [];

  // Tips breakdown by category, used for the bar chart
  categoryBreakdown: { label: string; count: number }[] = [];
  maxCategoryCount = 0;

  constructor(
    private readonly tipService: TipService,
    private readonly usersService: UsersService,
    private readonly cdr: ChangeDetectorRef
  ) {}

  ngOnInit(): void {
    forkJoin({
      tips: this.tipService.getAll(),
      users: this.usersService.getAllUsers(),
    }).subscribe({
      next: ({ tips, users }) => {
        const uniquePlants = new Set(
          tips
            .map((t: any) => t.plant?.id ?? t.idPlant)
            .filter((id: any) => id != null)
        );

        this.stats = [
          { label: 'Tips uploaded', value: tips.length, icon: 'eco', color: 'sage' },
          { label: 'Registered users', value: users.length, icon: 'group', color: 'rose' },
          { label: 'Plants registered', value: uniquePlants.size, icon: 'local_florist', color: 'ink' },
        ];

        this.buildCategoryBreakdown(tips);
        this.loading = false;
        this.cdr.detectChanges();
      },
      error: (err) => {
        console.error('Error loading statistics:', err);
        this.errorMessage = 'Unable to load statistics.';
        this.loading = false;
        this.cdr.detectChanges();
      },
    });
  }

  private buildCategoryBreakdown(tips: any[]): void {
    const counts = new Map<string, number>();
    for (const tip of tips) {
      const category = tip.category || 'Uncategorized';
      counts.set(category, (counts.get(category) ?? 0) + 1);
    }

    this.categoryBreakdown = Array.from(counts.entries())
      .map(([label, count]) => ({ label, count }))
      .sort((a, b) => b.count - a.count);

    this.maxCategoryCount = Math.max(...this.categoryBreakdown.map((c) => c.count), 1);
  }

  barWidth(count: number): number {
    return Math.round((count / this.maxCategoryCount) * 100);
  }
}