using Microsoft.AspNetCore.Mvc;
using NGUYENTRANVIETANH.Models;

namespace NGUYENTRANVIETANH.Controllers
{
    public class RonaldoController : Controller
    {
        //Gia lap csdl
        private static List<Ronaldo> ronaldos = new List<Ronaldo>()
        {
            new Ronaldo{RonaldoId = 1, RonaldoName="Ronaldo Siuuu" },
            new Ronaldo{RonaldoId = 2, RonaldoName="Ronaldo Dang Cap" },
        };
        public IActionResult Index()
        {
            return View(ronaldos);
        }
        public IActionResult Create()
        {
            return View();
        }
        //HttpPost: Nhan du lieu tu form gui len
    }
}
