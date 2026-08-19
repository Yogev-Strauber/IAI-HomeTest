using AdsService.Models;

namespace AdsService.Repositories;

public interface IAdsRepository
{
    Task<List<Ad>> GetAllAsync();
    Task<Ad?> GetByIdAsync(int id);
    Task<Ad> CreateAsync(Ad ad);
    Task<bool> UpdateAsync(Ad ad);
    Task<bool> DeleteAsync(int id);
}