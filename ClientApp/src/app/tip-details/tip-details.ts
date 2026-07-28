import { ChangeDetectorRef, Component, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, Router } from '@angular/router';
import { MatMenuModule } from '@angular/material/menu';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { FormsModule } from '@angular/forms';
import { HeaderComponent } from '../shared/components/header/header';
import { CommentCreateModel, CommentModel, TipWithPlantModel } from '../../models';
import { ImageService } from '../../services/images.service';
import { TipService } from '../../services/tips.service';
import { CommentService } from '../../services/comments.service';
import { AuthService } from '../../services/auth.service';
import { ProfilePictures } from '../../shared/enums/profile-picture.enum';
import { MatDialog } from '@angular/material/dialog';
import { ConfirmDeleteModal } from '../shared/components/confirm-delete-modal/confirm-delete-modal';
import { EditTipDialog, EditTipDialogData } from '..//edit-tip-dialog/edit-tip-dialog';

export interface ExtendedTipWithPlantModel extends TipWithPlantModel {
  imageUrl?: string;
  username?: string;
  profilePicture?: string;
  imageId?: string;
  userId?: string;
  comments: ExtendedCommentModel[];
}
export interface ExtendedCommentModel extends CommentModel {
  username?: string;
  profilePicture?: string;
  isOwn?: boolean;
}

