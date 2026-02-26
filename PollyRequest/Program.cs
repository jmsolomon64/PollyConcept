
using Newtonsoft.Json;
using PollyRequest;
using System.Net;


using (HttpClient client = new HttpClient())
{
    client.BaseAddress = new Uri("http://localhost:5062");

    for(int i = 0; i < 100; i++)
    {
        Console.WriteLine("Calling endpoint...");
        var result = await client.GetAsync($"Test?count={i}");
        if(result.StatusCode == HttpStatusCode.OK)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"Success: {await result.Content.ReadAsStringAsync()}");
        }
        else
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"#{i} Failed with code: {result.StatusCode}");
        }
        
        Thread.Sleep(50);
        Console.ForegroundColor = ConsoleColor.White;
    }
    
}

