import { Routes } from '@angular/router';
import { Dashboard } from './pages/dashboard/dashboard';
import {TransactionsPage } from './pages/transactions-page/transactions-page';

export const routes: Routes = [{path: 'dashboard',component:Dashboard}, {path:'transactions', component: TransactionsPage}];
