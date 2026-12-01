using OpenQA.Selenium;

namespace SeleniumTest
{
    [Collection("Frontend")]
    public class LeaderboardPageTests : FrontendTestBase
    {
        public LeaderboardPageTests(MockApiFixture api) : base(api) { }

        [Fact]
        public void LeaderboardUrl_ShowsTable()
        {
            GoTo("/leaderboard");

            Assert.True(ByTestId("leaderboard-table").Displayed);
        }

        [Fact]
        public void Leaderboard_FirstRowIsBestPlayer()
        {
            GoTo("/leaderboard");

            var firstRow = ByTestId("leaderboard-row");
            var playerLink = firstRow.FindElement(By.LinkText("frederik"));
            Assert.Equal("/frederik", playerLink.GetDomAttribute("href"));
        }

        [Fact]
        public void Leaderboard_ShowsWinsAndLosses()
        {
            GoTo("/leaderboard");

            Assert.Contains("14 / 6", ByTestId("leaderboard-row").Text);
        }

        [Fact]
        public void NavBar_HasLeaderboardLink()
        {
            GoTo("/");
            ByTestId("nav-leaderboard").Click();

            Assert.True(ByTestId("leaderboard-table").Displayed);
            Assert.Equal("/leaderboard", new Uri(Driver.Url).AbsolutePath);
            Assert.Contains("active", ByTestId("nav-leaderboard").GetDomAttribute("class")!.Split(' '));
        }

        [Fact]
        public void Leaderboard_ApiDown_ShowsError()
        {
            ((IJavaScriptExecutor)Driver).ExecuteScript(
                "localStorage.setItem('apiBaseUrl', 'http://127.0.0.1:1/api');");

            GoTo("/leaderboard");

            Assert.True(ByTestId("leaderboard-error").Displayed);
        }
    }
}
