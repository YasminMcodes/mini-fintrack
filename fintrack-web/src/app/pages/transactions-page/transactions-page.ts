import { Component, inject, signal} from '@angular/core';
import type { Transaction as TransactionModel } from '../../models/transaction';
import {TransactionList} from '../../components/transaction-list/transaction-list';
import {TransactionService} from '../../services/TransactionService';
import {TransactionForm} from '../../components/transaction-form/transaction-form';
import { CurrencyPipe } from '@angular/common';
@Component({
  imports: [TransactionList,TransactionForm],
  selector: 'app-transactions-page',
  styleUrl: './transactions-page.css',
  templateUrl: './transactions-page.html',
})
export class TransactionsPage {
     transactions = signal<TransactionModel[]>([]);
  private transactionService = inject(TransactionService);
  constructor()
  {
    this.loadTransactions();
  }
  loadTransactions()
  {
  this.transactionService.getTransactions({ type: 'Expense', sortBy: 'amount', sortDir: 'desc' }).subscribe({
      next:   data => {
          this.transactions.set(data.items);
              },
      error: (err) => {
        console.error('Failed to load transactions:', err);
      }
  });
  }
  selectedTransaction = signal<TransactionModel | null>(null);
  onEdit(transaction: TransactionModel)
  {
    this.selectedTransaction.set(transaction);
  }
  onDelete(id: number)
  {
    const confirmed = window.confirm("Are you sure you want to delete this transaction?");
    if(!confirmed){
      return;
    }
    this.transactionService.deleteTransaction(id).subscribe({
        next: () => {
          if(this.selectedTransaction()?.id === id)
            {
              this.selectedTransaction.set(null) 
            } 
            this.loadTransactions();
        },
        error: (err) =>{console.error('Failed to delete transaction', err);}
    });
  }
  onTransactionSaved()
  {
    this.loadTransactions();
    this.selectedTransaction.set(null);
  }
  
}
