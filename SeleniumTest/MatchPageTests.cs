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
        public void US7_CreateMatch_ShowsInviterLeftAndOpponentRight()
        {
            CreateMatch("frederik", "dustqueen");

            WaitUntil(() => Driver.Url.Contains("/match/"));
            Assert.Contains("frederik", ByTestId("player-left").Text);
            Assert.Contains("dustqueen", ByTestId("player-right").Text);
            Assert.StartsWith("10", Hp("player-left"));
            Assert.StartsWith("10", Hp("player-right"));
        }

        [Fact]
        public void US7_CreateMatch_UnknownOpponent_ShowsError()
        {
            CreateMatch("frederik", "findesikke");

            Assert.Contains("findesikke", ByTestId("match-error").Text);
            Assert.EndsWith("/match", Driver.Url.TrimEnd('/'));
        }

        [Fact]
        public void US11_MatchPage_UpdatesHpWhenPiReportsHits()
        {
            CreateMatch("frederik", "dustqueen");
            WaitUntil(() => Driver.Url.Contains("/match/"));
            ByTestId("player-left");

            _api.SimulatePiState("Playing", 7, 4);

            WaitUntil(() => Hp("player-left").StartsWith("7") && Hp("player-right").StartsWith("4"));
            Assert.Contains("KAMP I GANG", ByTestId("match-status").Text);
        }

        [Fact]
        public void US9_MatchPage_ShowsWinnerWhenFinished()
        {
            CreateMatch("frederik", "dustqueen");
            WaitUntil(() => Driver.Url.Contains("/match/"));
            ByTestId("player-left");

            _api.SimulatePiState("Finished", 0, 3, "dustqueen");

            WaitUntil(() => ByTestId("match-status").Text.Contains("VANDT"));
            Assert.Contains("dustqueen", ByTestId("match-status").Text);
            Assert.Contains("VINDER", ByTestId("player-right").Text);
        }

        [Fact]
        public void US9_MatchPage_DelayedResponse_DoesNotOverwriteWinner()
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
    }
}
