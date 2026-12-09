import { Component, input } from '@angular/core';
import type { Transaction } from '../../models/transaction';
@Component({
  imports: [],
  selector: 'app-transaction-list',
  styleUrl: './transaction-list.css',
  templateUrl: './transaction-list.html',
})
export class TransactionList {
    transactions = input.required<Transaction[]>();
}
