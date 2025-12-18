using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Vilcan_Andrea_Lab11.Data;
using Vilcan_Andrea_Lab11.Models;

namespace Vilcan_Andrea_Lab11_API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ShopListsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ShopListsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/ShopLists
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ShopList>>> GetShopLists()
        {
            return await _context.ShopLists.ToListAsync();
        }

        // GET: api/ShopLists/5
        [HttpGet("{id}")]
        public async Task<ActionResult<ShopList>> GetShopList(int id)
        {
            var shopList = await _context.ShopLists.FindAsync(id);

            if (shopList == null)
                return NotFound();

            return shopList;
        }

        // POST: api/ShopLists
        [HttpPost]
        public async Task<ActionResult<ShopList>> CreateShopList(ShopList shopList)
        {
            _context.ShopLists.Add(shopList);
            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetShopList),
                new { id = shopList.ID },
                shopList
            );
        }

        // PUT: api/ShopLists/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateShopList(int id, ShopList shopList)
        {
            if (id != shopList.ID)
                return BadRequest();

            _context.Entry(shopList).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/ShopLists/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteShopList(int id)
        {
            var shopList = await _context.ShopLists.FindAsync(id);

            if (shopList == null)
                return NotFound();

            _context.ShopLists.Remove(shopList);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}