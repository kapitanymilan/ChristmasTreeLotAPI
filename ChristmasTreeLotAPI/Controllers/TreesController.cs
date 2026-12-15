using ChristmasTreeLotAPI.Data;
using ChristmasTreeLotAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace ChristmasTreeLotAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class TreesController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    public TreesController(ApplicationDbContext context)
    {
        _context = context;
    }
    // GET: api/trees
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Tree>>> GetTrees()
    {
        return await _context.Trees.OrderBy(t => t.Price).ToListAsync();
    }
    // GET: api/trees/5
    [HttpGet("{id:int}")]
    public async Task<ActionResult<Tree>> GetTree(int id)
    {
        var tree = await _context.Trees.FindAsync(id);
        if (tree == null)
        {
            return NotFound();
        }
        return tree;
    }
    // GET: api/trees/budget/10000
    [HttpGet("budget/{maxPrice:int}")]
    public async Task<ActionResult<IEnumerable<Tree>>> GetTreesForBudget(int maxPrice)
    {
        return await _context.Trees
        .Where(t => !t.IsSold && t.Price <= maxPrice)
        .OrderByDescending(t => t.HeightCm)
        .ThenBy(t => t.Price)
        .ToListAsync();
    }
    // POST: api/trees
    [HttpPost]
    public async Task<ActionResult<Tree>> PostTree(CreateTreeDTO dto)
    {
        var tree = new Tree
        {
            Species = dto.Species,
            Grower = dto.Grower,
            HeightCm = dto.HeightCm,
            Price = dto.Price,
            IsPotted = dto.IsPotted,
            IsSold = false
        };
        _context.Trees.Add(tree);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetTree), new { id = tree.Id }, tree);
    }
    // PUT: api/trees/5
    [HttpPut("{id:int}")]
    public async Task<IActionResult> PutTree(int id, UpdateTreeDTO dto)
    {
        var tree = await _context.Trees.FindAsync(id);
        if (tree == null)
        {
            return NotFound();
        }
        tree.Species = dto.Species;
        tree.Grower = dto.Grower;
        tree.HeightCm = dto.HeightCm;
        tree.Price = dto.Price;
        tree.IsPotted = dto.IsPotted;
        tree.IsSold = dto.IsSold;

        await _context.SaveChangesAsync();
        return NoContent();
    }
    // DELETE: api/trees/5
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteTree(int id)
    {
        var tree = await _context.Trees.FindAsync(id);
        if (tree == null)
        {
            return NotFound();
        }
        _context.Trees.Remove(tree);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}
