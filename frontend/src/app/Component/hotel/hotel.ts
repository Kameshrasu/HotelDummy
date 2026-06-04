import { CommonModule } from '@angular/common';
import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Observable } from 'rxjs';
import { HotelCard } from '../../service/hotelcards';
import { Hotelcards } from '../../service/hotelcards';
import { Router } from '@angular/router';

@Component({
  selector: 'app-hotel',
  imports: [CommonModule , FormsModule],
  templateUrl: './hotel.html',
  styleUrl: './hotel.css',
})
export class Hotel {


  hotels$!: Observable<HotelCard[]>;
  searchText: string = '';

 constructor(public hotelService: Hotelcards , private router: Router) {}

  ngOnInit(): void {
       this.hotels$ = this.hotelService.getHotels();
  }

   filteredHotels(hotels: HotelCard[]) {
    return hotels.filter(h =>
      h.name.toLowerCase().includes(this.searchText.toLowerCase()) ||
      h.location.toLowerCase().includes(this.searchText.toLowerCase())
    );
  }

  goToDetails(id: number) {
  this.router.navigate(['/hotels', id]);
}

// goToDetails(id: number) {
//   const url = `/hotels/${id}`;                           opein in the new tab
//   window.open(url, '_blank');
// }
  

}
