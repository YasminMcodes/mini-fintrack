import { Component } from '@angular/core';
import type { Transaction } from '../../models/transaction';
import {TransactionList} from '../../components/transaction-list/transaction-list';
@Component({
  imports: [TransactionList],
  selector: 'app-transactions-page',
  styleUrl: './transactions-page.css',
  templateUrl: './transactions-page.html',
})
export class TransactionsPage {
     transactions: Transaction[] = [
    {id:1,description:"Salary",amount:2000,category:"Income"},
    {id:2,description:"Groceries",amount:150,category:"Expense"},
    {id:3,description:"Transport",amount:50,category:"Expense"},
    {id:4,description:"Rent",amount:600,category:"Expense"}
  ];
}
