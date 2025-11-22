using Microsoft.AspNetCore.Mvc;
using Acxion_Nitin.Data;
using Acxion_Nitin.Models;
using System.Linq;

public class DashboardController : Controller
{
    private readonly AppDbContext _context;

    public DashboardController(AppDbContext context)
    {
        _context = context;
    }

    public IActionResult Index()
    {
        var model = new CRMReportViewModel
        {
            TotalCustomers = _context.Customers.Count(),
            TotalEmployees = _context.Employees.Count(),
            RecentCustomers = _context.Customers.OrderByDescending(c => c.Id).Take(5).ToList(),
            RecentEmployees = _context.Employees.OrderByDescending(e => e.Id).Take(5).ToList()
        };

        return View(model);
    }
}
