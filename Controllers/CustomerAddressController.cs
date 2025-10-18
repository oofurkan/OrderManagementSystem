using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OrderManagementSystem.Data;
using OrderManagementSystem.Models;
using OrderManagementSystem.Attributes;

namespace OrderManagementSystem.Controllers
{
    [RequireLogin]
    public class CustomerAddressController : Controller
    {
        private readonly AppDbContext _context;

        public CustomerAddressController(AppDbContext context)
        {
            _context = context;
        }

        // GET: CustomerAddress/Create/5 (customerId)
        public async Task<IActionResult> Create(int customerId)
        {
            var customer = await _context.Customers.FindAsync(customerId);
            if (customer == null)
            {
                return NotFound();
            }

            ViewBag.Customer = customer;
            var address = new CustomerAddress { CustomerId = customerId };
            return View(address);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CustomerAddress address)
        {
            if (ModelState.IsValid)
            {
                address.IsActive = true;
                _context.CustomerAddresses.Add(address);
                await _context.SaveChangesAsync();

                return RedirectToAction("Details", "Customer", new { id = address.CustomerId });
            }

            ViewBag.Customer = await _context.Customers.FindAsync(address.CustomerId);
            return View(address);
        }

        // GET: CustomerAddress/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var address = await _context.CustomerAddresses
                .Include(a => a.Customer)
                .FirstOrDefaultAsync(a => a.AddressId == id);

            if (address == null)
            {
                return NotFound();
            }

            return View(address);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, CustomerAddress address)
        {
            if (id != address.AddressId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(address);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!AddressExists(address.AddressId))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }

                return RedirectToAction("Details", "Customer", new { id = address.CustomerId });
            }

            address.Customer = await _context.Customers.FindAsync(address.CustomerId);
            return View(address);
        }

        // GET: CustomerAddress/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var address = await _context.CustomerAddresses
                .Include(a => a.Customer)
                .FirstOrDefaultAsync(a => a.AddressId == id);

            if (address == null)
            {
                return NotFound();
            }

            return View(address);
        }

        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var address = await _context.CustomerAddresses.FindAsync(id);
            if (address != null)
            {
                address.IsActive = false;
                await _context.SaveChangesAsync();
            }

            return RedirectToAction("Details", "Customer", new { id = address.CustomerId });
        }

        private bool AddressExists(int id)
        {
            return _context.CustomerAddresses.Any(e => e.AddressId == id);
        }
    }
}
