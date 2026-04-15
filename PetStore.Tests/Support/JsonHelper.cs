using System.Text.Json;
using TestFramework.PetStore.Models;

namespace PetStore.Tests.Support
{
    public static class JsonHelper
    {
        private static readonly JsonSerializerOptions Options = new()
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };

        public static Pet? DeserializePet(string json) =>
            JsonSerializer.Deserialize<Pet>(json, Options);

        public static List<Pet>? DeserializePetList(string json) =>
            JsonSerializer.Deserialize<List<Pet>>(json, Options);
    }
}