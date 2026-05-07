using System.Net.Http;
using System.IO;
using System.Text.Json;
using System.Text;
namespace KoboldContextManager
{
    internal class Program
    {
        async static Task Main(string[] args)
        {
            Program P = new();
            HttpClient client = new HttpClient();
            UserInfo U = new();
            Generation? g = new();
            string HordeSetup = File.ReadAllText("Setup.txt");
            string[] HordeSetupArray = LineSplitter(HordeSetup);
            U.HordeKey = GetContent(HordeSetupArray[0]);
            client.DefaultRequestHeaders.Add("apikey",U.HordeKey);
            client.DefaultRequestHeaders.Add("Client-Agent", "PlaceholderC#RestClientName:1.0:Anonymous");
            Console.WriteLine("Accepting inputs");
            Console.WriteLine();
            ConsoleKeyInfo j = Console.ReadKey();
            while (j.Key != ConsoleKey.Q)
            {
                Console.WriteLine();
                if (j.Key == ConsoleKey.G)
                {
                    await Generate(client, g);
                    Console.WriteLine("Done...");
                }
                if (j.Key == ConsoleKey.U)
                {
                    g = UpdateGenerations(); //update generations based on a file
                    Console.WriteLine("Done...");
                }
                if (j.Key == ConsoleKey.D)
                {
                    DumpGenerations(g); //dump generations to generations.txt in Json format.
                    Console.WriteLine("Done...");
                }
                if (j.Key == ConsoleKey.M) //Simplify this into it's own method later.
                {
                    string models = await GetModels();
                    JsonSerializerOptions W = new JsonSerializerOptions { WriteIndented = true };
                    models = JsonSerializer.Serialize(JsonSerializer.Deserialize<JsonElement>(models), W);
                    File.WriteAllText("models.txt", models);
                    Console.WriteLine("Done...");
                }

                Console.WriteLine();
                Console.WriteLine("Accepting inputs");
                Console.WriteLine();
                j = Console.ReadKey();
            }
            return;
        }
        
        public class UserInfo
        {
            public string HordeKey = "0000000000"; //default key
        }
        public class SmallGeneration
        {

        }
        public class Generation
        {
            public string prompt = "";
            public Parameters parameters = new();
            public bool trusted_workers = false;
            public bool validated_backends = true;
            public bool slow_workers = true;
            public string[] workers = { };
            public bool worker_blacklist = false;
            public string[] models = { };
            public bool dry_run = false;
            public bool disable_batching = false;
            public bool allow_downgrade = false;
            public bool extra_slow_workers = false;
        }
        public class Parameters //All the parameters for this stuff
        {
            public bool frmtadsnsp = false;
            public bool frmtrmblln = false;
            public bool frmtrspch = false;
            public bool frmttriminc = false;
            public double rep_pen = 1.05;
            public double rep_pen_range = 360;
            public double rep_pen_slop = 0.7;
            public bool singleline = false;
            public double temperature = 0.75;
            public double tfs = 1;
            public double top_a = 0;
            public double top_k = 100;
            public double top_p = 0.92;
            public double typical = 1;
            public int[] sampler_order = [6,0,1,3,4,2,5];
            public bool use_default_badwordsid = true;
            public string[] stop_sequence = { };
            public double min_p = 0;
            public double smoothing_factor = 0;
            public double dynatemp_range = 0;
            public double dynatemp_exponent = 1;
            public double n = 1;
            public int max_context_length = 2000; //We're handling it on our own side of things
            public int max_length = 100; //I assume this is output length
        }

        public class GenQueueMessage //queue return type
        {
            public string id = "";
            public double kudos;
            public string? message = "";
        } 
        public class StatusRequest
        {
            public double finished;
            public double processing;
            public double restarted;
            public double waiting;
            public bool done;
            public bool faulted;
            public double wait_time;
            public double queue_position;
            public double kudos;
            public bool is_possible;
            public List<g> generations = new();
            public class g
            {
                public string worker_id;
                public string worker_name;
                public string model;
                public string state;
                public string text;
                public double seed;
                public string[] gen_metadata = { };
                public class m
                {
                    public string type;
                    public string value;
                }
            }
        }
        public static void DumpGenerations(Generation G)
        {
            string f = JsonSerializer.Serialize(G, new JsonSerializerOptions { WriteIndented = true, IncludeFields = true });
            string replacethis = "parameters";
            int i = f.IndexOf(replacethis);
            f = f.Remove(i, replacethis.Length); //index is inclusive, so length would be 1 too far //proven false
            f = f.Insert(i, "params"); //this is used in C#, so I can't name my thing this
            File.WriteAllText("generations.txt", f);
        }
        public static Generation? UpdateGenerations()
        {
            string k = File.ReadAllText("generations.txt");
            string replacethis = "params";
            int i = k.IndexOf(replacethis);
            k = k.Remove(i, replacethis.Length); //index is inclusive, so length would be 1 too far //proven false
            k = k.Insert(i, "parameters"); //putting it back to as it was
            Generation? G = JsonSerializer.Deserialize<Generation>(k, new JsonSerializerOptions { IncludeFields = true }); //It isn't updating
            return G;
        }

