using Core.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RestauranteWeb.Helpers;
using RestauranteWeb.Models;
using System.Diagnostics;

namespace RestauranteWeb.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly IRestauranteService _restauranteService;
        private readonly IFuncionarioService _funcionarioService;
        private readonly IMesaService _mesaService;
        private readonly IItemCardapioService _itemCardapioService;
        private readonly IAtendimentoService _atendimentoService;
        private readonly UsuarioAtual _usuarioAtual;

        public HomeController(
            IRestauranteService restauranteService,
            IFuncionarioService funcionarioService,
            IMesaService mesaService,
            IItemCardapioService itemCardapioService,
            IAtendimentoService atendimentoService,
            UsuarioAtual usuarioAtual)
        {
            _restauranteService = restauranteService;
            _funcionarioService = funcionarioService;
            _mesaService = mesaService;
            _itemCardapioService = itemCardapioService;
            _atendimentoService = atendimentoService;
            _usuarioAtual = usuarioAtual;
        }

        public IActionResult Index()
        {
            if (_usuarioAtual.IsAdmin)
            {
                ViewData["Restaurantes"] = _restauranteService.GetAll().Count();
                ViewData["Funcionarios"] = _funcionarioService.GetAll().Count();
                ViewData["Mesas"] = _mesaService.GetAll().Count();
                ViewData["ItensCardapio"] = _itemCardapioService.GetAll().Count();
                ViewData["Atendimentos"] = _atendimentoService.GetAll().Count();
            }
            else
            {
                ViewData["Restaurantes"] = _restauranteService.GetAll().Count(r => _usuarioAtual.PodeAcessar(r.Id));
                ViewData["Funcionarios"] = _funcionarioService.GetAll().Count(f => _usuarioAtual.PodeAcessar(f.IdRestaurante));
                ViewData["Mesas"] = _mesaService.GetAll().Count(m => _usuarioAtual.PodeAcessar(m.IdRestaurante));
                ViewData["ItensCardapio"] = _itemCardapioService.GetAll().Count(i => _usuarioAtual.PodeAcessar(i.IdRestaurante));
                ViewData["Atendimentos"] = _atendimentoService.GetAll().Count(a => _usuarioAtual.PodeAcessar(a.IdMesaNavigation.IdRestaurante));
            }
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [AllowAnonymous]
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
