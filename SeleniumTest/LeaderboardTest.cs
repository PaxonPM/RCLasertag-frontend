using OpenQA.Selenium;

namespace SeleniumTest
{
    [Collection("Frontend")]
    public class LeaderboardPageTests : FrontendTestBase
    {
        public LeaderboardPageTests(MockApiFixture api) : base(api) { }

        [Fact]
        public void US12_Leaderboard_FirstRowIsBestPlayer()
        {
            GoTo("/leaderboard");

            var firstRow = ByTestId("leaderboard-row");
            var playerLink = firstRow.FindElement(By.LinkText("frederik"));
            Assert.Equal("/frederik", playerLink.GetDomAttribute("href"));
        }
    }
}
