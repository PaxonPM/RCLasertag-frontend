using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace SeleniumTest
{
    [Collection("Frontend")]
    public class MatchPageTests : FrontendTestBase
    {
        private readonly MockApiFixture _api;

        public MatchPageTests(MockApiFixture api) : base(api)
        {
            _api = api;
        }

        private void CreateMatch(string inviter, string opponent)
        {
            GoTo("/match");
            ByTestId("input-inviter").SendKeys(inviter);
            ByTestId("input-opponent").SendKeys(opponent);
            ByTestId("submit-match").Click();
        }

        private void WaitUntil(Func<bool> condition) =>
            new WebDriverWait(Driver, TimeSpan.FromSeconds(5)).Until(_ => condition());

        private string Hp(string side) =>
            Driver.FindElement(By.CssSelector($"[data-testid='{side}'] [data-testid='fighter-hp']")).Text;

        [Fact]
        public void CreateMatch_ShowsInviterLeftAndOpponentRight()
        {
            CreateMatch("frederik", "dustqueen");

            WaitUntil(() => Driver.Url.Contains("/match/"));
            Assert.Contains("frederik", ByTestId("player-left").Text);
            Assert.Contains("dustqueen", ByTestId("player-right").Text);
            Assert.StartsWith("10", Hp("player-left"));
            Assert.StartsWith("10", Hp("player-right"));
        }

        [Fact]
        public void CreateMatch_UnknownOpponent_ShowsError()
        {
            CreateMatch("frederik", "findesikke");

            Assert.Contains("findesikke", ByTestId("match-error").Text);
            Assert.EndsWith("/match", Driver.Url.TrimEnd('/'));
        }

        [Fact]
        public void CreateMatch_SamePlayer_ShowsError()
        {
            CreateMatch("frederik", "FREDERIK");

            Assert.Contains("dig selv", ByTestId("match-error").Text);
        }

        [Fact]
        public void MatchPage_UpdatesHpWhenPiReportsHits()
        {
            CreateMatch("frederik", "dustqueen");
            WaitUntil(() => Driver.Url.Contains("/match/"));
            ByTestId("player-left");

            _api.SimulatePiState("Playing", 7, 4);

            WaitUntil(() => Hp("player-left").StartsWith("7") && Hp("player-right").StartsWith("4"));
            Assert.Contains("KAMP I GANG", ByTestId("match-status").Text);
        }

        [Fact]
        public void MatchPage_ShowsWinnerWhenFinished()
        {
            CreateMatch("frederik", "dustqueen");
            WaitUntil(() => Driver.Url.Contains("/match/"));
            ByTestId("player-left");

            _api.SimulatePiState("Finished", 0, 3, "dustqueen");

            WaitUntil(() => ByTestId("match-status").Text.Contains("VANDT"));
            Assert.Contains("dustqueen", ByTestId("match-status").Text);
            Assert.Contains("WINNER", ByTestId("player-right").Text);
        }

        [Fact]
        public void MatchPage_DelayedResponse_DoesNotOverwriteFinishedMatch()
        {
            CreateMatch("frederik", "dustqueen");
            WaitUntil(() => Driver.Url.Contains("/match/"));
            ByTestId("player-left");
            _api.SimulatePiState("Playing", 7, 4);

            // Hold det næste svar tilbage, så det kommer frem efter at kampen er slut
            var js = (IJavaScriptExecutor)Driver;
            js.ExecuteScript("""
                const originalFetch = window.fetch;
                window.fetch = async (...args) => {
                    const response = await originalFetch(...args);
                    if (!window.responseHeld) {
                        window.responseHeld = true;
                        await new Promise(resolve => setTimeout(resolve, 1500));
                        window.responseReleased = true;
                    }
                    return response;
                };
                """);
            WaitUntil(() => (bool)js.ExecuteScript("return window.responseHeld === true;")!);

            _api.SimulatePiState("Finished", 0, 3, "dustqueen");

            WaitUntil(() => (bool)js.ExecuteScript("return window.responseReleased === true;")!);
            WaitUntil(() => ByTestId("match-status").Text.Contains("VANDT"));
            Thread.Sleep(300); // giv et forsinket svar tid til at blive vist
            Assert.Contains("VANDT", ByTestId("match-status").Text);
        }

        [Fact]
        public void MatchPage_NewMatchCreated_ShowsOldMatchAsReplaced()
        {
            CreateMatch("frederik", "dustqueen");
            WaitUntil(() => Driver.Url.Contains("/match/"));
            ByTestId("player-left");
            var oldMatch = new Uri(Driver.Url).AbsolutePath;

            CreateMatch("dustqueen", "frederik");
            WaitUntil(() => Driver.Url.Contains("/match/"));
            GoTo(oldMatch);

            Assert.Contains("erstattet", ByTestId("match-status").Text);
        }

        [Fact]
        public void MatchUrl_Unknown_ShowsNotFound()
        {
            GoTo("/match/9999");

            Assert.Contains("findes ikke", ByTestId("match-not-found").Text);
        }

        // Knappen udfylder "dig" som inviterende spiller, så den vises kun på din egen profil
        private void LoginAsFrederik()
        {
            GoTo("/login");
            ByTestId("input-login-username").SendKeys("frederik");
            ByTestId("input-login-password").SendKeys(MockApiFixture.SeedPassword);
            ByTestId("submit-login").Click();
            WaitUntil(() => Driver.Url.EndsWith("/frederik"));
        }

        [Fact]
        public void ProfileChallengeButton_OtherPlayersProfile_IsHidden()
        {
            LoginAsFrederik();
            GoTo("/dustqueen");

            Assert.Equal("dustqueen", ByTestId("profile-username").Text);
            Assert.False(ExistsNow(By.CssSelector("[data-testid='profile-challenge']")));
        }

        [Fact]
        public void ProfileChallengeButton_PrefillsInviter()
        {
            LoginAsFrederik();
            ByTestId("profile-challenge").Click();

            WaitUntil(() => Driver.Url.Contains("/match?from="));
            Assert.Equal("frederik", ByTestId("input-inviter").GetAttribute("value"));
        }
    }
}
