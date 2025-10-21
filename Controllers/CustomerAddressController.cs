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

        // GET: CustomerAddress/Create?customerId=5
        [HttpGet]
        public async Task<IActionResult> Create(int? customerId)
        {
            if (!customerId.HasValue || customerId.Value == 0)
            {
                return BadRequest("customerId parametresi gereklidir.");
            }

            var customer = await _context.Customers.FindAsync(customerId.Value);
            if (customer == null)
            {
                return NotFound($"Müşteri bulunamadı.");
            }

            ViewBag.Customer = customer;
            var address = new CustomerAddress { CustomerId = customerId.Value };
            return View(address);
        }

        // POST: CustomerAddress/SaveAddress  
        [HttpPost]
        public async Task<IActionResult> SaveAddress(CustomerAddress model)
        {
            if (string.IsNullOrWhiteSpace(model.AddressType) || 
                string.IsNullOrWhiteSpace(model.Country) || 
                string.IsNullOrWhiteSpace(model.City) || 
                string.IsNullOrWhiteSpace(model.Town) || 
                string.IsNullOrWhiteSpace(model.Address))
            {
                // Reload customer data when validation fails
                var customerFail = await _context.Customers.FindAsync(model.CustomerId);
                if (customerFail != null)
                {
                    ViewBag.Customer = customerFail;
                }
                TempData["Error"] = "Lütfen tüm zorunlu alanları doldurun.";
                return View("Create", model);
            }

            model.IsActive = true;
            _context.CustomerAddresses.Add(model);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Adres başarıyla eklendi!";
            return RedirectToAction("Details", "Customer", new { id = model.CustomerId });
        }

        // GET: CustomerAddress/Edit/5
        [HttpGet]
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

        // POST: CustomerAddress/SaveEdit
        [HttpPost]
        public async Task<IActionResult> SaveEdit(int id, CustomerAddress address)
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

            // Reload customer data when validation fails
            var customer = await _context.Customers.FindAsync(address.CustomerId);
            if (customer == null)
            {
                return NotFound();
            }
            
            address.Customer = customer;
            return View("Edit", address);
        }

        // GET: CustomerAddress/Delete/5
        [HttpGet]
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

        // POST: CustomerAddress/Delete/5
        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var address = await _context.CustomerAddresses.FindAsync(id);
            if (address == null)
            {
                return NotFound();
            }

            address.IsActive = false;
            await _context.SaveChangesAsync();

            return RedirectToAction("Details", "Customer", new { id = address.CustomerId });
        }

        private bool AddressExists(int id)
        {
            return _context.CustomerAddresses.Any(e => e.AddressId == id);
        }
    }
}
