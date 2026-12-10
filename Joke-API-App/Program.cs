using System;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

class Progam
{
    static async Task Main()
    {
        Console.WriteLine("==================================================");
        Console.WriteLine("          RANDOM JOKE APP");
        Console.WriteLine("==================================================");
        Console.WriteLine();

        string apiUrl = "https://official-joke-api.appspot.com/random_joke";

        try
        {

            using HttpClient client = new HttpClient();

            Console.WriteLine("Connection to the API...");
            Console.WriteLine();

            string response =
                await client.GetStringAsync(apiUrl);

            Joke joke = JsonSerializer.Deserialize<Joke>(response);

            Console.WriteLine("Joke:");
            Console.WriteLine();

            Console.WriteLine(joke.setup);

            Console.WriteLine();

            Console.WriteLine("Answer:");
            Console.WriteLine(joke.punchline);

            Console.WriteLine();
            Console.WriteLine("--------------------------------------------------");
            Console.WriteLine($"Joke ID: {joke.id}");
            Console.WriteLine($"Joke Type: {joke.type}");
            Console.WriteLine("--------------------------------------------------");

        }

        catch (Exception ex)
        {
            Console.WriteLine("An errr occurred while fetching the data.");
            Console.WriteLine();
            Console.WriteLine(ex.Message);
        }

        Console.WriteLine();
        Console.WriteLine("Press any key to exit...");
        Console.ReadKey();
    }
}

    class Joke
    {
      
        public string type { get; set; } = "";
        public string setup { get; set; } = "";
        public string punchline { get; set; } = "";
        public int id { get; set; }
    }

    