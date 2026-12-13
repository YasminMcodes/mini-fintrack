import { Service, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import type {Transaction as TransactionModel} from '../models/transaction';
import type { CreateTransaction } from '../models/create-transaction';


@Service()
export class Transaction {
    private http = inject(HttpClient);
    private apiUrl = "http://localhost:5030/api/transactions";
    public getTransactions()
    {
        return this.http.get<TransactionModel[]>(this.apiUrl);
    }
    public createTransaction(transaction: CreateTransaction)
    {
        return this.http.post<TransactionModel>(this.apiUrl, transaction);
    }
}
