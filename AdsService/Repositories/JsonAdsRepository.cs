using System.Text.Json;
using AdsService.Models;

namespace AdsService.Repositories;

public class JsonAdsRepository : IAdsRepository
{
    private readonly string _filePath;

    public JsonAdsRepository(IWebHostEnvironment environment)
    {
        _filePath = Path.Combine(
            environment.ContentRootPath,
            "Data",
            "ads.json"
        );
    }

    public async Task<List<Ad>> GetAllAsync()
    {
        if (!File.Exists(_filePath))
            return new List<Ad>();

        var json = await File.ReadAllTextAsync(_filePath);

        return JsonSerializer.Deserialize<List<Ad>>(json)
               ?? new List<Ad>();
    }

    public async Task<Ad> CreateAsync(Ad ad)
    {
        var ads = await GetAllAsync();

        ad.Id = ads.Count == 0
            ? 1
            : ads.Max(x => x.Id) + 1;

        ad.CreatedAt = DateTime.UtcNow;

        ads.Add(ad);

        var json = JsonSerializer.Serialize(
            ads,
            new JsonSerializerOptions
            {
                WriteIndented = true
            });

        await File.WriteAllTextAsync(_filePath, json);

        return ad;
    }
    public async Task<Ad?> GetByIdAsync(int id)
    {
        var ads = await GetAllAsync();

        return ads.FirstOrDefault(ad => ad.Id == id);
    }

    public async Task<bool> UpdateAsync(Ad ad)
    {
        var ads = await GetAllAsync();

        var index = ads.FindIndex(x => x.Id == ad.Id);

        if (index == -1)
            return false;

        ads[index] = ad;

        var json = JsonSerializer.Serialize(
            ads,
            new JsonSerializerOptions
            {
                WriteIndented = true
            });

        await File.WriteAllTextAsync(_filePath, json);

        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var ads = await GetAllAsync();

        var ad = ads.FirstOrDefault(x => x.Id == id);

        if (ad is null)
            return false;

        ads.Remove(ad);

        var json = JsonSerializer.Serialize(
            ads,
            new JsonSerializerOptions
            {
                WriteIndented = true
            });

        await File.WriteAllTextAsync(_filePath, json);

        return true;
    }
}