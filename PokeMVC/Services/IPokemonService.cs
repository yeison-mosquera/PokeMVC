using System.Threading.Tasks;
using PokeMVC.Models;

namespace PokeMVC.Services
{
    public interface IPokemonService
    {
        Task<PokeListResponse> GetPokemonListAsync(int limit = 20, int offset = 0);
        Task<PokemonDetail> GetPokemonAsync(string nameOrId);
        int GetIdFromUrl(string url);
        string GetArtworkUrl(int id);
    }
}
