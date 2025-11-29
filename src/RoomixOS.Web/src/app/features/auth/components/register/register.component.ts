import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import {
    AbstractControl,
    FormControl,
    FormGroup,
    ReactiveFormsModule,
    Validators,
} from '@angular/forms';
import { Router, RouterModule } from '@angular/router';
import { Store } from '@ngrx/store';
import { TranslateModule } from '@ngx-translate/core';
import { BrandingComponent } from 'src/app/layouts/full/vertical/sidebar/branding.component';
import { MaterialModule } from '../../../../material.module';
import { AppState } from '../../../../store/app.state';
import * as AuthActions from '../../store/auth.actions';
import * as AuthSelectors from '../../store/auth.selectors';
import { passwordStrengthValidator, namePatternValidator } from '../../../../shared/validators';
@Component({
    selector: 'app-register',
    standalone: true,
    imports: [
        BrandingComponent,
        CommonModule,
        RouterModule,
        TranslateModule,
        MaterialModule,
        ReactiveFormsModule,
    ],
    templateUrl: './register.component.html',
})
export class RegisterComponent implements OnInit {
    isLoading$ = this.store.select(AuthSelectors.selectIsLoading);
    error$ = this.store.select(AuthSelectors.selectError);

    constructor(
        private router: Router,
        private store: Store<AppState>
    ) { }

    ngOnInit(): void {
        // Clear any previous auth errors when component initializes
        this.store.dispatch(AuthActions.clearAuthError());
    }

    form = new FormGroup({
        firstName: new FormControl('', [Validators.required, Validators.minLength(2), Validators.maxLength(50), namePatternValidator()]),
        lastName: new FormControl('', [Validators.required, Validators.minLength(2), Validators.maxLength(50), namePatternValidator()]),
        email: new FormControl('', [Validators.required, Validators.email, Validators.maxLength(255)]),
        password: new FormControl('', [Validators.required, Validators.minLength(8), Validators.maxLength(100), passwordStrengthValidator()]),
        confirmPassword: new FormControl('', [Validators.required, this.passwordMatchValidator]),
    });

    get f() {
        return this.form.controls;
    }

    submit() {
        if (this.form.valid) {
            const formValue = this.form.value;

            if (formValue.firstName && formValue.lastName && formValue.email && formValue.password) {
                this.store.dispatch(AuthActions.register({
                    email: formValue.email,
                    firstName: formValue.firstName,
                    lastName: formValue.lastName,
                    password: formValue.password
                }));
            }
        } else {
            // Mark all fields as touched to trigger validation display
            Object.keys(this.form.controls).forEach(key => {
                const control = this.form.get(key);
                control?.markAsTouched();
            });
        }
    }

    private passwordMatchValidator(control: AbstractControl) {
        return control.get('password')?.value === control.get('confirmPassword')?.value ? null : { passwordMatch: true };
    }

}
