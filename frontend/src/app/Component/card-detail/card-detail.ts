import { Component, OnInit } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { Observable } from 'rxjs';
import { Hotelcards } from '../../service/hotelcards';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';

@Component({
  selector: 'app-card-detail',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './card-detail.html',
  styleUrl: './card-detail.css',
})
export class CardDetail implements OnInit {
  hotel$!: Observable<any>;
  
  // Selection States
  selectedRoomId: number | null = null;
  checkInDate: string = '';
  checkOutDate: string = '';
  roomsRequested: number = 1;



  // Availability States
  isAvailable: boolean = false;
  availabilityMessage: string = '';
  
  // Placeholder for User (In a real app, get this from AuthService)
  currentUserId: number = 7; 


  // Add a property to track the "live" count
availableCountForSelected: number | null = null;

  constructor(
    private route: ActivatedRoute,
    private hotelService: Hotelcards
  ) {}

  ngOnInit() {
    const id = Number(this.route.snapshot.paramMap.get('id'));
    this.hotel$ = this.hotelService.getHotelDetails(id);

  }
    


  /**
   * 1. Room Selection Logic
   */
  selectRoom(roomId: number) {
    this.selectedRoomId = roomId;
    this.fetchAvailability(); // Re-check if user changes room after picking dates
  }

  /**
   * 2. Availability Logic (The "Check before you book" step)
   */
  fetchAvailability() {
    if (!this.selectedRoomId || !this.checkInDate || !this.checkOutDate) {
      return;
    }

    const payload = {
      roomId: this.selectedRoomId,
      checkIn: this.checkInDate,
      checkOut: this.checkOutDate,
      roomsRequested: this.roomsRequested
    };

    this.hotelService.checkAvailability(payload).subscribe({
      next: (res) => {
        this.isAvailable = res.isAvailable;
        if (this.isAvailable) {
          this.availabilityMessage = `✅ Rooms available! (${res.availableRooms} remaining)`;
        } else {
          this.availabilityMessage = `❌ Not enough rooms. Only ${res.availableRooms} left.`;
        }
      },
      error: () => {
        this.availabilityMessage = "⚠️ Could not verify availability.";
        this.isAvailable = false;
      }
    });
  }

  /**
   * 3. Payment & Booking Workflow
   */

  
  bookHotel(hotel: any) {
    // Basic Validation
    if (!this.selectedRoomId) return alert('Please select a room type.');
    if (!this.isAvailable) return alert('Selected dates/rooms are not available.');

    const checkIn = new Date(this.checkInDate);
    const checkOut = new Date(this.checkOutDate);
    const days = (checkOut.getTime() - checkIn.getTime()) / (1000 * 60 * 60 * 24);

    if (days <= 0) return alert('Check-out must be after Check-in');

    const selectedRoom = hotel.rooms.find((r: any) => r.roomId === this.selectedRoomId);
    const totalAmount = days * selectedRoom.price * this.roomsRequested;

    // Step A: Create Order with Razorpay via Backend
    this.hotelService.createOrder(totalAmount).subscribe((order: any) => {

      const options = {
        key: 'rzp_test_SddegpHhhSbr3x', 
        amount:Number( order.amount || totalAmount * 100),
        currency: 'INR',
        name: hotel.name,
        description: `Booking for ${this.roomsRequested} room(s)`,
        order_id: order.id,
        handler: (response: any) => {

          // Step B: Payment Successful - Now Save to Database
          this.finalizeBooking(hotel.hotelId, totalAmount);
        },
        prefill: {
          name: 'Test User',
          email: 'user@example.com',
          contact: '9999999999'
        },
        theme: { color: '#ff385c' }
      };

      const rzp = new (window as any).Razorpay(options);
      rzp.open();
    });
  }

  /**
   * 4. Final DB update
   */
private finalizeBooking(hotelId: number, totalAmount: number) {
  const bookingDto = {
    userId: this.currentUserId,
    hotelId: hotelId,
    roomId: this.selectedRoomId,
    checkInDate: this.checkInDate,
    checkOutDate: this.checkOutDate,
    totalrooms: this.roomsRequested
  };

  this.hotelService.createBooking(bookingDto).subscribe({
    next: (res) => {
      alert("Booking Confirmed! ✅");

      this.fetchAvailability(); 
      window.location.reload();
    
    }
  });
}
}