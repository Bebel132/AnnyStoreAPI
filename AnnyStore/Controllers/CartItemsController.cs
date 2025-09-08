using AnnyStore.Context;
using AnnyStore.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace AnnyStore.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CartItemsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public CartItemsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/CartItems
        [HttpGet]
        [EnableQuery]
        [Authorize]
        public async Task<ActionResult<IEnumerable<CartItem>>> GetCartItems()
        {
            return await _context.CartItems.Include(ci => ci.Product).Include(ci => ci.Cart).ToListAsync();
        }

        // GET: api/CartItems/5
        [HttpGet("{id}")]
        [EnableQuery]
        [Authorize]
        public async Task<ActionResult<CartItem>> GetCartItem(int id)
        {
            var cartItem = await _context.CartItems.FindAsync(id);

            if (cartItem == null)
            {
                return NotFound();
            }

            return cartItem;
        }

        // PUT: api/CartItems/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        [Authorize]
        public async Task<IActionResult> PutCartItem(int id, CartItem cartItem)
        {
            if (id != cartItem.Id)
            {
                return BadRequest();
            }
            
            if(cartItem.Quantity == 0)
            {
                await DeleteCartItem(id);
            } else
            {
                var existingItem = await _context.CartItems.FindAsync(id);
                var cart = await _context.Carts.FindAsync(cartItem.CartId);

                int diff = existingItem.Quantity - cartItem.Quantity;
                existingItem.Quantity = cartItem.Quantity;

                if (diff != 0)
                {
                    if (diff > 0)
                    {
                        cart.CartPrice -= diff * cartItem.ItemPrice;
                    }
                    else
                    {
                        cart.CartPrice += (diff * cartItem.ItemPrice) * -1;
                    }
                }
                else
                {
                    cart.CartPrice += cartItem.ItemPrice;
                }

                try
                {
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CartItemExists(id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
            }

            return NoContent();
        }

        // POST: api/CartItems
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        [Authorize]
        public async Task<ActionResult<CartItem>> PostCartItem(CartItem cartItem)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var cartItemExists = await _context.CartItems.FirstOrDefaultAsync(a => a.ProductId == cartItem.ProductId 
                && a.Cart.UserId == userId);

            if (cartItemExists == null) {
                var product = await _context.Products.FindAsync(cartItem.ProductId);

                cartItem.ItemPrice = product.Price;

                _context.CartItems.Add(cartItem);

                var cart = await _context.Carts.FindAsync(cartItem.CartId);

                cart.CartPrice += cartItem.ItemPrice * cartItem.Quantity;

                await _context.SaveChangesAsync();

                return CreatedAtAction("GetCartItem", new { id = cartItem.Id }, cartItem);
            } else
            {
                var newCartItemEdit = cartItemExists;
                newCartItemEdit.Quantity++;
                await PutCartItem(cartItemExists.Id, newCartItemEdit);
                return Ok();
            }     
        }

        // DELETE: api/CartItems/5
        [HttpDelete("{id}")]
        [Authorize]
        public async Task<IActionResult> DeleteCartItem(int id)
        {
            var cartItem = await _context.CartItems.FindAsync(id);
            if (cartItem == null)
            {
                return NotFound();
            }

            var cart = await _context.Carts.FindAsync(cartItem.CartId);

            cart.CartPrice = cart.CartPrice - (cartItem.ItemPrice * cartItem.Quantity);

            _context.CartItems.Remove(cartItem);

            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool CartItemExists(int id)
        {
            return _context.CartItems.Any(e => e.Id == id);
        }
    }
}