        public async static Task Generate(HttpClient client, Generation g)
        {
            JsonSerializerOptions W = new JsonSerializerOptions { WriteIndented = true, IncludeFields = true };
            g.prompt = File.ReadAllText("prompt.txt");
            string payload = JsonSerializer.Serialize(g, W);
            //replace parameters with params
            string replacethis = "parameters";
            int i = payload.IndexOf(replacethis);
            payload = payload.Remove(i, replacethis.Length); //index is inclusive, so length would be 1 too far
            payload = payload.Insert(i, "params"); //params is used in C#, so I can't use it, lol.
            File.WriteAllText("payload.txt", payload);
            StatusRequest? r = new();
            (string Output, r) = await HordeGenerate(payload, client);
            if (r == null)
            {
                Console.WriteLine("Something fricked up");
            }
            else
            {
                File.WriteAllText("status.txt", Output);
                File.AppendAllText("output.txt", r.generations[0].text);
                Console.WriteLine("Done...");
            }
        }


        public static string[] LineSplitter(string k)
        {
            string[] s = k.Split(","); //line break
            return s;
        }
        public static string GetContent(string g)
        {
            ReadOnlySpan<char> ContentSpan = g.AsSpan();
            int[] ContentSeperator = { ContentSpan.IndexOf('\''), ContentSpan.LastIndexOf('\'') }; //Seperates not content from content
            string s = ContentSpan.Slice(ContentSeperator[0]+1, ContentSeperator[1] - (ContentSeperator[0]+1)).ToString();
            return s;
        }
        async public static Task<(string, StatusRequest?)> HordeGenerate(string Prompt, HttpClient client)
        {
            HttpContent p = new StringContent(Prompt, Encoding.UTF8, "application/json");
            HttpResponseMessage response = await client.PostAsync("https://stablehorde.net/api/v2/generate/text/async", p);
            if ((int)response.StatusCode == 400)
            {
                string? s = await response.Content.ReadAsStringAsync();
                Console.WriteLine("Content: "+s);
                return ("Error Code 400", null);
            }
            else if (((int)response.StatusCode) != 202)
            {
                Console.WriteLine("Status Code: " + (int)response.StatusCode);
                Console.WriteLine();
                Console.WriteLine("Content: "+await response.Content.ReadAsStringAsync());
                return ("Something fricked up", null);
            }

            string stringresponse = "";
            stringresponse += await response.Content.ReadAsStringAsync(); //Prompt output
            Console.WriteLine("strresp: " + stringresponse);
            GenQueueMessage JsonResponse = JsonSerializer.Deserialize<GenQueueMessage>(stringresponse, new JsonSerializerOptions { IncludeFields = true});
            Console.WriteLine("id: "+JsonResponse.id);
            string statusURL = "https://stablehorde.net/api/v2/generate/text/status/"+JsonResponse.id;
            bool isDone = false;
            string Output = "";
            StatusRequest R = new();
            while (isDone == false)
            {
                HttpResponseMessage h = await client.GetAsync(statusURL);
                HttpContent b = h.Content;
                Output = await b.ReadAsStringAsync();

                StatusRequest? RequestStatus = new();
                RequestStatus = JsonSerializer.Deserialize<StatusRequest>(Output, new JsonSerializerOptions { IncludeFields = true });

                if (RequestStatus == null | RequestStatus.done == true | RequestStatus.faulted == true)
                {
                    isDone = true;
                    Console.WriteLine("Output: " + RequestStatus.generations[0].text);
                    R = RequestStatus;
                }
                await Task.Delay(3000);
            }
            Output = JsonSerializer.Serialize(R, new JsonSerializerOptions { WriteIndented = true, IncludeFields = true });
            Console.WriteLine("FullOutput: " + Output);
            return (Output, R);
        }
        async public static Task<string> HordeGetCommunicationHandler(string Prompt, int k, HttpClient client)
        {
            string a = "";
            string responseBody = "";
            switch (k)
            {
                default:
                    return ("Error Log. Option "+k+" not found.");
                case 0:
                    a = "https://stablehorde.net/api/v2/status/models"; //Gets the models
                    break;

            }
            responseBody = await client.GetStringAsync(a);          
            return responseBody;
        }
        async public static Task<string> GetModels()
        {
            using var client = new HttpClient();
            string responseBody = await client.GetStringAsync("https://stablehorde.net/api/v2/status/models?type=text"); //note the query in the URL;
            return responseBody;
        }
        public static string LineFormat(string S)
        {
            string K = S;
            for (int i = 0; i < S.Length; i++)
            {
                if ('[' == S[i])
                {
                    K = K.Insert(i+1, "\n");
                    i += 2;
                }
            }
            return K;
        }
    }
}
