using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace PokeMVC.Models
{
    public class PokemonDetail
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; }

        [JsonPropertyName("height")]
        public int Height { get; set; }

        [JsonPropertyName("weight")]
        public int Weight { get; set; }

        [JsonPropertyName("sprites")]
        public Sprites Sprites { get; set; }

        [JsonPropertyName("types")]
        public List<TypeSlot> Types { get; set; }

        [JsonPropertyName("abilities")]
        public List<AbilitySlot> Abilities { get; set; }

        [JsonPropertyName("moves")]
        public List<MoveSlot> Moves { get; set; }
    }

    public class Sprites
    {
        [JsonPropertyName("front_default")]
        public string FrontDefault { get; set; }

        // Opcional: artwork
        [JsonPropertyName("other")]
        public OtherSprites Other { get; set; }
    }

    public class OtherSprites
    {
        [JsonPropertyName("official-artwork")]
        public OfficialArtwork OfficialArtwork { get; set; }
    }

    public class OfficialArtwork
    {
        [JsonPropertyName("front_default")]
        public string FrontDefault { get; set; }
    }

    public class TypeSlot
    {
        [JsonPropertyName("slot")]
        public int Slot { get; set; }

        [JsonPropertyName("type")]
        public NamedApiResource Type { get; set; }
    }

    public class AbilitySlot
    {
        [JsonPropertyName("is_hidden")]
        public bool IsHidden { get; set; }

        [JsonPropertyName("slot")]
        public int Slot { get; set; }

        [JsonPropertyName("ability")]
        public NamedApiResource Ability { get; set; }
    }

    public class MoveSlot
    {
        [JsonPropertyName("move")]
        public NamedApiResource Move { get; set; }
    }
}
