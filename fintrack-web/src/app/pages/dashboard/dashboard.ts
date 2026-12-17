import { Component, inject, signal, computed} from '@angular/core';
import { Transaction } from '../../models/transaction';
import { TransactionService } from '../../services/TransactionService';
import { CurrencyPipe } from '@angular/common';

@Component({
  imports: [CurrencyPipe],
  selector: 'app-dashboard',
  styleUrl: './dashboard.css',
  templateUrl: './dashboard.html',
})
export class Dashboard {
    private transactionService = inject(TransactionService);
    transactions = signal<Transaction[]>([]);
    constructor()
    {
      this.loadTransactions();
    }
    loadTransactions()
    {
        this.transactionService.getTransactions().subscribe({
        next:   data => {
            this.transactions.set(data);
            console.log('Dashboard loaded',data);
                },
        error: (err) => {
          console.error('Failed to load transactions:', err);
        }
        });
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
