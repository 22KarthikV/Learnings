import { Routes } from '@angular/router';
import { TransactionsListComponent } from './transactions-list/transactions-list.component';
import { TransactionFormComponent } from './transaction-form/transaction-form.component';

export const TRANSACTIONS_ROUTES: Routes = [
  { path: '', component: TransactionsListComponent },
  { path: 'new', component: TransactionFormComponent },
  { path: ':id/edit', component: TransactionFormComponent }
];