import { HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import {AuthService} from '../services/auth';

export const authInterceptor: HttpInterceptorFn = (req, next) => {
  const authService = inject(AuthService);
  const token = authService.getToken();
  if(token != null) {
  return next(req.clone({setHeaders: {Authorization: 'Bearer ' + token}}));
  }
  else {
    return next(req);
  }
};
