import { Component, inject, signal, computed} from '@angular/core';
import type { Transaction as TransactionModel } from '../../models/transaction';
import {TransactionList} from '../../components/transaction-list/transaction-list';
import {TransactionService} from '../../services/TransactionService';
import {TransactionForm} from '../../components/transaction-form/transaction-form';
import type {TransactionQuery} from '../../models/transaction-query';
import { CATEGORIES } from '../../models/category';
@Component({
  imports: [TransactionList,TransactionForm],
  selector: 'app-transactions-page',
  styleUrl: './transactions-page.css',
  templateUrl: './transactions-page.html',
})
export class TransactionsPage {
  transactions = signal<TransactionModel[]>([]);
  query = signal<TransactionQuery>({});
  hasActiveFilters = computed(()=> Boolean(this.query().search || this.query().category || this.query().type));
  isLoading = signal<boolean>(false);
  errorMessage = signal<string | null>(null);
  currentPage = signal<number>(1);
  totalPages = signal<number>(1);

  private searchTimer?: ReturnType<typeof setTimeout>;
  categories = CATEGORIES;
  private transactionService = inject(TransactionService);
  constructor()
  {
    this.loadTransactions();
  }
  updateQuery(changes: TransactionQuery)
  {
    this.query.set({...this.query(), page:1, ...changes});
    this.loadTransactions();
  }
  loadTransactions()
  {
  this.isLoading.set(true);
  this.errorMessage.set(null);
  this.transactionService.getTransactions(this.query()).subscribe({
      next:   data => {
          this.isLoading.set(false);
          if( data.page > data.totalPages && data.totalPages > 0)
          {
            this.updateQuery({page: data.totalPages});
            return;
          }
          this.transactions.set(data.items);
          this.currentPage.set(data.page);
          this.totalPages.set(data.totalPages);
              },
      error: (err) => {
        this.isLoading.set(false);
        this.errorMessage.set("Could not load transactions. Please try again.");
        console.error('Failed to load transactions:', err);
      }
  });
  }
  onSearch(text: string){
    clearTimeout(this.searchTimer);
    this.searchTimer = setTimeout(()=> this.updateQuery({search: text}), 300);
  }
  onTypeChange(value:string){
    this.updateQuery({type: value});
  }
  onCategoryChange(value:string){
    this.updateQuery({category: value});
  }
  onSortByChange(value:string){
    this.updateQuery({sortBy: value});
  }
   onSortDirChange(value:string){
    this.updateQuery({sortDir: value});
  }
  goToPage(page: number){
    this.updateQuery({page})
  }
  selectedTransaction = signal<TransactionModel | null>(null);
  onEdit(transaction: TransactionModel)
  {
    this.selectedTransaction.set(transaction);
  }
  onDelete(id: number)
  {
    const confirmed = window.confirm("Are you sure you want to delete this transaction?");
    if(!confirmed){
      return;
    }
    this.transactionService.deleteTransaction(id).subscribe({
        next: () => {
          if(this.selectedTransaction()?.id === id)
            {
              this.selectedTransaction.set(null) 
            } 
            this.loadTransactions();
        },
        error: (err) =>{console.error('Failed to delete transaction', err);}
    });
  }
  onTransactionSaved()
  {
    this.loadTransactions();
    this.selectedTransaction.set(null);
  }
  
}
