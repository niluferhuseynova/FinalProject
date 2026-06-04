using Feane.Services.Interfaces;
using Feane.ViewModels.BookTable;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Feane.Controllers
{
    public class BookController : Controller
    {
        private readonly IBookTableService _service;

        public BookController(IBookTableService service)
        {
            _service = service;
        }

        public async Task<IActionResult> Index()
        {
            var tables = await _service.GetAllAsync();
            return View(tables);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(BookTableCreateVM vm) //parametr list 
        {
            if(!ModelState.IsValid)
            {
                return View(vm);
            }
            await _service.CreateAsync(vm);
            return RedirectToAction("Index","Home");

        }
    }
}
