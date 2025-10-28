using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Salat.Data;
using Salat.Models;

namespace Salat.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SalatController : ControllerBase
{
    private readonly SalatDbContext _db;
    public SalatController(SalatDbContext db) => _db = db;

    // Получить все блюда
    [HttpGet("foods")]
    public async Task<IEnumerable<Food>> GetFoods() =>
        await _db.Foods.Include(f => f.Components).ThenInclude(c => c.FoodItem).ToListAsync();

    // Добавить toiduaine
    [HttpPost("fooditem")]
    public async Task<IActionResult> AddFoodItem(FoodItem item)
    {
        if (item.SumPct > 100) return BadRequest("Protsentide summa ei tohi ületada 100");
        _db.FoodItems.Add(item);
        await _db.SaveChangesAsync();
        return Ok(item);
    }

    // Создать рецепт (toit)
    [HttpPost("food")]
    public async Task<IActionResult> CreateFood([FromBody] Food food)
    {
        _db.Foods.Add(food);
        await _db.SaveChangesAsync();
        return Ok(food);
    }

    // Добавить компонент в рецепт
    [HttpPost("food/{foodId}/component")]
    public async Task<IActionResult> AddComponent(int foodId, [FromBody] FoodComponent comp)
    {
        if (!_db.Foods.Any(f => f.Id == foodId)) return NotFound("Toit ei leitud");
        if (!_db.FoodItems.Any(f => f.Id == comp.FoodItemId)) return NotFound("Toiduaine ei leitud");

        comp.FoodId = foodId;
        _db.FoodComponents.Add(comp);
        await _db.SaveChangesAsync();

        return Ok(await _db.Foods.Include(f => f.Components).ThenInclude(c => c.FoodItem)
                                 .FirstAsync(f => f.Id == foodId));
    }

    // Макросы и масштабирование
    [HttpGet("food/{id}/macros")]
    public async Task<IActionResult> Macros(int id, [FromQuery] double? scale)
    {
        var f = await _db.Foods.Include(x => x.Components).ThenInclude(c => c.FoodItem)
                               .FirstOrDefaultAsync(x => x.Id == id);
        if (f == null) return NotFound();

        var total = new
        {
            weight = f.TotalWeightGrams(),
            protein = f.TotalProteinGrams(),
            fat = f.TotalFatGrams(),
            carbs = f.TotalCarbsGrams()
        };

        if (scale is null) return Ok(total);
        var (factor, list) = f.ScaleTo(scale.Value);
        return Ok(new { total, scaleTo = scale, factor, list });
    }
    [HttpGet("fooditems")]
    public async Task<IEnumerable<FoodItem>> GetFoodItems() =>
    await _db.FoodItems.OrderBy(x => x.Name).ToListAsync();

}
