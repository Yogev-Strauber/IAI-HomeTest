import { Component, inject, OnInit, signal } from '@angular/core';
import { Ad } from './models/ad.model';
import { CreateAd } from './models/create-ad.model';
import { AdService } from './services/ad.service';

@Component({
  selector: 'app-root',
  imports: [],
  templateUrl: './app.html',
  styleUrl: './app.css'
})
export class App implements OnInit {
  private readonly adService = inject(AdService);

  readonly ads = signal<Ad[]>([]);
  readonly isLoading = signal(true);
  readonly editingAdId = signal<number | null>(null);
  readonly pendingDeleteId = signal<number | null>(null);

  readonly createError = signal<string | null>(null);
  readonly editError = signal<string | null>(null);

  ngOnInit(): void {
    this.loadAds();
  }

  applyFilters(
    search: string,
    category: string,
    minPrice: string,
    maxPrice: string
  ): void {
    this.isLoading.set(true);

    this.adService.getAds(
      search,
      category,
      minPrice ? Number(minPrice) : undefined,
      maxPrice ? Number(maxPrice) : undefined
    ).subscribe({
      next: (ads) => {
        this.ads.set(ads);
        this.isLoading.set(false);
      },
      error: (error) => {
        console.error('Failed to filter ads', error);
        this.isLoading.set(false);
      }
    });
  }

  createAd(
    titleInput: HTMLInputElement,
    descriptionInput: HTMLTextAreaElement,
    priceInput: HTMLInputElement,
    categoryInput: HTMLInputElement,
    imageUrlInput: HTMLInputElement

  ): void {
    const validationError = this.validateAd(
      titleInput.value,
      descriptionInput.value,
      priceInput.value,
      categoryInput.value
    );

    if (validationError) {
      this.createError.set(validationError);
      return;
    }

    const newAd: CreateAd = {
      title: titleInput.value.trim(),
      description: descriptionInput.value.trim(),
      price: Number(priceInput.value),
      category: categoryInput.value.trim(),
      imageUrl: imageUrlInput.value.trim() || undefined
    };

    this.createError.set(null);

    this.adService.createAd(newAd).subscribe({
      next: () => {
        titleInput.value = '';
        descriptionInput.value = '';
        priceInput.value = '';
        categoryInput.value = '';
        imageUrlInput.value = '';

        this.createError.set(null);
        this.loadAds();
      },
      error: (error) => {
        console.error('Failed to create ad', error);
        this.createError.set('Failed to create ad. Please try again.');
      }
    });
  }

  startEdit(id: number): void {
    this.editError.set(null);
    this.editingAdId.set(id);
  }

  cancelEdit(): void {
    this.editError.set(null);
    this.editingAdId.set(null);
  }

  saveEdit(
    id: number,
    titleInput: HTMLInputElement,
    descriptionInput: HTMLTextAreaElement,
    priceInput: HTMLInputElement,
    categoryInput: HTMLInputElement,
    imageUrlInput: HTMLInputElement
  ): void {
    const validationError = this.validateAd(
      titleInput.value,
      descriptionInput.value,
      priceInput.value,
      categoryInput.value
    );

    if (validationError) {
      this.editError.set(validationError);
      return;
    }

    const updatedAd: CreateAd = {
      title: titleInput.value.trim(),
      description: descriptionInput.value.trim(),
      price: Number(priceInput.value),
      category: categoryInput.value.trim(),
      imageUrl: imageUrlInput.value.trim() || undefined
    };

    this.editError.set(null);

    this.adService.updateAd(id, updatedAd).subscribe({
      next: () => {
        this.editError.set(null);
        this.editingAdId.set(null);
        this.loadAds();
      },
      error: (error) => {
        console.error('Failed to update ad', error);
        this.editError.set('Failed to update ad. Please try again.');
      }
    });
  }

  deleteAd(id: number): void {
    this.pendingDeleteId.set(id);
  }

  cancelDelete(): void {
    this.pendingDeleteId.set(null);
  }

  confirmDelete(): void {
    const id = this.pendingDeleteId();

    if (id === null) {
      return;
    }

    this.adService.deleteAd(id).subscribe({
      next: () => {
        this.pendingDeleteId.set(null);
        this.loadAds();
      },
      error: (error) => {
        console.error('Failed to delete ad', error);
      }
    });
  }

  private validateAd(
    title: string,
    description: string,
    priceValue: string,
    category: string
  ): string | null {
    if (!title.trim() || !description.trim() || !category.trim()) {
      return 'Please fill in all fields.';
    }

    const price = Number(priceValue);

    if (!priceValue || Number.isNaN(price) || price <= 0) {
      return 'Please enter a valid price greater than 0.';
    }

    return null;
  }

  private loadAds(): void {
    this.isLoading.set(true);

    this.adService.getAds().subscribe({
      next: (ads) => {
        this.ads.set(ads);
        this.isLoading.set(false);
      },
      error: (error) => {
        console.error('Failed to load ads', error);
        this.isLoading.set(false);
      }
    });
  }
}