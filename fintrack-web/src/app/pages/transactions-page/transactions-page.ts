import { Component, inject, signal, computed } from '@angular/core';
import type { Transaction as TransactionModel } from '../../models/transaction';
import {TransactionList} from '../../components/transaction-list/transaction-list';
import {TransactionService} from '../../services/TransactionService';
import {TransactionForm} from '../../components/transaction-form/transaction-form';
import { CurrencyPipe } from '@angular/common';
@Component({
  imports: [TransactionList,TransactionForm, CurrencyPipe],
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
        next: () => {this.loadTransactions();},
        error: (err) =>{console.error('Failed to delete transaction', err);}
    });
  }
  onTransactionSaved()
  {
    this.loadTransactions();
    this.selectedTransaction.set(null);
  }
  totalIncome = computed(() => {
      return this.transactions()
      .filter(t => t.category === 'Income')
      .reduce((total, t) => total + t.amount, 0);
      });
  totalExpenses = computed(()=> {
      return this.transactions()
      .filter(t=>t.category === 'Expense')
      .reduce((total, t) => total + t.amount, 0); 
      });
  balance = computed(() => this.totalIncome() - this.totalExpenses());

}
