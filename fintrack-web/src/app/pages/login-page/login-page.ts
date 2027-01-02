import { Component, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import {AuthService} from '../../services/auth';
import { Router } from '@angular/router';

@Component({
  imports: [FormsModule],
  selector: 'app-login-page',
  styleUrl: './login-page.css',
  templateUrl: './login-page.html',
})
export class LoginPage {
  email = signal('');
  password = signal('');
  error = signal('');
  constructor(private authService: AuthService, private router: Router){
  }
  onLogin(){
    this.authService.login(this.email(),this.password()).subscribe({
      next: (response) => {
      this.authService.saveToken(response.token);
      this.router.navigate(['/transactions']);
    },
      error: ()=>{
        this.error.set("Invalid email or password. ");
      }
    });
  }
}
