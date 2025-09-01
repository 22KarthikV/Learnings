import { Injectable } from '@angular/core';
import { TransactionService } from './transaction.service';
import { AccountService } from './account.service';
import { Transaction } from '../models/transaction.model';
import { Account } from '../models/account.model';

@Injectable({
  providedIn: 'root'
})
export class ExportService {

  

  constructor(
    private transactionService: TransactionService,
    private accountService: AccountService
  ) {}

  async exportTransactionsToCSV() {
    try
    {
      const transactions = await this.transactionService.getTransactions().toPromise();
      if(transactions)
      {
        const csvContent = this.convertTransactionsToCSV(transactions);
        this.downloadCSV(csvContent, 'transactions.csv');
      }
      else 
      {
        console.error('No transactions found.');
      }
    }
    catch (error){
      console.error('Error exporting transactions to CSV', error);
    }
    
  }

  async exportAccountBalancesToCSV() {
    try {
      const accounts = await this.accountService.getAccounts().toPromise();
      if (accounts) { // Check if accounts is defined
        const csvContent = this.convertAccountBalancesToCSV(accounts);
        this.downloadCSV(csvContent, 'account_balances.csv');
      } else {
        console.error('No accounts found.');
      }
    } catch (error) {
      console.error('Error exporting account balances to CSV', error);
    }
  }

  private convertTransactionsToCSV(transactions: Transaction[]): string {
    const header = 'Date,Description,Amount,Type,Category,Account\n';
    const rows = transactions.map(t => 
      `${t.date},${t.description},${t.amount},${t.type},${t.categoryId},${t.accountId}`
    ).join('\n');
    return header + rows;
  }

  private convertAccountBalancesToCSV(accounts: Account[]): string {
    const header = 'Account Name,Balance,Type\n';
    const rows = accounts.map(a => 
      `${a.name},${a.balance},${a.type}`
    ).join('\n');
    return header + rows;
  }

  private downloadCSV(content: string, filename: string) {
    const blob = new Blob([content], { type: 'text/csv;charset=utf-8;' });
    const link = document.createElement('a');
    if (link.download !== undefined) {
      const url = URL.createObjectURL(blob);
      link.setAttribute('href', url);
      link.setAttribute('download', filename);
      link.style.visibility = 'hidden';
      document.body.appendChild(link);
      link.click();
      document.body.removeChild(link);
    }
  }
}