export interface CreateTransaction {
  description: string;
  amount: number;
  Type : 'Income' | 'Expense';
}