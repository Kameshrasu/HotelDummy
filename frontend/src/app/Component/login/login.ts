import { Component } from '@angular/core';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { Authservice } from '../../service/authservice';
import { Router, RouterLink } from '@angular/router';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterLink],
  templateUrl: './login.html',
  styleUrl: './login.css',
})
export class Login {
  loginForm: FormGroup; 

  constructor(
    private fb: FormBuilder, 
    private auth: Authservice, 
    private router: Router
  ) {
    // Initialize the form with validations
    this.loginForm = this.fb.group({
      email: ['', [Validators.required, Validators.email]],
      password: ['', [Validators.required, Validators.minLength(6)]]
    });
  }

  login() {
    if (this.loginForm.valid) {
      this.auth.login(this.loginForm.value).subscribe({
        next: (res: any) => {
          localStorage.setItem('user', JSON.stringify(res));
          this.router.navigate(['/hotel']);
        },
        error: () => alert('Invalid credentials')
      });
    } else {

      
      // Mark all fields as touched to trigger validation messages

      
      this.loginForm.markAllAsTouched();
    }
  }
}