using Microsoft.AspNetCore.Mvc;
using Acxion_Nitin.Data;
using Acxion_Nitin.Models;

public class CustomerController : Controller
{
    private readonly AppDbContext _context;

    public CustomerController(AppDbContext context)
    {
        _context = context;
    }

    public IActionResult Index()
    {
        var customers = _context.Customers.ToList();
        return View(customers);
    }

    public IActionResult Add()
    {
        return View(new Customer());
    }

    [HttpPost]
    public IActionResult Add(Customer customer)
    {
        _context.Customers.Add(customer);
        _context.SaveChanges();
        return RedirectToAction("Index");
    }

    public IActionResult Delete(int id)
    {
        var c = _context.Customers.Find(id);
        if (c != null)
        {
            _context.Customers.Remove(c);
            _context.SaveChanges();
        }
        return RedirectToAction("Index");
    }
}
