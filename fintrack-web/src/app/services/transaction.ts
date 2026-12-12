import { Service, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import type {Transaction as TransactionModel} from '../models/transaction';


@Service()
export class Transaction {
    private http = inject(HttpClient);
    private apiUrl = "http://localhost:5030/api/transactions";
    public getTransactions()
    {
        return this.http.get<TransactionModel[]>(this.apiUrl);
    }
}
