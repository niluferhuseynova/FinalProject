using Feane.Helper;
using Feane.Services.Interfaces;
using Feane.ViewModels.Appaeareance;
using Feane.ViewModels.Customers;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Feane.Areas.Admin.Controllers
{

    public class CustomersController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
