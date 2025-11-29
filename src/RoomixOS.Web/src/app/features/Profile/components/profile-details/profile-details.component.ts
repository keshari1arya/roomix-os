import { Component, Input, Output, EventEmitter } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MaterialModule } from 'src/app/material.module';
import { IconModule } from 'src/app/icon/icon.module';
import { MatDialog } from '@angular/material/dialog';
import { ProfileDetailsRequest, ProfileDetailsResponse } from 'src/app/api-client';
import { EditProfileDialogComponent, EditProfileDialogData } from './edit-profile-dialog.component';

@Component({
    selector: 'app-profile-details',
    templateUrl: './profile-details.component.html',
    imports: [
        CommonModule,
        MaterialModule,
        IconModule
    ],
    standalone: true
})
export class ProfileDetailsComponent {
    @Input() profile: ProfileDetailsResponse | null = null;
    @Output() profileUpdated = new EventEmitter<ProfileDetailsRequest>();

    constructor(private dialog: MatDialog) {}

    openEditDialog(): void {
        if (!this.profile) return;

        const dialogData: EditProfileDialogData = {
            profile: this.profile
        };

        const dialogRef = this.dialog.open(EditProfileDialogComponent, {
            width: '500px',
            data: dialogData,
            disableClose: false,
            autoFocus: true
        });

        dialogRef.afterClosed().subscribe(result => {
            if (result) {
                this.profileUpdated.emit(result);
            }
        });
    }
}