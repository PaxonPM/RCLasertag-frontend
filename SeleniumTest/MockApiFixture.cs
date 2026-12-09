using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;

namespace SeleniumTest
{
    /// <summary>
    /// Lille fake-API der kører inde i testprocessen, så Selenium-testene
    /// ikke afhænger af at RCLasertag-api kører. Svarer ligesom den rigtige API.
    /// </summary>
    public class MockApiFixture : IDisposable
    {
        public static readonly string[] Trucks = ["Inferno X", "Dust Devil", "Iron Hammer", "Sand Viper"];

        // Erstatter API Ninjas i testene (US14)
        public static readonly string[] Jokes =
        [
            "Why did the monster truck go to therapy? It had too many issues with traction.",
            "My RC truck and I have a lot in common. We both run out of battery around 3 PM.",
            "What do you call a laser that never misses? A pilot with good aim."
        ];

        // Samme 8 ikoner som Player.AvailableAvatars i den rigtige API
        public static readonly string[] Avatars = ["flame", "bolt", "skull", "crown", "wrench", "target", "tire", "cactus"];

        // Samme som seed-spillerne i den rigtige API
        public const string SeedPassword = "torque123";

        private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

        private readonly HttpListener _listener = new();
        private readonly object _lock = new();
        private readonly List<MockPlayer> _players =
        [
            new("dustqueen", "dustqueen@torquewars.dk", SeedPassword, "Dust Devil", 8, 9, 131, "cactus"),
            new("frederik", "frederik@torquewars.dk", SeedPassword, "Inferno X", 14, 6, 212, "bolt")
        ];

        // Aktive logins: token -> brugernavn (ligesom SessionStore i den rigtige API)
        private readonly Dictionary<string, string> _tokens = new();
        

        /// <summary>Fx http://localhost:51234/api</summary>
        public string BaseUrl { get; }

        public MockApiFixture()
        {
            var port = GetFreePort();
            _listener.Prefixes.Add($"http://localhost:{port}/");
            _listener.Start();
            BaseUrl = $"http://localhost:{port}/api";

            _ = Task.Run(ListenLoop);
        }

        private static int GetFreePort()
        {
            var tcp = new TcpListener(IPAddress.Loopback, 0);
            tcp.Start();
            var port = ((IPEndPoint)tcp.LocalEndpoint).Port;
            tcp.Stop();
            return port;
        }

        private async Task ListenLoop()
        {
            while (_listener.IsListening)
            {
                HttpListenerContext context;
                try
                {
                    context = await _listener.GetContextAsync();
                }
                catch
                {
                    return; // listener er stoppet
                }

                _ = Task.Run(() => Handle(context));
            }
        }

        private void Handle(HttpListenerContext context)
        {
            var request = context.Request;
            var response = context.Response;

            // CORS - frontenden kører på en anden port
            response.AddHeader("Access-Control-Allow-Origin", "*");
            response.AddHeader("Access-Control-Allow-Headers", "Content-Type, Authorization");
            response.AddHeader("Access-Control-Allow-Methods", "GET, POST, PUT, OPTIONS");

            try
            {
                var path = request.Url!.AbsolutePath.TrimEnd('/');
                var method = request.HttpMethod;

                if (method == "OPTIONS")
                {
                    response.StatusCode = 204;
                }
                else if (method == "GET" && path == "/api/trucks")
                {
                    WriteJson(response, 200, Trucks);
                }
                else if (method == "GET" && path == "/api/avatars")
                {
                    WriteJson(response, 200, Avatars);
                }
                else if (method == "PUT" && path.StartsWith("/api/players/") && path.EndsWith("/avatar"))
                {
                    HandleSetAvatar(request, response, path);
                }
                else if (method == "GET" && path == "/api/jokes")
                {
                    WriteJson(response, 200, new { Joke = Jokes[Random.Shared.Next(Jokes.Length)] });
                }
                else if (method == "GET" && path == "/api/leaderboard")
                {
                    lock (_lock)
                    {
                        var leaderboard = _players.OrderByDescending(p => p.Wins)
                            .ThenBy(p => p.Losses)
                            .Select(p => p.ToProfile())
                            .ToList();
                        WriteJson(response, 200, leaderboard);
                    }
                }
                else if (method == "GET" && path == "/api/players")
                {
                    lock (_lock) WriteJson(response, 200, _players.Select(p => p.ToProfile()).ToList());
                }
                else if (method == "GET" && path.StartsWith("/api/players/"))
                {
                    var username = Uri.UnescapeDataString(path["/api/players/".Length..]);
                    MockPlayer? player;
                    lock (_lock) player = FindPlayer(username);

                    if (player == null) response.StatusCode = 404;
                    else WriteJson(response, 200, player.ToProfile());
                }
                else if (method == "POST" && path == "/api/players")
                {
                    HandleRegister(request, response);
                }
                else if (method == "POST" && path == "/api/auth/login")
                {
                    HandleLogin(request, response);
                }
                else if (method == "POST" && path == "/api/auth/logout")
                {
                    response.StatusCode = 204;
                }
                else
                {
                    response.StatusCode = 404;
                }
            }
            finally
            {
                response.Close();
            }
        }

