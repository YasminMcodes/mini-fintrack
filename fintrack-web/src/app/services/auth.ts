import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';

@Injectable({providedIn: 'root'})
export class AuthService {
    constructor(private http: HttpClient){

    }
    login(email: string, password: string){
        return this.http.post<{token: string}>("http://localhost:5030/api/auth/login" ,{ email, password });
    }
    saveToken(token: string){
        localStorage.setItem('token',token);
    }
    getToken(){
        return localStorage.getItem('token');
    }
}
