import { ChangeDetectorRef, Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { MatIconModule } from '@angular/material/icon';
import { HeaderComponent } from '../shared/components/header/header';
import { TipService } from '../../services/tips.service';
import { UsersService } from '../../services/users.service';
import { forkJoin } from 'rxjs';
import { ContactReport } from '../../models/contact-report.interface';
import { ContactReportsService } from '../../services/contact-reports.service';

interface AdminStat {
  label: string;
  value: number;
  icon: string;
  color: 'sage' | 'rose' | 'ink';
}

@Component({
  selector: 'app-admin-dashboard',
  standalone: true,
  imports: [CommonModule, FormsModule, MatIconModule, HeaderComponent],
  templateUrl: './admin-dashboard.html',
  styleUrls: ['./admin-dashboard.scss'],
})
export class AdminDashboardComponent implements OnInit {
  reports: ContactReport[] = [];
  selectedTopic = 'All';

  loading = true;
  errorMessage = '';

  stats: AdminStat[] = [];

  // Tips breakdown by category, used for the bar chart
  categoryBreakdown: { label: string; count: number }[] = [];
  maxCategoryCount = 0;

  constructor(
    private readonly tipService: TipService,
    private readonly usersService: UsersService,
    private readonly cdr: ChangeDetectorRef,
    private readonly reportsService: ContactReportsService
  ) {}
  
  ngOnInit(): void {
    forkJoin({
      tips: this.tipService.getAll(),
      users: this.usersService.getAllUsers(),
      reports: this.reportsService.getReports(),
    }).subscribe({
      next: ({ tips, users, reports }) => {
        this.reports = reports;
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

  get topics(): string[] {
    return [
      'All',
      ...new Set(
        this.reports
          .map(report => report.topic)
          .filter(Boolean)
      )
    ];
  }

  get filteredReports(): ContactReport[] {
    if (this.selectedTopic === 'All') {
      return this.reports;
    }

    return this.reports.filter(
      report => report.topic === this.selectedTopic
    );
  }

  getTopicCount(topic: string): number {
    return this.reports.filter(
      report => report.topic === topic
    ).length;
  }

  loadReports(): void {
  this.loading = true;
  this.errorMessage = '';

  this.reportsService.getReports().subscribe({
    next: (reports) => {
      this.reports = reports;
      this.loading = false;
      this.cdr.detectChanges();
    },
    error: (err) => {
      console.error('Error loading reports:', err);
      this.errorMessage = 'Unable to load contact reports.';
      this.loading = false;
      this.cdr.detectChanges();
    }
  });
}
}