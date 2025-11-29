import { Component, OnInit } from "@angular/core";
import { Store } from "@ngrx/store";
import { MaterialModule } from "src/app/material.module";
import { BrandingComponent } from "src/app/layouts/full/vertical/sidebar/branding.component";
import {
  FormsModule,
  ReactiveFormsModule,
  FormGroup,
  FormControl,
  Validators,
  AbstractControl,
} from "@angular/forms";
import { AppState } from "src/app/store/app.state";
import * as AuthActions from "../../store/auth.actions";
import { selectIsLoading, selectError } from "../../store/auth.selectors";
import { Observable } from "rxjs";
import { passwordStrengthValidator, passwordNotEqualValidator } from "../../../../shared/validators";

@Component({
  selector: "app-change-password",
  standalone: true,
  templateUrl: "./change-password.component.html",
  imports: [
    MaterialModule,
    FormsModule,
    ReactiveFormsModule,
  ],
})
export class ChangePasswordComponent implements OnInit {
  form!: FormGroup;
  isLoading$: Observable<boolean>;
  error$: Observable<string | null>;

  constructor(private store: Store<AppState>) {
    this.isLoading$ = this.store.select(selectIsLoading);
    this.error$ = this.store.select(selectError);
  }

  ngOnInit() {
    this.form = new FormGroup(
      {
        oldPassword: new FormControl("", [Validators.required]),
        newPassword: new FormControl("", [
          Validators.required,
          Validators.minLength(8),
          Validators.maxLength(100),
          passwordStrengthValidator()
        ]),
        confirmPassword: new FormControl("", [Validators.required]),
      },
      { validators: [this.passwordMatchValidator, passwordNotEqualValidator('oldPassword')] }
    );
  }

  passwordMatchValidator(control: AbstractControl) {
    const newPassword = control.get("newPassword");
    const confirmPassword = control.get("confirmPassword");

    if (
      newPassword &&
      confirmPassword &&
      newPassword.value !== confirmPassword.value
    ) {
      return { passwordMismatch: true };
    }
    return null;
  }

  submit() {
    if (this.form.valid) {
      const { oldPassword, newPassword, confirmPassword } = this.form.value;

      // Dispatch change password action with the correct parameters
      this.store.dispatch(
        AuthActions.changePassword({
          currentPassword: oldPassword,
          newPassword,
          confirmNewPassword: confirmPassword,
        })
      );
    }
  }
}