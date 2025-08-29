using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using basics.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Threading.Tasks;


namespace basics.Controllers
{
    public class KursKayitController : Controller
    {

        private readonly CourseContext _context;
        public KursKayitController(CourseContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var KursKayits = await _context
                        .KursKayits
                        .Include(x => x.User)
                        .Include(x => x.Course)
                        .ToListAsync();

            return View(KursKayits);
        }

        public async Task<IActionResult> Create()
        {
            ViewBag.Users = new SelectList(await _context.Users.ToListAsync(), "Id", "Name");//Selectlist <select> html elemanına veri göndermek için kullanılır
            ViewBag.Kurslar = new SelectList(await _context.Courses.ToListAsync(), "Id", "Title");

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]

        public async Task<IActionResult> Create(KursKayit model)
        {
            model.KayitTarihi = DateTime.Now;
            _context.KursKayits.Add(model);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }

    }
}