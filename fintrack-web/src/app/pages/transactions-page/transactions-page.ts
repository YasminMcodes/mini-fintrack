import { Component, inject, signal } from '@angular/core';
import type { Transaction as TransactionModel } from '../../models/transaction';
import {TransactionList} from '../../components/transaction-list/transaction-list';
import {Transaction} from '../../services/transaction';
@Component({
  imports: [TransactionList],
  selector: 'app-transactions-page',
  styleUrl: './transactions-page.css',
  templateUrl: './transactions-page.html',
})
export class TransactionsPage {
     transactions = signal<TransactionModel[]>([]);
  private transactionService = inject(Transaction);
  constructor()
  {
    this.transactionService.getTransactions().subscribe({
      next:   data => {
          this.transactions.set(data);
          console.log(data);
              },
      error: (err) => {
        console.error('Failed to load transactions:', err);
      }
  });
  }
}
