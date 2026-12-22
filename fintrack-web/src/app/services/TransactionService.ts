import { Service, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import type {Transaction as TransactionModel} from '../models/transaction';
import type { CreateTransaction } from '../models/create-transaction';
import type {PagedResult} from '../models/paged-result';
import type { TransactionSummary } from '../models/transaction-summary';
import type {TransactionQuery} from '../models/transaction-query';



@Service()
export class TransactionService {
    private http = inject(HttpClient);
    private apiUrl = "http://localhost:5030/api/transactions";
    public getTransactions(query: TransactionQuery = {})
    {
        let params = new HttpParams();
        if(query.search){
            params = params.set('search',query.search);
        }
        if(query.type){
            params = params.set('type', query.type);
        }
         if(query.category){
            params = params.set('category', query.category);
        }
         if(query.sortBy){
            params = params.set('sortBy', query.sortBy);
        }
        if(query.sortDir){
            params = params.set('sortDir',query.sortDir);
        }
        if(query.page){
            params = params.set('page',String(query.page));
        }
        if(query.pageSize){
            params = params.set('pageSize', String(query.pageSize));
        }
        return this.http.get<PagedResult<TransactionModel>>(this.apiUrl,{params});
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
