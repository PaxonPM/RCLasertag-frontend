using OpenQA.Selenium;

namespace SeleniumTest
{
    [Collection("Frontend")]
    public class ProfilePageTests : FrontendTestBase
    {
        public ProfilePageTests(MockApiFixture api) : base(api) { }

        private static readonly By Score = By.CssSelector("[data-testid='profile-score']");

        private void LoginAsFrederik()
        {
            GoTo("/login");
            ByTestId("input-login-username").SendKeys("frederik");
            ByTestId("input-login-password").SendKeys(MockApiFixture.SeedPassword);
            ByTestId("submit-login").Click();
            ByTestId("profile-own-badge"); // vent på egen profil
        }

        [Fact]
        public void US17_Profile_LoggedOut_ShowsCuratedStatistics()
        {
            GoTo("/frederik");

            Assert.Equal("14 / 6", ByTestId("stat-winloss").Text);
            Assert.Equal("20", ByTestId("stat-matches").Text);
            Assert.Equal("70%", ByTestId("stat-winrate").Text);
            Assert.False(ExistsNow(Score));
        }

        [Fact]
        public void US17_OwnProfile_ShowsDetailedStatistics()
        {
            LoginAsFrederik();

            Assert.Equal("1.824", ByTestId("profile-score").Text); // 14 * 100 + 212 * 2
            Assert.Equal("14 / 6", ByTestId("stat-winloss").Text);
        }
    }
}
