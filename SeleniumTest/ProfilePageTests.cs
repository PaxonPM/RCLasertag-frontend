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
        public void ProfileUrl_ShowsPlayer()
        {
            GoTo("/frederik");

            Assert.Equal("frederik", ByTestId("profile-username").Text);
            Assert.Equal("Inferno X", ByTestId("profile-truck").Text);
        }

        [Fact]
        public void ProfileUrl_LoggedOut_ShowsCuratedStatistics()
        {
            GoTo("/frederik");

            Assert.Equal("14 / 6", ByTestId("stat-winloss").Text);
            Assert.Equal("20", ByTestId("stat-matches").Text);
            Assert.Equal("70%", ByTestId("stat-winrate").Text);
            Assert.False(ExistsNow(Score));
        }

        [Fact]
        public void OwnProfile_LoggedIn_ShowsDetailedStatistics()
        {
            LoginAsFrederik();

            Assert.Equal("1,824", ByTestId("profile-score").Text); // 14 * 100 + 212 * 2
            Assert.Equal("14 / 6", ByTestId("stat-winloss").Text);
        }

        [Fact]
        public void OtherProfile_LoggedIn_ShowsCuratedStatistics()
        {
            LoginAsFrederik();
            GoTo("/dustqueen");

            Assert.Equal("8 / 9", ByTestId("stat-winloss").Text);
            Assert.False(ExistsNow(Score));
        }

        [Fact]
        public void ProfileUrl_IsCaseInsensitive()
        {
            GoTo("/FREDERIK");

            Assert.Equal("frederik", ByTestId("profile-username").Text);
        }

        [Fact]
        public void ProfileUrl_UnknownPlayer_ShowsNotFound()
        {
            GoTo("/findesikke");

            Assert.Contains("findes ikke", ByTestId("not-found").Text);
        }

        [Fact]
        public void ProfileUrl_InvalidEncoding_ShowsNotFound()
        {
            GoTo("/100%");

            Assert.Contains("findes ikke", ByTestId("not-found").Text);
        }
    }
}
