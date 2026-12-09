import { Component, signal } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import type { Transaction } from './models/transaction';
import { TransactionList } from './components/transaction-list/transaction-list';

@Component({
  imports: [TransactionList],
  selector: 'app-root',
  styleUrl: './app.css',
  templateUrl: './app.html',
})
export class App {
  protected readonly title = signal('fintrack-web');
   transactions: Transaction[] = [
    {id:1,description:"Salary",amount:2000,category:"Income"},
    {id:2,description:"Groceries",amount:150,category:"Expense"},
    {id:3,description:"Transport",amount:50,category:"Expense"},
    {id:4,description:"Rent",amount:600,category:"Expense"}
  ];
  showTransactions = true;
  toggleTransactions()
  {
   this.showTransactions = !this.showTransactions;
  }
}
