import { Component, OnInit } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, FormGroup, Validators } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { AdminService } from '../../service/adminservice';

@Component({
  selector: 'app-add-hotel',
  standalone: true,
  imports: [ReactiveFormsModule, CommonModule],
  templateUrl: './add-hotel.html',
  styleUrl: './add-hotel.css',
})
export class AddHotel implements OnInit {
  currentStep = 1;
  createdHotelId: number | null = null;
  isUploading = false;
  
  // File management arrays
  selectedFiles: File[] = [];
  imagePreviews: { url: string }[] = [];
  primaryIndex: number = 0;

  // Track room configurations added locally
  addedRooms: any[] = [];

  // Form Definitions
  hotelForm!: FormGroup;
  roomForm!: FormGroup;

  // Classic Constructor Dependency Injection
  constructor(
    private fb: FormBuilder,
    private adminService: AdminService
  ) {}

  ngOnInit(): void {
    this.initForms();
  }

  private initForms(): void {
    this.hotelForm = this.fb.group({
      name: ['', Validators.required],
      location: ['', Validators.required],
      address: ['', Validators.required],
      description: ['', Validators.required],
      basePrice: [null, [Validators.required, Validators.min(1)]]
    });

    this.roomForm = this.fb.group({
      roomType: ['', Validators.required],
      price: [null, [Validators.required, Validators.min(1)]],
      capacity: [1, [Validators.required, Validators.min(1)]],
      totalRooms: [1, [Validators.required, Validators.min(1)]]
    });
  }

// --- STEP 1: HOTEL ACTIONS (NOW INSTANT) ---
saveHotel(): void {
  if (this.hotelForm.invalid) return;

  // 1. If we already saved it before, just skip directly to step 2
  if (this.createdHotelId) {
    this.currentStep = 2;
    return;
  }

  // 2. 🔥 INSTANT TRANSITION: Move to the next page immediately!
  this.currentStep = 2;

  // 3. Run the API database save quietly in the background
  console.log('Saving hotel data in the background...');
  this.adminService.addHotel(this.hotelForm.value).subscribe({
    next: (res: any) => {
      // Capture the ID quietly once the server responds
      this.createdHotelId = res.hotelId || res.id || res.Id; 
      console.log('Background Sync Complete! Assigned Hotel ID:', this.createdHotelId);
    },
    error: (err) => {
      console.error('Background save failed:', err);
      // If it fails, kick them back to step 1 to fix the form
      this.currentStep = 1;
      alert('Could not save hotel details. Please verify your data fields and try again.');
    }
  });
}

// --- STEP 2: IMAGE ACTIONS ---
uploadGallery(): void {
  // If the background database save hasn't finished responding yet, warn them gently
  if (!this.createdHotelId) {
    alert('Still syncing hotel details with the database server. Please wait a second and click again!');
    return;
  }

  if (this.selectedFiles.length === 0) return;



  this.adminService.uploadImages(this.selectedFiles, this.createdHotelId, this.primaryIndex).subscribe({
    next: (res: any) => {
      console.log('Images uploaded successfully:', res);

      this.currentStep = 3; // Shift cleanly to Room wizard view
    },
    error: (err) => {
      this.isUploading = false;
      console.error('Error uploading gallery:', err);
      alert('Failed uploading images.');
    }
  });
}
  // --- STEP 2: IMAGE ACTIONS ---
  onFileSelected(event: any): void {
    const files: FileList = event.target.files;
    if (files && files.length > 0) {
      Array.from(files).forEach((file: File) => {
        this.selectedFiles.push(file);

        const reader = new FileReader();
        reader.onload = (e: any) => {
          this.imagePreviews.push({ url: e.target.result });
        };
        reader.readAsDataURL(file);
      });
    }
  }

  setPrimary(index: number): void {
    this.primaryIndex = index;
  }

  removeImage(index: number): void {
    this.selectedFiles.splice(index, 1);
    this.imagePreviews.splice(index, 1);
    
    if (this.primaryIndex === index) {
      this.primaryIndex = 0;
    } else if (this.primaryIndex > index) {
      this.primaryIndex--;
    }
  }



  // --- STEP 3: ROOM ACTIONS ---
  addRoom(): void {
    if (this.roomForm.invalid || !this.createdHotelId) return;

    const roomPayload = {
      hotelId: this.createdHotelId,
      ...this.roomForm.value
    };

    this.adminService.addRoom(roomPayload).subscribe({
      next: (res: any) => {
        this.addedRooms.push(res); 
        this.roomForm.reset({ capacity: 1, totalRooms: 1 }); 
      },
      error: (err) => {
        console.error('Error adding room:', err);
        alert('Failed to append room entry.');
      }
    });
  }

  finish(): void {
    alert('Hotel profile completely setup!');
    this.resetWizard();
  }

  resetWizard(): void {
    this.currentStep = 1;
    this.createdHotelId = null;
    this.selectedFiles = [];
    this.imagePreviews = [];
    this.primaryIndex = 0;
    this.addedRooms = [];
    this.hotelForm.reset();
    this.roomForm.reset({ capacity: 1, totalRooms: 1 });
  }
}