@Component({
  selector: 'app-tip-details',
  imports: [
    CommonModule,
    FormsModule,
    MatMenuModule,
    MatButtonModule,
    MatIconModule,
    HeaderComponent,
  ],
  templateUrl: './tip-details.html',
  styleUrls: ['./tip-details.scss'],
})
export class TipDetailsComponent {
  newComment = '';
  commentError: string | null = null;
  readonly allowedTextRegex = /^[a-zA-Z0-9_ -?"'.!,]+$/;
  readonly maxCommentLength = 500;
  private readonly apiBaseUrl = 'https://localhost:7294';
  placeholderImage =
    'https://plus.unsplash.com/premium_vector-1754386399250-e1add8d169e1?w=600&auto=format&fit=crop&q=60&ixlib=rb-4.1.0&ixid=M3wxMjA3fDB8MHxwaG90by1yZWxhdGVkfDkxfHx8ZW58MHx8fHx8';
  isOwnTip = false;
  canManageTip = false;
  tip: ExtendedTipWithPlantModel | null = null;
  isExpanded = false;
  

  constructor(
    private readonly cdr: ChangeDetectorRef,
    private readonly route: ActivatedRoute,
    private readonly router: Router,
    private readonly imageService: ImageService,
    private readonly tipService: TipService,
    private readonly commentService: CommentService,
    public readonly authService: AuthService,
    private readonly dialog: MatDialog,
  ) {}

  hasValue(val: unknown): boolean {
    return val !== undefined && val !== null && val !== '';
  }

  ngOnInit(): void {
    const id = this.route.snapshot.paramMap.get('id');
    if (!id) {
      return;
    }

    this.tipService.getById(id).subscribe({
      next: (tip) => {
        this.tip = this.buildExtendedTip(tip);
        this.loadImageForTip();
      },
      error: (err) => {
        console.error('Eroare la încărcarea tip-ului:', err);
      },
    });
  }

  private buildExtendedTip(tip: TipWithPlantModel): ExtendedTipWithPlantModel {
    const currentUserId = this.authService.getUserId();
    this.canManageTip = this.authService.isAdmin() || tip.idUser === currentUserId;
    this.isOwnTip = tip.idUser === currentUserId;

    const sortedComments = [...(tip.comments ?? [])].sort(
      (a, b) => new Date(a.date).getTime() - new Date(b.date).getTime(),
    );

    return {
      ...tip,
      imageUrl: this.placeholderImage,
      username: tip.user?.username ?? 'Anonymous',
      profilePicture: this.resolveProfilePicture(tip.user?.profilePicture),
      comments: sortedComments.map((comment) => ({
        ...comment,
        username: comment.user?.username ?? 'Anonymous',
        profilePicture: this.resolveProfilePicture(comment.user?.profilePicture),
        isOwn: !!currentUserId && comment.idUser === currentUserId,
      })),
    };
  }
  private loadImageForTip(): void {
    if (!this.tip) {
      return;
    }

    const imgId = this.tip.idImage ?? (this.tip as { imageId?: string }).imageId;
    if (!imgId) {
      return;
    }

    this.imageService.getImageById(imgId).subscribe({
      next: (img) => {
        if (img?.filePath && this.tip) {
          const cleanPath = img.filePath.replace(/\\/g, '/');
          const formattedPath = cleanPath.startsWith('/') ? cleanPath : `/${cleanPath}`;
          this.tip.imageUrl = `${this.apiBaseUrl}${formattedPath}`;
          this.cdr.detectChanges();
        }
      },
      error: (err) => {
        console.error('Eroare la încărcarea imaginii tipului:', err);
      },
    });
  }

  private resolveProfilePicture(profilePicture: unknown): string {
    if (profilePicture == null) {
      return '/profile-pictures/1.png';
    }

    if (typeof profilePicture === 'object') {
      if ('profilePicture' in (profilePicture as any)) {
        return this.resolveProfilePicture((profilePicture as any).profilePicture);
      }
    }

    const value = String(profilePicture);
    const pictures = Object.values(ProfilePictures) as string[];

    if (/^\d+$/.test(value)) {
      const index = parseInt(value, 10);
      return pictures[index] ?? '/profile-pictures/1.png';
    }

    if (pictures.includes(value)) {
      return value;
    }

    const enumValue = (ProfilePictures as Record<string, string>)[value];
    if (enumValue) {
      return enumValue;
    }

    if (value.startsWith('/profile-pictures/')) {
      return value;
    }

    return '/profile-pictures/1.png';
  }
  onCommentInput(): void {
  if (this.commentError) {
    this.commentError = null;
  }
}

    addComment(): void {
    const text = this.newComment.trim();

    if (!text) {
      this.commentError = 'Comment is required.';
      return;
    }

    if (text.length > this.maxCommentLength) {
      this.commentError = `Comment cannot be longer than ${this.maxCommentLength} characters.`;
      return;
    }

    if (!this.allowedTextRegex.test(text)) {
      this.commentError = 'Comments can only contain letters, numbers, spaces, underscore and dash.';
      return;
    }

    this.commentError = null;

    if (!this.tip?.id) {
      return;
    }

    const userId = this.authService.getUserId();
    if (!userId) {
      return;
    }

    const newComment: CommentCreateModel = {
      idUser: userId,
      idTip: this.tip.id,
      description: text,
      date: new Date().toISOString().split('T')[0],
    };

    this.commentService.createComment(newComment).subscribe({
      next: (savedComment) => {
        const enrichedComment: ExtendedCommentModel = {
          ...savedComment,
          username: savedComment.user?.username ?? this.authService.getUsername() ?? 'You',
          profilePicture: this.authService.profilePicture(),
          isOwn: true,
        };

        this.tip!.comments = [...this.tip!.comments, enrichedComment];
        this.newComment = '';
        this.commentError = null;
        this.cdr.detectChanges();
      },
      error: (err) => {
        console.error('Error adding comment', err);
        this.commentError = 'An error occurred while submitting the comment.';
        this.cdr.detectChanges();
      },
    });
  }

  editTip(): void {
    if (!this.tip) {
      return;
    }

    const dialogRef = this.dialog.open<EditTipDialog, EditTipDialogData, boolean>(EditTipDialog, {
      width: '600px',
      data: { tip: this.tip },
    });

    dialogRef.afterClosed().subscribe((updated) => {
      if (updated) {
        this.reloadTip();
      }
    });
  }

  openDeleteTipDialog(): void {
    const dialogRef = this.dialog.open(ConfirmDeleteModal, {
      width: '400px',
      data: { type: 'tip' },
    });

    dialogRef.afterClosed().subscribe((confirmed: boolean) => {
      if (confirmed) {
        this.deleteTip();
      }
    });
  }

  deleteTip(): void {
    if (!this.tip?.id) {
      return;
    }

    this.tipService.deleteTip(this.tip.id).subscribe({
      next: () => {
        this.router.navigate(['/tips']);
      },
      error: (err) => {
        console.error('Eroare la ștergerea tip-ului:', err);
      },
    });
  }

  openDeleteCommentDialog(comment: CommentModel): void {
    const dialogRef = this.dialog.open(ConfirmDeleteModal, {
      width: '400px',
      data: { type: 'comment' },
    });

    dialogRef.afterClosed().subscribe((confirmed: boolean) => {
      if (confirmed) {
        this.deleteComment(comment);
      }
    });
  }

  deleteComment(comment: CommentModel): void {
    this.commentService.deleteComment(comment.id).subscribe({
      next: () => {
        this.reloadTip();
      },
      error: (err) => {
        console.error(err);
      },
    });
  }

  toggleDetails(): void {
    this.isExpanded = !this.isExpanded;
  }

  private reloadTip(): void {
    if (!this.tip?.id) {
      return;
    }

    this.tipService.getById(this.tip.id).subscribe({
      next: (tip) => {
        this.tip = this.buildExtendedTip(tip);
        this.loadImageForTip();
        this.cdr.detectChanges();
      },
      error: (err) => console.error('Eroare la reîncărcarea tip-ului:', err),
    });
  }
}
