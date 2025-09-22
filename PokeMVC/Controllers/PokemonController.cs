using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using PokeMVC.Models;
using PokeMVC.Services;
using System.Collections.Generic;

namespace PokeMVC.Controllers
{
    public class PokemonController : Controller
    {
        private readonly IPokemonService _service;

        public PokemonController(IPokemonService service)
        {
            _service = service;
        }

        // /Pokemon?page=1&pageSize=20
        public async Task<IActionResult> Index(int page = 1, int pageSize = 20, string q = null)
        {
            if (page < 1) page = 1;
            var offset = (page - 1) * pageSize;

            var list = await _service.GetPokemonListAsync(pageSize, offset);

            var items = new List<PokemonListItem>();
            foreach (var r in list.Results)
            {
                var id = _service.GetIdFromUrl(r.Url);
                items.Add(new PokemonListItem
                {
                    Id = id,
                    Name = r.Name,
                    ImageUrl = _service.GetArtworkUrl(id) ?? $"https://raw.githubusercontent.com/PokeAPI/sprites/master/sprites/pokemon/{id}.png"
                });
            }

            if (!string.IsNullOrWhiteSpace(q))
            {
                items = items.Where(i => i.Name.Contains(q.Trim(), System.StringComparison.OrdinalIgnoreCase)).ToList();
            }

            var vm = new PokeListViewModel
            {
                Pokemons = items,
                Page = page,
                PageSize = pageSize,
                TotalCount = list.Count
            };

            return View(vm);
        }

        // /Pokemon/Details/{name}
        public async Task<IActionResult> Details(string name)
        {
            if (string.IsNullOrWhiteSpace(name)) return NotFound();
            var detail = await _service.GetPokemonAsync(name);
            if (detail == null) return NotFound();

            return View(detail);
        }
    }
}
