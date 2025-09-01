import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { Account, AccountType } from '../../../core/models/account.model';
import { AccountService } from '../../../core/services/account.service';
import { User } from '../../../core/models/user.model';

@Component({
  selector: 'app-account-form',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './account-form.component.html',
  styleUrl: './account-form.component.css'
})
export class AccountFormComponent implements OnInit {
  account: Account = {
    id: '',
    name: '',
    balance: 0,
    type: AccountType.BankAccount,
    userId: ''
  };
  isEditMode = false;
  accountTypes = Object.values(AccountType);

  constructor(
    private accountService: AccountService,
    private route: ActivatedRoute,
    private router: Router
  ) {}

  ngOnInit() {
    const id = this.route.snapshot.paramMap.get('id');
    if (id) {
      this.isEditMode = true;
      this.loadAccount(id);
    }
  }

  loadAccount(id: string) {
    this.accountService.getAccount(id).subscribe({
      next: (account) => this.account = account,
      error: (error) => console.error('Error loading account', error)
    });
  }

  onSubmit() {
    if (this.isEditMode) {
      this.accountService.updateAccount(this.account.id, this.account).subscribe({
        next: () => this.router.navigate(['/accounts']),
        error: (error) => console.error('Error updating account', error)
      });
    } else {
      this.accountService.createAccount(this.account).subscribe({
        next: () => this.router.navigate(['/accounts']),
        error: (error) => console.error('Error creating account', error)
      });
    }
  }

  cancel() {
    this.router.navigate(['/accounts']);
  }
}
