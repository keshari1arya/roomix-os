import { Component, Inject, ChangeDetectionStrategy } from '@angular/core';
import { MAT_DIALOG_DATA, MatDialogRef, MatDialogTitle, MatDialogContent, MatDialogActions, MatDialogClose } from '@angular/material/dialog';
import { MatButtonModule } from '@angular/material/button';
import { TranslateModule } from '@ngx-translate/core';

export type ConfirmDeleteDialogData = {
    titleKey?: string; // i18n key for title
    messageKey?: string; // i18n key for description
    entityNameKey?: string; // i18n key for singular entity name (e.g., 'Category')
    ids?: string[]; // optional array to show selected count
};

@Component({
    selector: 'rxos-confirm-delete-dialog',
    standalone: true,
    imports: [MatDialogTitle, MatDialogContent, MatDialogActions, MatDialogClose, MatButtonModule, TranslateModule],
    templateUrl: './confirm-delete.dialog.html',
    changeDetection: ChangeDetectionStrategy.OnPush
})
export class ConfirmDeleteDialogComponent {
    constructor(
        private readonly dialogRef: MatDialogRef<ConfirmDeleteDialogComponent>,
        @Inject(MAT_DIALOG_DATA) public data: ConfirmDeleteDialogData
    ) { }

    get itemCount(): number {
        return this.data?.ids?.length ?? 1;
    }

    onConfirm(): void {
        this.dialogRef.close('delete');
    }

    onCancel(): void {
        this.dialogRef.close();
    }
}


