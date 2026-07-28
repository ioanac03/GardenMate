import { ChangeDetectorRef, Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { MatIconModule } from '@angular/material/icon';
import { HeaderComponent } from '../shared/components/header/header';
import { TipService } from '../../services/tips.service';
import { UsersService } from '../../services/users.service';
import { PlantService } from '../../services/plants.service';
import { CommentService } from '../../services/comments.service';
import { forkJoin } from 'rxjs';
import { ContactReport } from '../../models/contact-report.interface';
import { ContactReportsService } from '../../services/contact-reports.service';

interface AdminStat {
  label: string;
  value: number;
  icon: string;
  color: 'sage' | 'rose' | 'ink';
}

interface ActiveUser {
  username: string;
  profilePicture: string;
  tipsLastMonth: number;
  commentsLastMonth: number;
  totalActivity: number;
}

const THIRTY_DAYS_MS = 30 * 24 * 60 * 60 * 1000;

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

  categoryBreakdown: { label: string; count: number }[] = [];
  maxCategoryCount = 0;

  plantTypeBreakdown: { label: string; count: number }[] = [];
  maxPlantTypeCount = 0;

  topActiveUsers: ActiveUser[] = [];

  constructor(
    private readonly tipService: TipService,
    private readonly usersService: UsersService,
    private readonly plantsService: PlantService,
    private readonly commentService: CommentService,
    private readonly cdr: ChangeDetectorRef,
    private readonly reportsService: ContactReportsService
  ) {}
  
  ngOnInit(): void {
    forkJoin({
      tips: this.tipService.getAll(),
      users: this.usersService.getAllUsers(),
      reports: this.reportsService.getReports(),
      plants: this.plantsService.getAllPlants(),
      comments: this.commentService.getAllComments(),

    }).subscribe({
      next: ({ tips, users, plants, comments, reports }) => {
        this.reports = reports;
        const uniquePlants = new Set(
          tips.map((t: any) => t.plant?.id ?? t.idPlant).filter((id: any) => id != null),
        );

        this.stats = [
          { label: 'Tips uploaded', value: tips.length, icon: 'eco', color: 'sage' },
          { label: 'Registered users', value: users.length, icon: 'group', color: 'rose' },
          {
            label: 'Plants registered',
            value: uniquePlants.size,
            icon: 'local_florist',
            color: 'ink',
          },
        ];

        this.buildCategoryBreakdown(tips);
        this.buildPlantTypeBreakdown(plants);
        this.buildTopActiveUsers(users, tips, comments);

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

  private buildPlantTypeBreakdown(plants: any[]): void {
    const counts = new Map<string, number>();
    for (const plant of plants) {
      const type = plant.plantType || 'Unknown';
      counts.set(type, (counts.get(type) ?? 0) + 1);
    }
    this.plantTypeBreakdown = Array.from(counts.entries())
      .map(([label, count]) => ({ label, count }))
      .sort((a, b) => b.count - a.count);
    this.maxPlantTypeCount = Math.max(...this.plantTypeBreakdown.map((c) => c.count), 1);
  }

  private buildTopActiveUsers(users: any[], tips: any[], comments: any[]): void {
    const cutoff = Date.now() - THIRTY_DAYS_MS;

    const tipsByUser = this.countByUserInLastMonth(tips, cutoff);
    const commentsByUser = this.countByUserInLastMonth(comments, cutoff);

    this.topActiveUsers = users
      .map((u: any) => {
        const tipsLastMonth = tipsByUser.get(u.id) ?? 0;
        const commentsLastMonth = commentsByUser.get(u.id) ?? 0;

        return {
          username: u.username,
          profilePicture: u.profilePicture,
          tipsLastMonth,
          commentsLastMonth,
          totalActivity: tipsLastMonth + commentsLastMonth,
        };
      })
      .filter((u) => u.totalActivity > 0)
      .sort((a, b) => b.totalActivity - a.totalActivity)
      .slice(0, 3);
  }

  private countByUserInLastMonth(items: any[], cutoff: number): Map<string, number> {
    const counts = new Map<string, number>();
    for (const item of items) {
      const itemDate = new Date(item.date).getTime();
      if (itemDate >= cutoff) {
        counts.set(item.idUser, (counts.get(item.idUser) ?? 0) + 1);
      }
    }
    return counts;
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
  plantTypeBarWidth(count: number): number {
    return Math.round((count / this.maxPlantTypeCount) * 100);
  }
}
