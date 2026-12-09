using OpenQA.Selenium;

namespace SeleniumTest
{
    // US5: log ind på spillerprofil / US6: log ud af spillerprofil
    [Collection("Frontend")]
    public class LoginLogoutTests : FrontendTestBase
    {
        public LoginLogoutTests(MockApiFixture api) : base(api) { }

        private void Login(string username, string password)
        {
            GoTo("/login");
            ByTestId("input-login-username").SendKeys(username);
            ByTestId("input-login-password").SendKeys(password);
            ByTestId("submit-login").Click();
        }

        [Fact]
        public void Login_ValidCredentials_ShowsOwnProfile()
        {
            Login("frederik", MockApiFixture.SeedPassword);

            Assert.Equal("frederik", ByTestId("profile-username").Text);
            Assert.EndsWith("/frederik", Driver.Url);
            Assert.Equal("frederik@torquewars.dk", ByTestId("profile-email").Text);
            Assert.NotNull(ByTestId("nav-logout"));
        }

        [Fact]
        public void Login_WrongPassword_ShowsError()
        {
            Login("frederik", "forkert");

            Assert.Contains("Forkert", ByTestId("login-error").Text);
            Assert.EndsWith("/login", Driver.Url);
            Assert.Equal("", ByTestId("input-login-password").GetDomProperty("value"));
        }

        [Fact]
        public void Login_StaysLoggedInAfterRefresh()
        {
            Login("frederik", MockApiFixture.SeedPassword);
            ByTestId("profile-email");

            Driver.Navigate().Refresh();

            Assert.Equal("frederik@torquewars.dk", ByTestId("profile-email").Text);
        }

        [Fact]
        public void OtherPlayersProfile_DoesNotShowPrivateInfo()
        {
            Login("frederik", MockApiFixture.SeedPassword);
            ByTestId("profile-email");

            GoTo("/dustqueen");

            Assert.Equal("dustqueen", ByTestId("profile-username").Text);
            Assert.False(ExistsNow(By.CssSelector("[data-testid='profile-email']")));
        }

        [Fact]
        public void Logout_ClearsSession()
        {
            Login("frederik", MockApiFixture.SeedPassword);

            ByTestId("nav-logout").Click();

            Assert.NotNull(ByTestId("nav-login"));
            Assert.False(ExistsNow(By.CssSelector("[data-testid='nav-logout']")));

            // Profilen er stadig offentlig, men uden private oplysninger
            GoTo("/frederik");
            Assert.Equal("frederik", ByTestId("profile-username").Text);
            Assert.False(ExistsNow(By.CssSelector("[data-testid='profile-email']")));
        }
    }
}
