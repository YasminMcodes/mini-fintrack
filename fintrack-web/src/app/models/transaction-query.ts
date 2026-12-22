export interface TransactionQuery {
    search? : string;
    type? : string;
    category? : string;
    sortBy? : string;
    sortDir? : string;
    page? : number;
    pageSize? : number;
}