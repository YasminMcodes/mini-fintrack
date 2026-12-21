export interface CreateTransaction {
  description: string;
  amount: number;
  type : 'Income' | 'Expense';
  category: string;
  date: string;
}