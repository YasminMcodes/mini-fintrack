import { Component, input, output } from '@angular/core';
import type { Transaction } from '../../models/transaction';
import {CurrencyPipe, DatePipe} from '@angular/common';
@Component({
  imports: [CurrencyPipe, DatePipe],
  selector: 'app-transaction-list',
  styleUrl: './transaction-list.css',
  templateUrl: './transaction-list.html',
})
export class TransactionList {
    transactions = input.required<Transaction[]>();
    hasActiveFilters = input<boolean>(false);
    editRequested = output<Transaction>();
    deleteRequested = output<number>();
}
