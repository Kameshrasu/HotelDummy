import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';



export interface HotelCard {
  hotelId: number;
  name: string;
  location: string;
  price: number;
  rating: number;
  imageUrl: string;
}

@Injectable({
  providedIn: 'root',
})
export class Hotelcards {

 private apiUrl = 'https://localhost:7030/api/Hotel';

 private baseUrl = 'https://localhost:7030/api';

  constructor(private http: HttpClient) {}

  getHotels(): Observable<HotelCard[]> { 
    return this.http.get<HotelCard[]>(this.apiUrl);
  }

    // 🏨 Get hotel details
  getHotelDetails(id: number): Observable<any> {
    return this.http.get(`${this.baseUrl}/Hotel/${id}`);
  }

  // 📅 Create booking
  createBooking(payload: any): Observable<any> {
    return this.http.post(`${this.baseUrl}/Booking`, payload);
  }
      

createOrder(amount: number) {
  return this.http.post(`${this.baseUrl}/Payment/create-order`, amount);
}

verifyPayment(data: any) {
  return this.http.post('https://localhost:7030/api/Payment/verify', data)
}

checkAvailability(data: any): Observable<any> {
  return this.http.post(`${this.baseUrl}/Booking/check-availability`, data);
}


}
