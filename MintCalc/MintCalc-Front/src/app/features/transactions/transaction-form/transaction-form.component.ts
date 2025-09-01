import { Component, OnInit } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { Account } from '../../../core/models/account.model';
import { Transaction, TransactionType } from '../../../core/models/transaction.model';
import { AccountService } from '../../../core/services/account.service';
import { CategoryService } from '../../../core/services/category.service';
import { TransactionService } from '../../../core/services/transaction.service';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Category } from '../../../core/models/category.model';

@Component({
  selector: 'app-transaction-form',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './transaction-form.component.html',
  styleUrl: './transaction-form.component.css'
})
export class TransactionFormComponent implements OnInit {
  transaction: Transaction = {
    id: '',
    date: new Date(),
    description: '',
    amount: 0,
    type: TransactionType.Expense,
    accountId: '',
    categoryId: ''
  };
  isEditMode = false;
  transactionTypes = Object.values(TransactionType);
  accounts: Account[] = [];
  categories: Category[] = [];

  constructor(
    private transactionService: TransactionService,
    private accountService: AccountService,
    private categoryService: CategoryService,
    private route: ActivatedRoute,
    private router: Router
  ) {}

  ngOnInit() {
    this.loadAccounts();
    this.loadCategories();
    const id = this.route.snapshot.paramMap.get('id');
    if (id) {
      this.isEditMode = true;
      this.loadTransaction(id);
    }
  }

  loadTransaction(id: string) {
    this.transactionService.getTransaction(id).subscribe({
      next: (transaction) => this.transaction = {...transaction, date: new Date(transaction.date)},
      error: (error) => console.error('Error loading transaction', error)
    });
  }

  loadAccounts() {
    this.accountService.getAccounts().subscribe({
      next: (accounts) => this.accounts = accounts,
      error: (error) => console.error('Error loading accounts', error)
    });
  }

  loadCategories() {
    this.categoryService.getCategories().subscribe({
      next: (categories) => this.categories = categories,
      error: (error) => console.error('Error loading categories', error)
    });
  }

  onSubmit() {
    if (this.isEditMode) {
      this.transactionService.updateTransaction(this.transaction.id, this.transaction).subscribe({
        next: () => this.router.navigate(['/transactions']),
        error: (error) => console.error('Error updating transaction', error)
      });
    } else {
      this.transactionService.createTransaction(this.transaction).subscribe({
        next: () => this.router.navigate(['/transactions']),
        error: (error) => console.error('Error creating transaction', error)
      });
    }
  }

  cancel() {
    this.router.navigate(['/transactions']);
  }
}
