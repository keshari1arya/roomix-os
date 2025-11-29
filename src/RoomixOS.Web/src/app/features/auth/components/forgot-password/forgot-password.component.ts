import { CommonModule } from '@angular/common';
import { ChangeDetectionStrategy, Component, OnInit } from '@angular/core';
import { FormControl, FormGroup, FormsModule, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router, RouterModule } from '@angular/router';
import { Store } from '@ngrx/store';
import { TranslateModule } from '@ngx-translate/core';
import { MaterialModule } from '../../../../material.module';
import { AppState } from '../../../../store/app.state';
import * as AuthActions from '../../store/auth.actions';
import * as AuthSelectors from '../../store/auth.selectors';

@Component({
    selector: 'app-forgot-password',
    standalone: true,
    imports: [
        CommonModule,
        FormsModule,
        ReactiveFormsModule,
        RouterModule,
        TranslateModule,
        MaterialModule
    ],
    templateUrl: './forgot-password.component.html',
    styleUrls: [],
    changeDetection: ChangeDetectionStrategy.OnPush
})
export class ForgotPasswordComponent implements OnInit {
    form = new FormGroup({
        email: new FormControl('', [Validators.required, Validators.email, Validators.maxLength(255)])
    });

    isLoading$ = this.store.select(AuthSelectors.selectIsLoading);
    error$ = this.store.select(AuthSelectors.selectError);

    constructor(
        private store: Store<AppState>,
        private router: Router
    ) { }

    ngOnInit(): void {
        // Clear any previous errors when component initializes
        this.store.dispatch(AuthActions.clearError());
    }

    get f() {
        return this.form.controls;
    }

    submit(): void {
        if (this.form.valid) {
            const credentials = this.form.value;
            if (credentials.email) {
                this.store.dispatch(AuthActions.forgotPassword({
                    email: credentials.email
                }));
            }
        } else {
            // Mark all fields as touched to show validation errors
            Object.keys(this.form.controls).forEach(key => {
                const control = this.form.get(key);
                if (control) {
                    control.markAsTouched();
                }
            });
        }
    }

    onBackToLogin(): void {
        this.router.navigate(['/auth/login']);
    }
}
