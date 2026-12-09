export interface Transaction {
  id: number;
  description: string;
  amount: number;
  category: 'Income' | 'Expense';
}