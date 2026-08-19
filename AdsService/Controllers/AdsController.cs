using AdsService.Models;
using AdsService.Services;
using Microsoft.AspNetCore.Mvc;
using AdsService.DTOs;

namespace AdsService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AdsController : ControllerBase
{
    private readonly IAdService _adService;

    public AdsController(IAdService adService)
    {
        _adService = adService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Ad>>> GetAll(
        [FromQuery] string? search,
        [FromQuery] string? category,
        [FromQuery] decimal? minPrice,
        [FromQuery] decimal? maxPrice)
    {
        if (
            minPrice.HasValue &&
            maxPrice.HasValue &&
            minPrice.Value > maxPrice.Value
           )
        {
            return BadRequest("minPrice cannot be greater than maxPrice.");
        }
        var ads = await _adService.GetAllAsync(
            search,
            category,
            minPrice,
            maxPrice);

        return Ok(ads);
    }

    [HttpPost]
    public async Task<ActionResult<Ad>> Create(CreateAdRequest request)
    {
        var ad = new Ad
        {
            Title = request.Title,
            Description = request.Description,
            Price = request.Price,
            Category = request.Category,
            ImageUrl = request.ImageUrl
        };

        var createdAd = await _adService.CreateAsync(ad);

        return CreatedAtAction(
            nameof(GetById),
            new { id = createdAd.Id },
            createdAd
        );
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Ad>> GetById(int id)
    {
        var ad = await _adService.GetByIdAsync(id);

        if (ad is null)
            return NotFound();

        return Ok(ad);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<Ad>> Update(int id, UpdateAdRequest request)
    {
        var updatedAd = await _adService.UpdateAsync(id, request);

        if (updatedAd is null)
        {
            return NotFound();
        }

        return Ok(updatedAd);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _adService.DeleteAsync(id);

        if (!deleted)
        {
            return NotFound();
        }

        return NoContent();
    }








}