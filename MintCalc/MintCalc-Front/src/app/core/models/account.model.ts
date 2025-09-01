export interface Account {
    id: string;
    name: string;
    balance: number;
    type: AccountType;
    userId: string;
  }
  
  export enum AccountType {
    Cash = 'Cash',
    BankAccount = 'BankAccount',
    CreditCard = 'CreditCard'
  }