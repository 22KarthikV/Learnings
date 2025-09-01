export interface Transaction {
    id: string;
    amount: number;
    date: Date;
    description: string;
    categoryId: string;
    accountId: string;
    type: TransactionType;
  }
  
  export enum TransactionType {
    Income = 'Income',
    Expense = 'Expense'
  }