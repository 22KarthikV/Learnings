import { Component, OnInit } from '@angular/core';
import { Transaction, TransactionType } from '../../../core/models/transaction.model';
import { TransactionService } from '../../../core/services/transaction.service';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';

@Component({
  selector: 'app-transactions-list',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterLink],
  templateUrl: './transactions-list.component.html',
  styleUrl: './transactions-list.component.css'
})
export class TransactionsListComponent implements OnInit {
  transactions: Transaction[] = [];
  TransactionType = TransactionType;
  filteredTransactions: Transaction[] = [];
  searchTerm: string = '';
  selectedType: string = '';
  sortBy: 'date' | 'amount' = 'date';
  sortOrder: 'asc' | 'desc' = 'desc';

  constructor(private transactionService: TransactionService) {}

  ngOnInit() {
    this.loadTransactions();
  }

  loadTransactions() {
    this.transactionService.getTransactions().subscribe({
      next: (transactions) => {this.transactions = transactions;
        this.filteredTransactions = transactions;
      this.applyFilters();

      },
      error: (error) => console.error('Error loading transactions', error)
    });
  }

  applyFilters() {
    this.filteredTransactions = this.transactions.filter(t =>
      t.description.toLowerCase().includes(this.searchTerm.toLowerCase()) &&
      (this.selectedType === '' || t.type === this.selectedType)
    );

    this.filteredTransactions.sort((a, b) => {
      const aValue = this.sortBy === 'date' ? new Date(a.date).getTime() : a.amount;
      const bValue = this.sortBy === 'date' ? new Date(b.date).getTime() : b.amount;
      return (aValue - bValue) * (this.sortOrder === 'asc' ? 1 : -1);
    });
  }

  toggleSortOrder() {
    this.sortOrder = this.sortOrder === 'asc' ? 'desc' : 'asc';
    this.applyFilters();
  }
  deleteTransaction(id: string) {
    if (confirm('Are you sure you want to delete this transaction?')) {
      this.transactionService.deleteTransaction(id).subscribe({
        next: () => this.loadTransactions(),
        error: (error) => console.error('Error deleting transaction', error)
      });
    }
  }
}
