using EmployeeApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EmployeeApp.Controllers
{
    public class EmployeeController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _env;

        public EmployeeController(AppDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        // Index: list + optional search
        public async Task<IActionResult> Index(string q)
        {
            var query = _context.Employees.AsQueryable();
            if (!string.IsNullOrEmpty(q))
                query = query.Where(e => e.Name.Contains(q) || e.Email.Contains(q));
            var list = await query.OrderByDescending(e => e.Id).ToListAsync();
            return View(list);
        }

        // GET: Create
        public IActionResult Create() => View();

        // POST: Create with file uploads
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Employee employee, IFormFile ProfilePic, IFormFile Doc, string[] qualifications)
        {
            // simple qualifications handling (from checkboxes)
            if (qualifications != null && qualifications.Length > 0)
                employee.Qualification = string.Join(",", qualifications);

            if (ProfilePic != null && ProfilePic.Length > 0)
            {
                var uploads = Path.Combine(_env.WebRootPath, "uploads");
                Directory.CreateDirectory(uploads);
                var fileName = Guid.NewGuid().ToString() + Path.GetExtension(ProfilePic.FileName);
                var path = Path.Combine(uploads, fileName);
                using (var fs = new FileStream(path, FileMode.Create)) await ProfilePic.CopyToAsync(fs);
                employee.ProfilePicture = "/uploads/" + fileName;
            }

            if (Doc != null && Doc.Length > 0)
            {
                var uploads = Path.Combine(_env.WebRootPath, "uploads");
                Directory.CreateDirectory(uploads);
                var fileName = Guid.NewGuid().ToString() + Path.GetExtension(Doc.FileName);
                var path = Path.Combine(uploads, fileName);
                using (var fs = new FileStream(path, FileMode.Create)) await Doc.CopyToAsync(fs);
                employee.Document = "/uploads/" + fileName;
            }

            _context.Employees.Add(employee);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // GET: Edit
        public async Task<IActionResult> Edit(int id)
        {
            var emp = await _context.Employees.FindAsync(id);
            if (emp == null) return NotFound();
            return View(emp);
        }

        // POST: Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Employee employee, IFormFile ProfilePic, IFormFile Doc, string[] qualifications)
        {
            var emp = await _context.Employees.FindAsync(id);
            if (emp == null) return NotFound();

            emp.Name = employee.Name;
            emp.Email = employee.Email;
            emp.Gender = employee.Gender;
            emp.DOB = employee.DOB;

            if (qualifications != null && qualifications.Length > 0)
                emp.Qualification = string.Join(",", qualifications);

            if (ProfilePic != null && ProfilePic.Length > 0)
            {
                var uploads = Path.Combine(_env.WebRootPath, "uploads");
                Directory.CreateDirectory(uploads);
                var fileName = Guid.NewGuid().ToString() + Path.GetExtension(ProfilePic.FileName);
                var path = Path.Combine(uploads, fileName);
                using (var fs = new FileStream(path, FileMode.Create)) await ProfilePic.CopyToAsync(fs);
                emp.ProfilePicture = "/uploads/" + fileName;
            }

            if (Doc != null && Doc.Length > 0)
            {
                var uploads = Path.Combine(_env.WebRootPath, "uploads");
                Directory.CreateDirectory(uploads);
                var fileName = Guid.NewGuid().ToString() + Path.GetExtension(Doc.FileName);
                var path = Path.Combine(uploads, fileName);
                using (var fs = new FileStream(path, FileMode.Create)) await Doc.CopyToAsync(fs);
                emp.Document = "/uploads/" + fileName;
            }

            _context.Employees.Update(emp);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // GET: Delete confirm
        public async Task<IActionResult> Delete(int id)
        {
            var emp = await _context.Employees.FindAsync(id);
            if (emp == null) return NotFound();
            return View(emp);
        }

        // POST: Delete
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var emp = await _context.Employees.FindAsync(id);
            if (emp != null)
            {
                _context.Employees.Remove(emp);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
