using System.Net;

namespace PollyRequest;

public static class Request
{
// using (HttpClient client = new HttpClient())
// {
//     client.BaseAddress = new Uri("http://localhost:5062");

    public static async Task RequestEndpoint(string action, int count)
    {
        for(int i = 0; i < count; i++)
        {
            using (HttpClient client = new HttpClient())
            {
                client.BaseAddress = new Uri($"http://localhost:5062/{action}?count={count}");
                var result = await client.GetAsync($"Test?count={i}");

                if(result.StatusCode == HttpStatusCode.OK)
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine($"Success: {await result.Content.ReadAsStringAsync()}");
                }
                // else
                // {
                //     Console.ForegroundColor = ConsoleColor.Yellow;
                //     Console.WriteLine($"#{i} Failed with code: {result.StatusCode}");
                // }
                
                Thread.Sleep(50);
                Console.ForegroundColor = ConsoleColor.White;
            }
        }
        
    }
}
