import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs/internal/Observable';


export interface HotelCreateDto {
  name: string;
  location: string;
  address: string;
  description: string;
  basePrice: number;
}

export interface RoomCreateDto {
  hotelId: number;
  roomType: string;
  price: number;
  capacity: number;
  totalRooms: number;
}

@Injectable({
  providedIn: 'root',
})
export class AdminService {
  private http = inject(HttpClient);
  // Update port matching your running .NET API Instance
  private apiUrl = 'https://localhost:7030/api/AdminHotel'; 

  addHotel(dto: HotelCreateDto): Observable<any> {
    return this.http.post(`${this.apiUrl}/hotels`, dto);
  }

  uploadImages(files: File[], hotelId: number, primaryIndex?: number): Observable<any> {
    const formData = new FormData();
    
    files.forEach((file) => {
      formData.append('files', file, file.name);
    });
    
    formData.append('hotelId', hotelId.toString());
    
    if (primaryIndex !== undefined) {
      formData.append('primaryIndex', primaryIndex.toString());
    }

    return this.http.post(`${this.apiUrl}/hotel-images`, formData);
  }

  addRoom(dto: RoomCreateDto): Observable<any> {
    return this.http.post(`${this.apiUrl}/rooms`, dto);
  }
}