using System.Collections.Generic;

namespace PokeMVC.Models
{
    public class PokeListViewModel
    {
        public List<PokemonListItem> Pokemons { get; set; }
        public int TotalCount { get; set; }
        public int Page { get; set; }
        public int PageSize { get; set; }
    }
}
