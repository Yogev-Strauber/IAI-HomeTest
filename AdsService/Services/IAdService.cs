using AdsService.Models;
using AdsService.DTOs;

namespace AdsService.Services;

public interface IAdService
{
    Task<IEnumerable<Ad>> GetAllAsync(string? search = null, string? category = null,
                                         decimal? minPrice = null, decimal? maxPrice = null);
    Task<Ad?> GetByIdAsync(int id);
    Task<Ad> CreateAsync(Ad ad);
    Task<bool> DeleteAsync(int id);
    Task<Ad?> UpdateAsync(int id, UpdateAdRequest request);
}