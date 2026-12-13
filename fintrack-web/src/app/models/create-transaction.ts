export interface CreateTransaction {
  description: string;
  amount: number;
  category: 'Income' | 'Expense';
}