import { Component, inject, output} from '@angular/core';
import { FormControl, ReactiveFormsModule, FormGroup, Validators} from '@angular/forms';
import type { CreateTransaction } from '../../models/create-transaction';
import {Transaction} from '../../services/transaction';

@Component({
  imports: [ReactiveFormsModule],
  selector: 'app-transaction-form',
  styleUrl: './transaction-form.css',
  templateUrl: './transaction-form.html',
})
export class TransactionForm {
  transactionForm = new FormGroup({
  description : new FormControl('',{
    nonNullable: true,
    validators: [Validators.required]
  }),
  amount : new FormControl<number | null>(null,{
    validators: [Validators.required, Validators.min(0.01)]
  }),
  category : new FormControl<'Expense' | 'Income'>('Expense',{
    nonNullable: true,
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
          category : values.category
        };
        this.transactionService.createTransaction(newTransaction).subscribe({
          next: data=> {
            this.transactionCreated.emit();
            console.log('created:' , data);
            this.transactionForm.reset();},
          error: err => {console.error("Creation Failed", err);}
      });
      }
    } else
    {
      this.transactionForm.markAllAsTouched();    }
  }
  private transactionService = inject(Transaction);
  transactionCreated =output<void>();
}
