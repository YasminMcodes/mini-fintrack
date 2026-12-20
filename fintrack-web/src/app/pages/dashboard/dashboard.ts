import { Component, inject, signal, computed} from '@angular/core';
import { TransactionService } from '../../services/TransactionService';
import { CurrencyPipe } from '@angular/common';
import type {TransactionSummary} from '../../models/transaction-summary';
@Component({
  imports: [CurrencyPipe],
  selector: 'app-dashboard',
  styleUrl: './dashboard.css',
  templateUrl: './dashboard.html',
})
export class Dashboard {
    private transactionService = inject(TransactionService);
    summary = signal<TransactionSummary>({totalIncome: 0, totalExpenses: 0, balance: 0});
    constructor()
    {
      this.loadSummary();
    }
    loadSummary()
    {
        this.transactionService.getSummary().subscribe({
        next:   data => {
            this.summary.set(data);
            console.log('Dashboard loaded',data);
            return this.summary();
                },
        error: (err) => {
          console.error('Failed to load transactions:', err);
        }
        });
    }
      
}
