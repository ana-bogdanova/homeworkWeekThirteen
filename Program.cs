using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

namespace ConsoleApp
{
    public enum Gender
    {
        Male,
        Female
    }

    class Program
    {
        static async Task Main(string[] args)
        {
            using (HttpClient client = new HttpClient())
            {
                try
                {
                    string url = "https://pokeapi.co/api/v2/pokemon";
                    HttpResponseMessage response = await client.GetAsync(url);
                    response.EnsureSuccessStatusCode();

                    string responseBody = await response.Content.ReadAsStringAsync();
                    var data = JsonSerializer.Deserialize<PokemonResponse>(responseBody);

                    // Pokemom genders are not accruate, I randomly assign them here

                    Random rnd = new Random();

                    foreach (var pokemon in data.results)
                    {
                        pokemon.Gender = (Gender)rnd.Next(0, 2);
                        Console.WriteLine($"Pokemon: {pokemon.name}, Gender: {pokemon.Gender}, Added: {pokemon.AddedDate}");
                    }
                }
                catch (HttpRequestException e)
                {
                    Console.WriteLine($"Request error: {e.Message}");
                }
            }
        }
    }

    public class PokemonResponse
    {
        public List<Pokemon> results { get; set; }
    }

    public class Pokemon
    {
        public string name { get; set; }
        public Gender Gender { get; set; }
        public DateTime AddedDate { get; set; } = DateTime.Now;
        public string url { get; set; }
    }
}