using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShoppingListAPI.Data;
using ShoppingListAPI.Models;

namespace ShoppingListAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ShopListsController : ControllerBase
{
    private readonly ShoppingListContext _context;

    public ShopListsController(ShoppingListContext context)
    {
        _context = context;
    }

    // GET: api/ShopLists
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ShopList>>> GetShopLists()
    {
        // cele mai noi liste primele, ca in Laboratorul 7
        return await _context.ShopList
            .OrderByDescending(s => s.Date)
            .ToListAsync();
    }

    // Sarcina 1: listele a caror descriere contine textul dat
    // GET: api/ShopLists/search?text=lapte
    [HttpGet("search")]
    public async Task<ActionResult<IEnumerable<ShopList>>> SearchShopLists(string text)
    {
        return await _context.ShopList
            .Where(s => s.Description.Contains(text))
            .OrderByDescending(s => s.Date)
            .ToListAsync();
    }

    // GET: api/ShopLists/5
    [HttpGet("{id}")]
    public async Task<ActionResult<ShopList>> GetShopList(int id)
    {
        var shopList = await _context.ShopList.FindAsync(id);
        if (shopList == null)
        {
            return NotFound();
        }
        return shopList;
    }

    // PUT: api/ShopLists/5
    [HttpPut("{id}")]
    public async Task<IActionResult> PutShopList(int id, ShopList shopList)
    {
        if (id != shopList.ID)
        {
            return BadRequest();
        }

        // Sarcina 2: alta lista nu poate avea aceeasi descriere
        if (await DescriptionExistsAsync(shopList))
        {
            return Conflict("Există deja o listă cu această descriere.");
        }

        _context.Entry(shopList).State = EntityState.Modified;
        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!ShopListExists(id))
            {
                return NotFound();
            }
            throw;
        }
        return NoContent();
    }

    // POST: api/ShopLists
    [HttpPost]
    public async Task<ActionResult<ShopList>> PostShopList(ShopList shopList)
    {
        // Sarcina 2: descrierea trebuie sa fie unica
        if (await DescriptionExistsAsync(shopList))
        {
            return Conflict("Există deja o listă cu această descriere.");
        }

        _context.ShopList.Add(shopList);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetShopList), new { id = shopList.ID }, shopList);
    }

    // DELETE: api/ShopLists/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteShopList(int id)
    {
        var shopList = await _context.ShopList.FindAsync(id);
        if (shopList == null)
        {
            return NotFound();
        }
        _context.ShopList.Remove(shopList);
        await _context.SaveChangesAsync();
        return NoContent();
    }

    private bool ShopListExists(int id)
    {
        return _context.ShopList.Any(e => e.ID == id);
    }

    // verifica daca exista o alta lista cu aceeasi descriere
    private Task<bool> DescriptionExistsAsync(ShopList shopList)
    {
        return _context.ShopList.AnyAsync(e =>
            e.ID != shopList.ID && e.Description == shopList.Description);
    }
}
