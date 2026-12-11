using System.ComponentModel.DataAnnotations;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace SeleniumTest
{
    // Fake-API så testene ikke kræver at RCLasertag-api kører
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

        // Samme som Player.ReservedUsernames i den rigtige API
        private static readonly string[] ReservedUsernames =
            ["register", "login", "leaderboard", "about", "home", "index", "api", "match"];

        private const string UsernameRule = "Brugernavn skal være 3-20 tegn og må kun indeholde bogstaver, tal, _ og -";

        // Samme som seed-spillerne i den rigtige API
        public const string SeedPassword = "torque123";

        public const string DefaultPassword = SeedPassword;

        private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

        private readonly HttpListener _listener = new();
        private readonly object _lock = new();
        private readonly List<MockPlayer> _players =
        [
            new("dustqueen", "dustqueen@torquewars.dk", SeedPassword, "Dust Devil", 8, 9, 131, "cactus"),
            new("frederik", "frederik@torquewars.dk", SeedPassword, "Inferno X", 14, 6, 212, "bolt")
        ];
        private readonly List<MockMatch> _matches = [];

        // Aktive logins: token -> brugernavn (ligesom SessionStore i den rigtige API)
        private readonly Dictionary<string, string> _tokens = new();
        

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
            response.AddHeader("Access-Control-Allow-Methods", "GET, POST, PUT, DELETE, OPTIONS");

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
                else if (method == "DELETE" && path.StartsWith("/api/players/"))
                {
                    HandleRemovePlayer(Uri.UnescapeDataString(path["/api/players/".Length..]), request, response);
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
                                else if (method == "DELETE" && path == "/api/leaderboard")
                {
                    HandleResetLeaderboard(request, response);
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
                else if (method == "POST" && path == "/api/auth/login")
                {
                    HandleLogin(request, response);
                }
                else if (method == "POST" && path == "/api/auth/logout")
                {
                    lock (_lock) _tokens.Remove(BearerToken(request));
                    response.StatusCode = 204;
                }
                else
                {
                    response.StatusCode = 404;
                }
            }
            catch (Exception e) when (e is not HttpListenerException)
            {
                // Ellers ligner en fejl i mocken et tomt 200-svar
                WriteText(response, 500, e.ToString());
            }
            finally
            {
                response.Close();
            }
        }

        private void HandleRegister(HttpListenerRequest request, HttpListenerResponse response)
        {
            var body = ReadBody<RegisterRequest>(request);
            var username = body?.Username ?? "";
            var email = body?.Email ?? "";
            var password = body?.Password ?? "";
            var truckName = body?.TruckName ?? "";

            if (!IsValidUsername(username))
            {
                WriteValidationError(response, "Username", UsernameRule);
                return;
            }

            if (!new EmailAddressAttribute().IsValid(email))
            {
                WriteValidationError(response, "Email", "Ugyldig email");
                return;
            }

            if (password.Length is < 6 or > 100)
            {
                WriteValidationError(response, "Password", "Password skal være mindst 6 tegn");
                return;
            }

            if (truckName == "")
            {
                WriteValidationError(response, "TruckName", "Vælg en truck");
                return;
            }

            if (IsReserved(username))
            {
                WriteText(response, 400, "Det brugernavn er reserveret");
                return;
            }

            if (!Trucks.Contains(truckName))
            {
                WriteText(response, 400, "Ukendt truck");
                return;
            }

            if (body!.Avatar != null && !Avatars.Contains(body.Avatar))
            {
                WriteText(response, 400, "Ukendt ikon");
                return;
            }

            MockPlayer player;
            lock (_lock)
            {
                if (FindPlayer(username) != null)
                {
                    WriteText(response, 409, "Brugernavnet er allerede taget");
                    return;
                }

                if (_players.Any(p => p.Email.Equals(email, StringComparison.OrdinalIgnoreCase)))
                {
                    WriteText(response, 409, "Der findes allerede en spiller med den email");
                    return;
                }

                player = new MockPlayer(username, email, password, truckName, 0, 0, 0, body.Avatar ?? Avatars[0]);
                _players.Add(player);
            }

            WriteJson(response, 201, player.ToProfile());
        }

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

                // Kun én aktiv kamp ad gangen
                foreach (var old in _matches.Where(m => m.IsActive))
                    old.Status = "Cancelled";

                var match = new MockMatch(_matches.Count + 1, inviter, opponent);
                _matches.Add(match);
                WriteJson(response, 201, match.ToDto());
            }
        }

        // Simulerer at Pi 1 sender en ny tilstand for den nyeste kamp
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
                player.Email,
                player.IsAdmin
            });
        }

        private void HandleSetAvatar(HttpListenerRequest request, HttpListenerResponse response, string path)
        {
            using var reader = new StreamReader(request.InputStream, Encoding.UTF8);
            var body = JsonSerializer.Deserialize<SetAvatarRequest>(reader.ReadToEnd(), JsonOptions);
            var token = BearerToken(request);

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

        private void HandleChangeUsername(string username, HttpListenerRequest request, HttpListenerResponse response)
        {
            var body = ReadBody<ChangeUsernameRequest>(request);
            var newUsername = body?.NewUsername ?? "";

            if (!IsValidUsername(newUsername))
            {
                WriteValidationError(response, "NewUsername", UsernameRule);
                return;
            }

            lock (_lock)
            {
                var index = _players.FindIndex(p => p.Username.Equals(username, StringComparison.OrdinalIgnoreCase));
                if (index == -1) { response.StatusCode = 404; return; }
                var player = _players[index];

                if (player.Password != body!.CurrentPassword)
                {
                    WriteText(response, 401, "Forkert password");
                    return;
                }

                if (IsReserved(newUsername))
                {
                    WriteText(response, 400, "Det brugernavn er reserveret");
                    return;
                }

                var existing = FindPlayer(newUsername);
                if (existing != null && existing != player)
                {
                    WriteText(response, 409, "Brugernavnet er allerede taget");
                    return;
                }

                _players[index] = player with { Username = newUsername };

                // Login-sessionen følger med navnet, så man stadig er logget ind som sig selv
                foreach (var token in _tokens.Where(t => t.Value.Equals(username, StringComparison.OrdinalIgnoreCase)).Select(t => t.Key).ToList())
                    _tokens[token] = newUsername;

                WriteJson(response, 200, _players[index].ToProfile());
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
                var index = _players.FindIndex(p => p.Username.Equals(username, StringComparison.OrdinalIgnoreCase));
                if (index == -1) { response.StatusCode = 404; return; }

                if (_players[index].Password != body.CurrentPassword)
                {
                    WriteText(response, 401, "Forkert password");
                    return;
                }

                if (body.NewPassword == body.CurrentPassword)
                {
                    WriteText(response, 400, "Det nye password skal være forskelligt fra det nuværende");
                    return;
                }

                _players[index] = _players[index] with { Password = body.NewPassword };
                RemoveTokens(username, exceptToken: BearerToken(request));
                response.StatusCode = 204;
            }
        }

        public void CreatePlayer(string username, string password = DefaultPassword)
        {
            lock (_lock)
                _players.Add(new MockPlayer(username, $"{username.ToLower()}@test.dk", password, "Sand Viper", 0, 0, 0, Avatars[0]));
        }

        /// <summary>Opretter en administrator direkte i mock-API'en (som RubberDuck i den rigtige API).</summary>
        public void CreateAdmin(string username, string password = DefaultPassword)
        {
            lock (_lock)
                _players.Add(new MockPlayer(username, $"{username.ToLower()}@test.dk", password, "Sand Viper", 0, 0, 0, Avatars[0]) { IsAdmin = true });
        }

        // Samme regler som DELETE api/players/{username} i den rigtige API:
        // 401 uden login, 403 hvis man ikke er administrator, 404 ukendt spiller,
        // 400 hvis målet er en administrator. Fjernede spillere mister også deres logins.
        private void HandleRemovePlayer(string username, HttpListenerRequest request, HttpListenerResponse response)
        {
            var token = BearerToken(request);

            lock (_lock)
            {
                if (!_tokens.TryGetValue(token, out var loggedInAs))
                {
                    WriteText(response, 401, "Du skal være logget ind");
                    return;
                }

                var caller = FindPlayer(loggedInAs);
                if (caller == null || !caller.IsAdmin)
                {
                    WriteText(response, 403, "Kun administratorer kan fjerne brugere");
                    return;
                }

                var target = FindPlayer(username);
                if (target == null)
                {
                    response.StatusCode = 404;
                    return;
                }

                if (target.IsAdmin)
                {
                    WriteText(response, 400, "En administrator kan ikke fjernes");
                    return;
                }

                _players.Remove(target);
                RemoveTokens(target.Username);

                response.StatusCode = 204;
            }
        }
                // Samme regler som DELETE api/leaderboard i den rigtige API: 401 uden login, 403 hvis man ikke er administrator
        private void HandleResetLeaderboard(HttpListenerRequest request, HttpListenerResponse response)
        {
            lock (_lock)
            {
                if (!_tokens.TryGetValue(BearerToken(request), out var loggedInAs))
                {
                    WriteText(response, 401, "Du skal være logget ind");
                    return;
                }

                var caller = FindPlayer(loggedInAs);
                if (caller == null || !caller.IsAdmin)
                {
                    WriteText(response, 403, "Kun administratorer kan nulstille ranglisten");
                    return;
                }

                for (var i = 0; i < _players.Count; i++)
                    _players[i] = _players[i] with { Wins = 0, Losses = 0, HitsLanded = 0 };

                response.StatusCode = 204;
            }
        }

        /// <summary>Gemmer spillernes point, så en test kan gendanne dem (mock-API'et deles mellem testene).</summary>
        public object Snapshot()
        {
            lock (_lock) return _players.ToList();
        }

        public void Restore(object snapshot)
        {
            lock (_lock)
            {
                _players.Clear();
                _players.AddRange((List<MockPlayer>)snapshot);
            }
        }

        /// <summary>Gør alle spillerens logins ugyldige, som når de udløber i den rigtige API.</summary>
        public void ExpireLogins(string username)
        {
            lock (_lock) RemoveTokens(username);
        }

        // Skal kaldes med _lock holdt
        private void RemoveTokens(string username, string? exceptToken = null)
        {
            foreach (var token in _tokens.Where(t => t.Key != exceptToken && t.Value.Equals(username, StringComparison.OrdinalIgnoreCase)).Select(t => t.Key).ToList())
                _tokens.Remove(token);
        }

        private static string BearerToken(HttpListenerRequest request)
        {
            var header = request.Headers["Authorization"] ?? "";
            return header.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase) ? header["Bearer ".Length..].Trim() : "";
        }

        private static bool IsValidUsername(string username) =>
            Regex.IsMatch(username, "^[a-zA-Z0-9_-]{3,20}$");

        private static bool IsReserved(string username) =>
            ReservedUsernames.Contains(username, StringComparer.OrdinalIgnoreCase);

        private static T? ReadBody<T>(HttpListenerRequest request)
        {
            using var reader = new StreamReader(request.InputStream, Encoding.UTF8);
            return JsonSerializer.Deserialize<T>(reader.ReadToEnd(), JsonOptions);
        }

        // Samme format som [ApiController]-validering i den rigtige API
        private static void WriteValidationError(HttpListenerResponse response, string field, string message) =>
            WriteJson(response, 400, new { errors = new Dictionary<string, string[]> { [field] = [message] } });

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

        private record RegisterRequest(string? Username, string? Email, string? Password, string? TruckName, string? Avatar);

        private record CreateMatchRequest(string? InviterUsername, string? OpponentUsername);

        private class MockMatch(int id, MockPlayer player1, MockPlayer player2)
        {
            public int Id { get; } = id;
            public string Status { get; set; } = "Waiting";
            public int Hp1 { get; set; } = 10;
            public int Hp2 { get; set; } = 10;
            public string? Winner { get; set; }

            public bool IsActive => Status is not ("Finished" or "Cancelled");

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

        private record SetAvatarRequest(string? Avatar);
        private record ChangeUsernameRequest(string? NewUsername, string? CurrentPassword);
        private record ChangePasswordRequest(string? CurrentPassword, string? NewPassword);
        private record LoginRequest(string Username, string Password);

        private record MockPlayer(string Username, string Email, string Password, string TruckName, int Wins, int Losses, int HitsLanded, string Avatar)
        {
            // Sættes kun af CreateAdmin - præcis som i den rigtige API, hvor klienten ikke kan gøre sig selv til admin
            public bool IsAdmin { get; init; }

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
