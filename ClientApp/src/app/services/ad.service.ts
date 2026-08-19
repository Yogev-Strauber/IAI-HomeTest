import { inject, Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Ad } from '../models/ad.model';
import { CreateAd } from '../models/create-ad.model';

@Injectable({
    providedIn: 'root'
})
export class AdService {
    private readonly http = inject(HttpClient);
    private readonly apiUrl = 'http://localhost:5098/api/Ads';

    getAds(
        search?: string,
        category?: string,
        minPrice?: number,
        maxPrice?: number
    ): Observable<Ad[]> {
        let params = new HttpParams();

        if (search) {
            params = params.set('search', search);
        }

        if (category) {
            params = params.set('category', category);
        }

        if (minPrice !== undefined) {
            params = params.set('minPrice', minPrice);
        }

        if (maxPrice !== undefined) {
            params = params.set('maxPrice', maxPrice);
        }

        return this.http.get<Ad[]>(this.apiUrl, { params });
    }

    createAd(ad: CreateAd): Observable<Ad> {
        return this.http.post<Ad>(this.apiUrl, ad);
    }

    deleteAd(id: number): Observable<void> {
        return this.http.delete<void>(`${this.apiUrl}/${id}`);
    }

    updateAd(id: number, ad: CreateAd): Observable<Ad> {
        return this.http.put<Ad>(`${this.apiUrl}/${id}`, ad);
    }
}