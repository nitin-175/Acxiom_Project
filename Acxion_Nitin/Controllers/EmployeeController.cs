using Microsoft.AspNetCore.Mvc;
using Acxion_Nitin.Data;
using Acxion_Nitin.Models;

public class EmployeeController : Controller
{
    private readonly AppDbContext _context;

    public EmployeeController(AppDbContext context)
    {
        _context = context;
    }

    public IActionResult Index()
    {
        var list = _context.Employees.ToList();
        return View(list);      // Views/Employee/Index.cshtml
    }

    public IActionResult Add()
    {
        return View();          // Views/Employee/Add.cshtml
    }

    [HttpPost]
    public IActionResult Add(Employee e)
    {
        if (ModelState.IsValid)
        {
            _context.Employees.Add(e);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
        return View(e);
    }

    // ✅ Add this POST Delete action
    [HttpPost]
    public IActionResult Delete(int id)
    {
        var employee = _context.Employees.Find(id);
        if (employee == null)
            return NotFound();

        _context.Employees.Remove(employee);
        _context.SaveChanges();
        return RedirectToAction("Index");
    }
}
