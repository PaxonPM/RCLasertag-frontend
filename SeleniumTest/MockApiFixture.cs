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

        /// <summary>Password for spillere oprettet uden et (seeds og CreatePlayer).</summary>
        public const string DefaultPassword = "torque123";

        private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

        private readonly HttpListener _listener = new();
        private readonly object _lock = new();
        private readonly List<MockPlayer> _players =
        [
            new("frederik", "Inferno X", 14, 6, 212) { Password = DefaultPassword },
            new("dustqueen", "Dust Devil", 8, 9, 131) { Password = DefaultPassword }
        ];
        private readonly List<MockMatch> _matches = [];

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
            response.AddHeader("Access-Control-Allow-Headers", "Content-Type");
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
                else if (method == "PUT" && path.StartsWith("/api/players/") && path.EndsWith("/username"))
                {
                    var username = Uri.UnescapeDataString(path["/api/players/".Length..^"/username".Length]);
                    HandleChangeUsername(username, request, response);
                }
                else if (method == "PUT" && path.StartsWith("/api/players/") && path.EndsWith("/password"))
                {
                    var username = Uri.UnescapeDataString(path["/api/players/".Length..^"/password".Length]);
                    HandleChangePassword(username, request, response);
                }
                else if (method == "POST" && path == "/api/matches")
                {
                    HandleCreateMatch(request, response);
                }
                else if (method == "GET" && path.StartsWith("/api/matches/") && int.TryParse(path["/api/matches/".Length..], out var matchId))
                {
                    MockMatch? match;
                    lock (_lock) match = _matches.FirstOrDefault(m => m.Id == matchId);

                    if (match == null) response.StatusCode = 404;
                    else lock (_lock) WriteJson(response, 200, match.ToDto());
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

            if (string.IsNullOrEmpty(body.Password) || body.Password.Length < 6)
            {
                WriteValidationError(response, "Password", "Password skal være mindst 6 tegn");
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

                player = new MockPlayer(body.Username, body.TruckName, 0, 0, 0) { Password = body.Password };
                _players.Add(player);
            }

            WriteJson(response, 201, player.ToProfile());
        }

        private void HandleChangeUsername(string username, HttpListenerRequest request, HttpListenerResponse response)
        {
            var body = ReadBody<ChangeUsernameRequest>(request);
            var newUsername = body?.NewUsername ?? "";

            if (!System.Text.RegularExpressions.Regex.IsMatch(newUsername, "^[a-zA-Z0-9_-]{3,20}$"))
            {
                WriteValidationError(response, "NewUsername", "Brugernavn skal være 3-20 tegn og må kun indeholde bogstaver, tal, _ og -");
                return;
            }

            lock (_lock)
            {
                var player = FindPlayer(username);
                if (player == null) { response.StatusCode = 404; return; }

                if (player.Password != body!.CurrentPassword)
                {
                    WriteText(response, 401, "Forkert password");
                    return;
                }

                var existing = FindPlayer(newUsername);
                if (existing != null && existing != player)
                {
                    WriteText(response, 409, "Brugernavnet er allerede taget");
                    return;
                }

                player.Username = newUsername;
                WriteJson(response, 200, player.ToProfile());
            }
        }

        private void HandleChangePassword(string username, HttpListenerRequest request, HttpListenerResponse response)
        {
            var body = ReadBody<ChangePasswordRequest>(request);

            if (body == null || string.IsNullOrEmpty(body.NewPassword) || body.NewPassword.Length < 6)
            {
                WriteValidationError(response, "NewPassword", "Password skal være mindst 6 tegn");
                return;
            }

            lock (_lock)
            {
                var player = FindPlayer(username);
                if (player == null) { response.StatusCode = 404; return; }

                if (player.Password != body.CurrentPassword)
                {
                    WriteText(response, 401, "Forkert password");
                    return;
                }

                if (body.NewPassword == body.CurrentPassword)
                {
                    WriteText(response, 400, "Det nye password skal være forskelligt fra det nuværende");
                    return;
                }

                player.Password = body.NewPassword;
                response.StatusCode = 204;
            }
        }

        /// <summary>Opretter en spiller direkte i mock-API'en, så en test kan ændre den uden at påvirke andre tests.</summary>
        public void CreatePlayer(string username, string password = DefaultPassword)
        {
            lock (_lock) _players.Add(new MockPlayer(username, "Sand Viper", 0, 0, 0) { Password = password });
        }

        private static T? ReadBody<T>(HttpListenerRequest request)
        {
            using var reader = new StreamReader(request.InputStream, Encoding.UTF8);
            return JsonSerializer.Deserialize<T>(reader.ReadToEnd(), JsonOptions);
        }

        // Samme format som [ApiController]-validering i den rigtige API
        private static void WriteValidationError(HttpListenerResponse response, string field, string message) =>
            WriteJson(response, 400, new { errors = new Dictionary<string, string[]> { [field] = [message] } });

        private void HandleCreateMatch(HttpListenerRequest request, HttpListenerResponse response)
        {
            using var reader = new StreamReader(request.InputStream, Encoding.UTF8);
            var body = JsonSerializer.Deserialize<CreateMatchRequest>(reader.ReadToEnd(), JsonOptions);

            lock (_lock)
            {
                var inviter = FindPlayer(body?.InviterUsername?.Trim() ?? "");
                if (inviter == null)
                {
                    WriteText(response, 404, $"Spilleren \"{body?.InviterUsername?.Trim()}\" findes ikke");
                    return;
                }

                var opponent = FindPlayer(body?.OpponentUsername?.Trim() ?? "");
                if (opponent == null)
                {
                    WriteText(response, 404, $"Spilleren \"{body?.OpponentUsername?.Trim()}\" findes ikke");
                    return;
                }

                if (inviter == opponent)
                {
                    WriteText(response, 400, "Du kan ikke spille mod dig selv");
                    return;
                }

                var match = new MockMatch(_matches.Count + 1, inviter, opponent);
                _matches.Add(match);
                WriteJson(response, 201, match.ToDto());
            }
        }

        /// <summary>
        /// Simulerer at Pi 1 har sendt en ny tilstand for den nyeste kamp.
        /// Status: Waiting / Countdown / Playing / Finished.
        /// </summary>
        public void SimulatePiState(string status, int hp1, int hp2, string? winner = null)
        {
            lock (_lock)
            {
                var match = _matches.Last();
                match.Status = status;
                match.Hp1 = hp1;
                match.Hp2 = hp2;
                match.Winner = winner;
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

        private record RegisterRequest(string Username, string Email, string? Password, string TruckName);

        private record ChangeUsernameRequest(string? NewUsername, string? CurrentPassword);

        private record ChangePasswordRequest(string? CurrentPassword, string? NewPassword);

        private record CreateMatchRequest(string? InviterUsername, string? OpponentUsername);

        private class MockMatch(int id, MockPlayer player1, MockPlayer player2)
        {
            public int Id { get; } = id;
            public string Status { get; set; } = "Waiting";
            public int Hp1 { get; set; } = 10;
            public int Hp2 { get; set; } = 10;
            public string? Winner { get; set; }

            public object ToDto() => new
            {
                Id,
                Status,
                MaxHp = 10,
                Player1 = new { player1.Username, player1.TruckName, Hp = Hp1 },
                Player2 = new { player2.Username, player2.TruckName, Hp = Hp2 },
                Winner,
                CreatedAt = new DateTime(2026, 11, 30)
            };
        }

        private class MockPlayer(string username, string truckName, int wins, int losses, int hitsLanded)
        {
            public string Username { get; set; } = username;
            public string TruckName { get; } = truckName;
            public int Wins { get; } = wins;
            public int Losses { get; } = losses;
            public int HitsLanded { get; } = hitsLanded;
            public string Password { get; set; } = "";

            public object ToProfile()
            {
                var matches = Wins + Losses;
                return new
                {
                    Username,
                    TruckName,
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
