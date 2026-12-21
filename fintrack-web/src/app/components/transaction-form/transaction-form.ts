import { Component, inject, output, input, effect} from '@angular/core';
import { FormControl, ReactiveFormsModule, FormGroup, Validators} from '@angular/forms';
import type { CreateTransaction } from '../../models/create-transaction';
import {TransactionService} from '../../services/TransactionService';
import type {Transaction as TransactionModel} from '../../models/transaction';
import { CATEGORIES } from '../../models/category';


const today = new Date().toLocaleDateString('en-CA');
@Component({
  imports: [ReactiveFormsModule],
  selector: 'app-transaction-form',
  styleUrl: './transaction-form.css',
  templateUrl: './transaction-form.html',
})

export class TransactionForm {
  private transactionService = inject(TransactionService);
  categories = CATEGORIES;
  transactionForm = new FormGroup({
  description : new FormControl('',{
    nonNullable: true,
    validators: [Validators.required]
  }),
  amount : new FormControl<number | null>(null,{
    validators: [Validators.required, Validators.min(0.01)]
  }),
  type : new FormControl<'Expense' | 'Income'>('Expense',{
    nonNullable: true,
  }),
  category : new FormControl('Other', { nonNullable: true }),
  date : new FormControl(today,{
    nonNullable:true,
    validators: [Validators.required]
  })
  });
  onSubmit()
  {
    if(this.transactionForm.valid)
    {
      const values = this.transactionForm.getRawValue();
      if(values.amount !== null){
        const newTransaction: CreateTransaction = {
          description : values.description,
          amount : values.amount,
          type : values.type,
          category : values.category,
          date : values.date
        };  
    const selected = this.transactionToEdit();
    if(selected){
      this.transactionService.updateTransaction(selected.id, newTransaction).subscribe({
        next: ()=> {this.transactionSaved.emit();
                    console.log("Transaction updated");
        },
        error: err => {
          console.error("Edting failed", err);
        }
      });
    } else {
        this.transactionService.createTransaction(newTransaction).subscribe({
          next: data=> {
            this.transactionSaved.emit();
            console.log('created:' , data);
            this.transactionForm.reset();},
          error: err => {console.error("Creation Failed", err);}
      });
      }}
    } else
    {
      this.transactionForm.markAllAsTouched();    }
  }
  
  transactionSaved =output<void>();
  transactionToEdit = input<TransactionModel | null>(null);
  private fillForm = effect(()=>{
     const t = this.transactionToEdit();
    if(t)
    {
      this.transactionForm.patchValue({
        description: t.description,
        amount : t.amount,
        type : t.type,
        category : t.category,
        date : t.date
      });
    } else {
      this.transactionForm.reset();
    }
  });
}
