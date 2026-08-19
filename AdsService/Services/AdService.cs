using AdsService.DTOs;
using AdsService.Models;
using AdsService.Repositories;

namespace AdsService.Services;

public class AdService : IAdService
{
    private readonly IAdsRepository _repository;

    public AdService(IAdsRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<Ad>> GetAllAsync(
        string? search = null,
        string? category = null,
        decimal? minPrice = null,
        decimal? maxPrice = null)
    {
        IEnumerable<Ad> ads = await _repository.GetAllAsync();

        if (!string.IsNullOrWhiteSpace(search))
        {
            ads = ads.Where(ad =>
                ad.Title.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                ad.Description.Contains(search, StringComparison.OrdinalIgnoreCase));
        }

        if (!string.IsNullOrWhiteSpace(category))
        {
            ads = ads.Where(ad =>
                ad.Category.Equals(category, StringComparison.OrdinalIgnoreCase));
        }

        if (minPrice.HasValue)
        {
            ads = ads.Where(ad => ad.Price >= minPrice.Value);
        }

        if (maxPrice.HasValue)
        {
            ads = ads.Where(ad => ad.Price <= maxPrice.Value);
        }

        return ads;
    }

    public Task<Ad?> GetByIdAsync(int id)
        => _repository.GetByIdAsync(id);

    public Task<Ad> CreateAsync(Ad ad)
        => _repository.CreateAsync(ad);

    public Task<bool> DeleteAsync(int id)
        => _repository.DeleteAsync(id);

    public async Task<Ad?> UpdateAsync(int id, UpdateAdRequest request)
    {
        var existingAd = await _repository.GetByIdAsync(id);

        if (existingAd is null)
        {
            return null;
        }

        existingAd.Title = request.Title;
        existingAd.Description = request.Description;
        existingAd.Price = request.Price;
        existingAd.Category = request.Category;
        existingAd.ImageUrl = request.ImageUrl;

        var updated = await _repository.UpdateAsync(existingAd);

        if (!updated)
        {
            return null;
        }

        return existingAd;
    }
}