import { Routes } from '@angular/router';
import { AccountsListComponent } from './accounts-list/accounts-list.component';
import { AccountFormComponent } from './account-form/account-form.component';

export const ACCOUNTS_ROUTES: Routes = [
  { path: '', component: AccountsListComponent },
  { path: 'new', component: AccountFormComponent },
  { path: ':id/edit', component: AccountFormComponent }
];