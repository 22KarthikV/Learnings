import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { AccountService } from '../../core/services/account.service';
import { TransactionService } from '../../core/services/transaction.service';
import { Account } from '../../core/models/account.model';
import { Transaction } from '../../core/models/transaction.model';
import { BaseChartDirective } from 'ng2-charts';
import { BarController, ChartConfiguration, ChartDataset, ChartOptions, ChartType } from 'chart.js';
import { RouterLink, RouterModule } from '@angular/router';

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [CommonModule, FormsModule, BaseChartDirective, RouterModule, RouterLink],
  templateUrl: './dashboard.component.html',
  styleUrl: './dashboard.component.css'
})
export class DashboardComponent  implements OnInit{
  accounts: Account[] = [];
  recentTransactions: Transaction[] = [];
  totalIncome: number = 0;
  totalExpenses: number = 0;
  
  barChartOptions: ChartConfiguration['options'] = {
    responsive: true,
    scales: {
      y: {
        beginAtZero: true
      }
    }
  };
  barChartLabels: string[] = ['Income', 'Expenses'];
  barChartType: ChartConfiguration['type'] = 'bar';
  barChartData: ChartConfiguration['data']['datasets'] = [
    { data: [0, 0], label: 'Financial Summary' }
  ];
  constructor(
    private accountService: AccountService,
    private transactionService: TransactionService
  ) {}

  ngOnInit() {
    this.loadAccounts();
    this.loadRecentTransactions();
  }

  loadAccounts() {
    this.accountService.getAccounts().subscribe({
      next: (accounts) => this.accounts = accounts,
      error: (error) => console.error('Error loading accounts', error)
    });
  }

  loadRecentTransactions() {
    this.transactionService.getRecentTransactions().subscribe({
      next: (transactions) => this.recentTransactions = transactions,
      error: (error) => console.error('Error loading recent transactions', error)
    });
  }

  loadFinancialSummary() {
    this.transactionService.getFinancialSummary().subscribe({
      next: (summary) => {
        this.totalIncome = summary.totalIncome;
        this.totalExpenses = summary.totalExpenses;
        this.updateChartData();
      },
      error: (error) => console.error('Error loading financial summary', error)
    });
  }

  updateChartData() {
    this.barChartData = [
      { data: [this.totalIncome, this.totalExpenses], label: 'Financial Summary' }
    ];
  }
}
