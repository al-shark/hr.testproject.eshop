using Hr.TestProject.Eshop.Data;
using Hr.TestProject.Eshop.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Hr.TestProject.Eshop.Controllers
{
    public class OrdersController : Controller
    {
        private readonly EshopDbContext _context;

        public OrdersController(EshopDbContext context)
        {
            _context = context;
        }

        // GET: Orders
        public async Task<IActionResult> Index()
        {
            var orders = await _context.Orders
                .Include(o => o.Customer)
                .Include(o => o.PaymentMethod)
                .Include(o => o.DeliveryMethod)
                .Include(o => o.OrderStatus)
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();
            
            return View(orders);
        }

        // GET: Orders
        public async Task<IActionResult> Cancel()
        {
            var threeDaysAgo = DateTime.UtcNow.AddDays(-3);
            var orders = await _context.Orders
                .Where(o => o.OrderDate >= threeDaysAgo && !o.OrderStatus.IsCancelled)
                .Include(o => o.Customer)
                .Include(o => o.PaymentMethod)
                .Include(o => o.DeliveryMethod)
                .Include(o => o.OrderStatus)
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();

            return View(orders);
        }

        // GET: Orders/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var order = await _context.Orders
                .Include(o => o.Customer)
                .Include(o => o.PaymentMethod)
                .Include(o => o.DeliveryMethod)
                .Include(o => o.OrderStatus)
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Product)
                .FirstOrDefaultAsync(m => m.Id == id);
            
            if (order == null)
            {
                return NotFound();
            }

            return View(order);
        }

        // GET: Orders/Create
        public async Task<IActionResult> Create()
        {
            await PopulateDropdownLists();
            return View();
        }

        // POST: Orders/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("CustomerId,PaymentMethodId,DeliveryMethodId,OrderStatusId,TotalAmount,ShippingAddress")] Order order)
        {
            if (ModelState.IsValid)
            {
                order.OrderDate = DateTime.UtcNow;
                _context.Add(order);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            
            await PopulateDropdownLists(order);
            return View(order);
        }

        // GET: Orders/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var order = await _context.Orders.FindAsync(id);
            if (order == null)
            {
                return NotFound();
            }
            
            await PopulateDropdownLists(order);
            return View(order);
        }

        // POST: Orders/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,CustomerId,PaymentMethodId,DeliveryMethodId,OrderStatusId,OrderDate,TotalAmount,ShippingAddress")] Order order)
        {
            if (id != order.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(order);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!OrderExists(order.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            
            await PopulateDropdownLists(order);
            return View(order);
        }

        private async Task PopulateDropdownLists(Order? order = null)
        {
            ViewBag.CustomerId = new SelectList(await _context.Customers.Where(c => c.IsActive).ToListAsync(), "Id", "Email", order?.CustomerId);
            ViewBag.PaymentMethodId = new SelectList(await _context.PaymentMethods.ToListAsync(), "Id", "Name", order?.PaymentMethodId);
            ViewBag.DeliveryMethodId = new SelectList(await _context.DeliveryMethods.ToListAsync(), "Id", "Name", order?.DeliveryMethodId);
            ViewBag.OrderStatusId = new SelectList(await _context.OrderStatuses.ToListAsync(), "Id", "Name", order?.OrderStatusId);
        }

        private bool OrderExists(int id)
        {
            return _context.Orders.Any(e => e.Id == id);
        }
    }
}
