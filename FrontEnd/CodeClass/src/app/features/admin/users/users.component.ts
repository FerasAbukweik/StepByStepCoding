import { ToastService } from '../../../core/services/local/toast-service';
import { ChangeDetectionStrategy, Component, DestroyRef, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { RouterLink } from '@angular/router';
import { UsersService } from '../../../core/services/data/users-service';
import { AuthService } from '../../../core/services/data/auth-service';
import { UserRole } from '../../../core/enums/user-role';
import { IconComponent } from '../../../shared/components/icon/icon.component';
import { PageHeaderComponent } from '../../../shared/components/page-header/page-header.component';

@Component({
  selector: 'app-users',
  imports: [ReactiveFormsModule, RouterLink, PageHeaderComponent, IconComponent],
  providers: [UsersService],
  templateUrl: './users.component.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class UsersComponent {
  protected readonly UserRole = UserRole;
  protected readonly service = inject(UsersService);
  protected readonly auth = inject(AuthService);
  protected readonly created = signal('');
  protected readonly instructorRole = 2;
  protected readonly studentRole = 3;
  private readonly toast = inject(ToastService);
  private readonly destroy = inject(DestroyRef);
  private readonly formBuilder = inject(FormBuilder).nonNullable;

  protected readonly form = this.formBuilder.group({
    fullName: ['', [Validators.required, Validators.maxLength(250)]],
    email: ['', [Validators.required, Validators.email, Validators.maxLength(256)]],
    studentId: ['', [Validators.required, Validators.pattern(/\S/), Validators.maxLength(256)]],
    password: ['', [Validators.required, Validators.minLength(8), Validators.maxLength(128)]],
    role: this.studentRole,
  });

  save(): void {
    this.form.markAllAsTouched();
    const value = this.form.getRawValue();
    if (this.form.invalid || this.service.saving() || !value.fullName.trim()) return;

    this.service
      .create({
        fullName: value.fullName.trim(),
        email: value.email.trim(),
        studentId: value.studentId.trim(),
        password: value.password,
        role: value.role,
      })
      .pipe(takeUntilDestroyed(this.destroy))
      .subscribe(() => {
        this.toast.success('Account created.');
        this.created.set(value.email.trim());
        this.form.reset({
          fullName: '',
          email: '',
          studentId: '',
          password: '',
          role: this.studentRole,
        });
      });
  }
}
