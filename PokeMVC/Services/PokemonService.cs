using System;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.Extensions.Caching.Memory;
using PokeMVC.Models;
using System.Collections.Generic;

namespace PokeMVC.Services
{
    public class PokemonService : IPokemonService
    {
        private readonly HttpClient _http;
        private readonly IMemoryCache _cache;
        private readonly JsonSerializerOptions _jsonOptions;

        public PokemonService(HttpClient http, IMemoryCache cache)
        {
            _http = http;
            _cache = cache;
            _jsonOptions = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };
        }

        public async Task<PokeListResponse> GetPokemonListAsync(int limit = 20, int offset = 0)
        {
            string cacheKey = $"list_{limit}_{offset}";
            if (_cache.TryGetValue(cacheKey, out PokeListResponse cached))
                return cached;

            var resp = await _http.GetAsync($"pokemon?limit={limit}&offset={offset}");
            resp.EnsureSuccessStatusCode();

            using var stream = await resp.Content.ReadAsStreamAsync();
            var list = await JsonSerializer.DeserializeAsync<PokeListResponse>(stream, _jsonOptions);

            // set cache 30 min
            _cache.Set(cacheKey, list, TimeSpan.FromMinutes(30));
            return list;
        }

        public async Task<PokemonDetail> GetPokemonAsync(string nameOrId)
        {
            string key = $"pokemon_{nameOrId.ToString().ToLowerInvariant()}";
            if (_cache.TryGetValue(key, out PokemonDetail cached))
                return cached;

            var resp = await _http.GetAsync($"pokemon/{nameOrId.ToString().ToLowerInvariant()}");
            if (!resp.IsSuccessStatusCode)
            {
                if (resp.StatusCode == System.Net.HttpStatusCode.NotFound) return null;
                resp.EnsureSuccessStatusCode();
            }

            using var stream = await resp.Content.ReadAsStreamAsync();
            var detail = await JsonSerializer.DeserializeAsync<PokemonDetail>(stream, _jsonOptions);

            _cache.Set(key, detail, TimeSpan.FromHours(1));
            return detail;
        }

        public int GetIdFromUrl(string url)
        {
            if (string.IsNullOrEmpty(url)) return 0;
            var trimmed = url.TrimEnd('/');
            var parts = trimmed.Split('/');
            if (int.TryParse(parts.Last(), out var id)) return id;
            return 0;
        }

        public string GetArtworkUrl(int id)
        {
            if (id <= 0) return null;
            // Official artwork (high-quality)
            return $"https://raw.githubusercontent.com/PokeAPI/sprites/master/sprites/pokemon/other/official-artwork/{id}.png";
        }
    }
}
