using Core;
using Core.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using RestauranteWeb.Helpers;
using RestauranteWeb.Mappers;
using RestauranteWeb.Models;

namespace RestauranteWeb.Controllers
{
    [Authorize]
    public class ItemCardapioController : Controller
    {
        private readonly IItemCardapioService itemCardapioService;
        private readonly IGrupoCardapioService grupoCardapioService;
        private readonly IRestauranteService restauranteService;
        private readonly UsuarioAtual _usuarioAtual;

        public ItemCardapioController(IItemCardapioService itemCardapioService, IGrupoCardapioService grupoCardapioService, IRestauranteService restauranteService, UsuarioAtual usuarioAtual)
        {
            this.itemCardapioService = itemCardapioService;
            this.grupoCardapioService = grupoCardapioService;
            this.restauranteService = restauranteService;
            this._usuarioAtual = usuarioAtual;
        }

        private void SelectDeListas(ItemCardapioViewModel model)
        {
            model.ListaGruposCardapio = new SelectList(grupoCardapioService.GetAll(), "Id", "Nome", model.IdGrupoCardapio);
            model.ListaRestaurantes = new SelectList(restauranteService.GetAll()
                .Where(r => _usuarioAtual.PodeAcessar(r.Id)), "Id", "Nome", model.IdRestaurante?.ToString());
        }

        // GET: ItemCardapioController
        public ActionResult Index()
        {
            var listaItensCardapio = itemCardapioService.GetAll()
                .Where(x => _usuarioAtual.PodeAcessar(x.IdRestaurante));
            var listaItensCardapioModel = ItemCardapioMapper.ToViewModel(listaItensCardapio);
            return View(listaItensCardapioModel);
        }

        // GET: ItemCardapioController/Details/5
        public ActionResult Details(uint id)
        {
            var itemCardapio = itemCardapioService.Get(id);
            if (itemCardapio == null || !_usuarioAtual.PodeAcessar(itemCardapio.IdRestaurante))
                return NotFound();
            return View(ItemCardapioMapper.ToViewModel(itemCardapio));
        }

        // GET: ItemCardapioController/Create
        public ActionResult Create()
        {
            var itemCardapioModel = new ItemCardapioViewModel();
            SelectDeListas(itemCardapioModel);
            return View(itemCardapioModel);
        }

        // POST: ItemCardapioController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(ItemCardapioViewModel itemCardapioModel)
        {
            if (!ModelState.IsValid)
            {
                SelectDeListas(itemCardapioModel);
                return View(itemCardapioModel);
            }

            if (itemCardapioModel.IdRestaurante is null || !_usuarioAtual.PodeAcessar(itemCardapioModel.IdRestaurante.Value))
            {
                return NotFound();
            }

            var itemCardapio = ItemCardapioMapper.ToEntity(itemCardapioModel);
            itemCardapioService.Create(itemCardapio);
            return RedirectToAction(nameof(Index));
        }

        // GET: ItemCardapioController/Edit/5
        public ActionResult Edit(uint id)
        {
            var itemCardapio = itemCardapioService.Get(id);
            if (itemCardapio == null || !_usuarioAtual.PodeAcessar(itemCardapio.IdRestaurante))
                return NotFound();
            var itemCardapioModel = ItemCardapioMapper.ToViewModel(itemCardapio);
            SelectDeListas(itemCardapioModel);
            return View(itemCardapioModel);
        }

        // POST: ItemCardapioController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(uint id, ItemCardapioViewModel itemCardapioModel)
        {
            if (id != itemCardapioModel.Id)
                return BadRequest();

            if (!ModelState.IsValid)
            {
                SelectDeListas(itemCardapioModel);
                return View(itemCardapioModel);
            }

            if (itemCardapioModel.IdRestaurante is null || !_usuarioAtual.PodeAcessar(itemCardapioModel.IdRestaurante.Value))
            {
                return NotFound();
            }

            var existente = itemCardapioService.Get(id);
            if (existente is null || !_usuarioAtual.PodeAcessar(existente.IdRestaurante))
            {
                return NotFound();
            }

            Itemcardapio itemCardapio = ItemCardapioMapper.ToEntity(itemCardapioModel);
            itemCardapioService.Edit(itemCardapio);
            return RedirectToAction(nameof(Index));
        }

        // GET: ItemCardapioController/Delete/5
        public ActionResult Delete(uint id)
        {
            var itemCardapio = itemCardapioService.Get(id);
            if (itemCardapio == null || !_usuarioAtual.PodeAcessar(itemCardapio.IdRestaurante))
                return NotFound();
            var itemCardapioModel = ItemCardapioMapper.ToViewModel(itemCardapio);
            return View(itemCardapioModel);
        }

        // POST: ItemCardapioController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(uint id, ItemCardapioViewModel itemCardapioViewModel)
        {
            var itemCardapio = itemCardapioService.Get(id);
            if (itemCardapio is null || !_usuarioAtual.PodeAcessar(itemCardapio.IdRestaurante))
            {
                return NotFound();
            }

            itemCardapioService.Delete(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
