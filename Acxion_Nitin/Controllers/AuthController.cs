using Microsoft.AspNetCore.Mvc;
using Acxion_Nitin.Data;
using Acxion_Nitin.Models;
using System.Linq;

public class AuthController : Controller
{
    private readonly AppDbContext _context;

    public AuthController(AppDbContext context)
    {
        _context = context;
    }

    public IActionResult Landing()
    {
        return View();
    }

    public IActionResult Signup()
    {
        return View(new UserLogin());
    }

    [HttpPost]
    public IActionResult Signup(UserLogin user)
    {
        _context.Users.Add(user);
        _context.SaveChanges();
        return RedirectToAction("Login");
    }

    public IActionResult Login()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Login(string email, string password)
    {
        email = email?.Trim().ToLower();
        password = password?.Trim();

        var user = _context.Users
            .FirstOrDefault(u =>
                u.Email.ToLower() == email &&
                u.Password == password);

        if (user == null)
        {
            ViewBag.Error = "Invalid Credentials";
            return View();
        }

        return RedirectToAction("Index", "Dashboard");
    }
}
