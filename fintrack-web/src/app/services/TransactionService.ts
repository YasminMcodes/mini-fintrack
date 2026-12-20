import { Service, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import type {Transaction as TransactionModel} from '../models/transaction';
import type { CreateTransaction } from '../models/create-transaction';
import type {PagedResult} from '../models/paged-result';
import type { TransactionSummary } from '../models/transaction-summary';


@Service()
export class TransactionService {
    private http = inject(HttpClient);
    private apiUrl = "http://localhost:5030/api/transactions";
    public getTransactions()
    {
        return this.http.get<PagedResult<TransactionModel>>(this.apiUrl);
    }
    public getSummary()
    {
        return this.http.get<TransactionSummary>(`${this.apiUrl}/summary`);
    }
    public createTransaction(transaction: CreateTransaction)
    {
        return this.http.post<TransactionModel>(this.apiUrl, transaction);
    }
    public updateTransaction(id: number, transaction: CreateTransaction)
    {
        return this.http.put<void>(`${this.apiUrl}/${id}`,transaction);
    }
    public deleteTransaction(id: number)
    {
        return this.http.delete<void>(`${this.apiUrl}/${id}`);
    }
}