        private void HandleRegister(HttpListenerRequest request, HttpListenerResponse response)
        {
            using var reader = new StreamReader(request.InputStream, Encoding.UTF8);
            var body = JsonSerializer.Deserialize<RegisterRequest>(reader.ReadToEnd(), JsonOptions);

            // Samme format som [ApiController]-validering i den rigtige API
            if (body == null || body.Username.Length < 3 || body.Username.Length > 20)
            {
                WriteJson(response, 400, new
                {
                    errors = new Dictionary<string, string[]>
                    {
                        ["Username"] = ["Brugernavn skal være 3-20 tegn og må kun indeholde bogstaver, tal, _ og -"]
                    }
                });
                return;
            }

            if (body.Password == null || body.Password.Length < 6)
            {
                WriteJson(response, 400, new
                {
                    errors = new Dictionary<string, string[]>
                    {
                        ["Password"] = ["Adgangskoden skal være mindst 6 tegn"]
                    }
                });
                return;
            }

            MockPlayer player;
            lock (_lock)
            {
                if (FindPlayer(body.Username) != null)
                {
                    WriteText(response, 409, "Brugernavnet er allerede taget");
                    return;
                }

                                if (body.Avatar != null && !Avatars.Contains(body.Avatar))
                {
                    WriteText(response, 400, "Ukendt ikon");
                    return;
                }

                player = new MockPlayer(body.Username, body.Email, body.Password, body.TruckName, 0, 0, 0,
                    body.Avatar ?? Avatars[0]);
                _players.Add(player);
            }

            WriteJson(response, 201, player.ToProfile());
        }

        private void HandleLogin(HttpListenerRequest request, HttpListenerResponse response)
        {
            using var reader = new StreamReader(request.InputStream, Encoding.UTF8);
            var body = JsonSerializer.Deserialize<LoginRequest>(reader.ReadToEnd(), JsonOptions);

            MockPlayer? player;
            lock (_lock) player = body == null ? null : FindPlayer(body.Username);

            if (player == null || player.Password != body!.Password)
            {
                WriteText(response, 401, "Forkert brugernavn eller adgangskode");
                return;
            }

                       var token = Guid.NewGuid().ToString("N");
            lock (_lock) _tokens[token] = player.Username;

            WriteJson(response, 200, new
            {
                Token = token,
                player.Username,
                player.Email
            });
        }

        // Samme regler som PUT api/players/{username}/avatar i den rigtige API:
        // 401 uden login, 403 på andres profil, 400 for et ikon uden for de 8
        private void HandleSetAvatar(HttpListenerRequest request, HttpListenerResponse response, string path)
        {
            using var reader = new StreamReader(request.InputStream, Encoding.UTF8);
            var body = JsonSerializer.Deserialize<SetAvatarRequest>(reader.ReadToEnd(), JsonOptions);

            var header = request.Headers["Authorization"] ?? "";
            var token = header.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase) ? header["Bearer ".Length..].Trim() : "";

            var username = Uri.UnescapeDataString(path["/api/players/".Length..^"/avatar".Length]);

            lock (_lock)
            {
                if (!_tokens.TryGetValue(token, out var loggedInAs))
                {
                    WriteText(response, 401, "Du skal være logget ind");
                    return;
                }

                if (!loggedInAs.Equals(username, StringComparison.OrdinalIgnoreCase))
                {
                    WriteText(response, 403, "Du kan kun ændre dit eget ikon");
                    return;
                }

                if (body?.Avatar == null || !Avatars.Contains(body.Avatar))
                {
                    WriteText(response, 400, "Ukendt ikon");
                    return;
                }

                var index = _players.FindIndex(p => p.Username.Equals(loggedInAs, StringComparison.OrdinalIgnoreCase));
                _players[index] = _players[index] with { Avatar = body.Avatar };
                WriteJson(response, 200, _players[index].ToProfile());
            }
        }

        private MockPlayer? FindPlayer(string username) =>
            _players.FirstOrDefault(p => p.Username.Equals(username, StringComparison.OrdinalIgnoreCase));

        private static void WriteJson(HttpListenerResponse response, int status, object data)
        {
            var bytes = JsonSerializer.SerializeToUtf8Bytes(data, JsonOptions);
            response.StatusCode = status;
            response.ContentType = "application/json; charset=utf-8";
            response.OutputStream.Write(bytes);
        }

        private static void WriteText(HttpListenerResponse response, int status, string text)
        {
            var bytes = Encoding.UTF8.GetBytes(text);
            response.StatusCode = status;
            response.ContentType = "text/plain; charset=utf-8";
            response.OutputStream.Write(bytes);
        }

        public void Dispose()
        {
            _listener.Stop();
            _listener.Close();
        }

        private record RegisterRequest(string Username, string Email, string? Password, string TruckName, string? Avatar);

        private record SetAvatarRequest(string? Avatar);
        private record LoginRequest(string Username, string Password);

        private record MockPlayer(string Username, string Email, string Password, string TruckName, int Wins, int Losses, int HitsLanded, string Avatar)
        {
            public object ToProfile()
            {
                var matches = Wins + Losses;
                return new
                {
                    Username,
                    TruckName,
                    Avatar,
                    CreatedAt = new DateTime(2026, 9, 1),
                    Wins,
                    Losses,
                    HitsLanded,
                    MatchesPlayed = matches,
                    WinRate = matches == 0 ? 0 : (double)Wins / matches * 100,
                    Score = Wins * 100 + HitsLanded * 2
                };
            }
        }
    }

    // Alle testklasser deler samme mock-API og kører én ad gangen
    [CollectionDefinition("Frontend")]
    public class FrontendCollection : ICollectionFixture<MockApiFixture>
    {
    }
}
