import { Component, input, output } from '@angular/core';
import type { Transaction } from '../../models/transaction';
import {CurrencyPipe} from '@angular/common';
@Component({
  imports: [CurrencyPipe],
  selector: 'app-transaction-list',
  styleUrl: './transaction-list.css',
  templateUrl: './transaction-list.html',
})
export class TransactionList {
    transactions = input.required<Transaction[]>();
    editRequested = output<Transaction>();
    deleteRequested = output<number>();
}
