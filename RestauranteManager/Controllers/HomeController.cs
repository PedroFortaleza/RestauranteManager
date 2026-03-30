using Microsoft.AspNetCore.Mvc;
using RestauranteManager.Services;

namespace RestauranteManager.Controllers
{
    public class HomeController : Controller
    {
        private readonly ICardapioService _cardapioService;

        public HomeController(ICardapioService cardapioService)
        {
            _cardapioService = cardapioService;
        }

        public async Task<IActionResult> Index()
        {
            var sugestaoChefe = await _cardapioService.GetSugestaoChefeAsync();
            ViewBag.SugestaoChefe = sugestaoChefe;
            return View();
        }
    }
}