using basics.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace basics.Controllers;

public class CourseController : Controller
{

    private readonly CourseContext _context;

    public CourseController(CourseContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Ogrenci()
    {

        return View(await _context.Users.ToListAsync());
    }

    public async Task<IActionResult> Dbkurslist()//bu metod view altında bulunan index.cshtml dosyasını render eder
    {
        return View(await _context.Courses.ToListAsync());
    }

    [HttpGet]
    public IActionResult Apply()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Apply(Users model)
    {

        _context.Users.Add(model);
        await _context.SaveChangesAsync();
        return RedirectToAction("Ogrenci", "Course");
    }

    [HttpGet]
    public async Task<IActionResult> EditOgrenci(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }
        var ogrenci = await _context
            .Users
            .Include(o => o.KursKayits)
            .ThenInclude(k => k.Course)
            .FirstOrDefaultAsync(o => o.Id == id);
        if (ogrenci == null)
        {
            return RedirectToAction("Ogrenci", "Course");
        }
        return View(ogrenci);
    }


    [HttpPost]

    public async Task<IActionResult> EditOgrenci(int id, Users model)
    {

        if (id != model.Id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(model);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (_context.Users.Any(o => o.Id == model.Id) == false)
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
            return RedirectToAction("Ogrenci", "Course");


        }
        return View(model);
    }


    public IActionResult CreateCourse()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> CreateCourse(Course model)
    {
        if (ModelState.IsValid)
        {
            _context.Courses.Add(model);
            await _context.SaveChangesAsync();
            return RedirectToAction("dbkurslist", "Course");
        }
        return View(model);
    }


    public IActionResult KursOgrencileri(int courseId)
{
    var kurs = _context.Courses
        .Include(c => c.KursKayits)
        .ThenInclude(k => k.User)
        .FirstOrDefault(c => c.Id == courseId);

    if (kurs == null)
    {
        return NotFound();
    }

    return View(kurs);
}


}