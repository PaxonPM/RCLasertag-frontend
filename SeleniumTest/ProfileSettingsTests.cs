using OpenQA.Selenium;

namespace SeleniumTest
{
    [Collection("Frontend")]
    public class ProfileSettingsTests : FrontendTestBase
    {
        private readonly MockApiFixture _api;

        public ProfileSettingsTests(MockApiFixture api) : base(api)
        {
            _api = api;
        }

        // Indstillingerne vises kun på din egen profil, så testene logger ind først.
        // Login sender videre til spillerens profil.
        private void Login(string username, string password)
        {
            GoTo("/login");
            ByTestId("input-login-username").SendKeys(username);
            ByTestId("input-login-password").SendKeys(password);
            ByTestId("submit-login").Click();
            ByTestId("profile-own-badge"); // vent på egen profil
        }

        // Hver test får sin egen spiller, så navneskift ikke ødelægger andre tests
        private string CreatePlayerAndOpenSettings()
        {
            var username = "Pilot" + Guid.NewGuid().ToString("N")[..6];
            _api.CreatePlayer(username);

            Login(username, MockApiFixture.DefaultPassword);
            ByTestId("profile-settings-toggle").Click();
            return username;
        }

        private void ChangeUsername(string newUsername, string password)
        {
            var input = ByTestId("input-new-username");
            input.Clear();
            input.SendKeys(newUsername);
            ByTestId("input-username-current-password").SendKeys(password);
            ByTestId("submit-username").Click();
        }

        private void ChangePassword(string current, string newPassword, string confirm)
        {
            ByTestId("input-current-password").SendKeys(current);
            ByTestId("input-new-password").SendKeys(newPassword);
            ByTestId("input-confirm-password").SendKeys(confirm);
            ByTestId("submit-password").Click();
        }

        [Fact]
        public void US19_ChangeUsername_UpdatesProfileUrlAndNavBar()
        {
            CreatePlayerAndOpenSettings();
            var newUsername = "Renamed" + Guid.NewGuid().ToString("N")[..6];

            ChangeUsername(newUsername, MockApiFixture.DefaultPassword);

            Assert.Contains("ændret", ByTestId("username-success").Text);
            Assert.Equal(newUsername, ByTestId("profile-username").Text);
            Assert.EndsWith("/" + newUsername, Driver.Url);
            Assert.EndsWith("/" + newUsername, ByTestId("nav-profile").GetDomProperty("href"));

            // Den nye URL virker også efter genindlæsning, og man er stadig logget ind som sig selv
            Driver.Navigate().Refresh();
            Assert.Equal(newUsername, ByTestId("profile-username").Text);
            Assert.NotNull(ByTestId("profile-own-badge"));
        }

        [Fact]
        public void US19_ChangeUsername_Taken_ShowsError()
        {
            CreatePlayerAndOpenSettings();

            ChangeUsername("dustqueen", MockApiFixture.DefaultPassword);

            Assert.Contains("allerede taget", ByTestId("username-error").Text);
        }

        [Fact]
        public void US20_ChangePassword_ShowsSuccessAndKeepsYouLoggedIn()
        {
            CreatePlayerAndOpenSettings();
            ChangePassword(MockApiFixture.DefaultPassword, "nytpassword", "nytpassword");
            Assert.Contains("ændret", ByTestId("password-success").Text);

            // Kræver et gyldigt login
            ByTestId("change-avatar").Click();
            ByTestId("avatar-option-crown").Click();

            Assert.NotNull(Driver.FindElement(By.CssSelector("[data-testid='profile-avatar'][data-avatar='crown']")));
        }

        [Fact]
        public void US5_ExpiredLogin_SendsYouToLoginWithExplanation()
        {
            var username = CreatePlayerAndOpenSettings();
            _api.ExpireLogins(username);

            ByTestId("change-avatar").Click();
            ByTestId("avatar-option-crown").Click();

            Assert.Contains("udløbet", ByTestId("login-expired").Text);
            Assert.NotNull(ByTestId("nav-login"));

            // Man kan logge ind igen med det samme
            ByTestId("input-login-username").SendKeys(username);
            ByTestId("input-login-password").SendKeys(MockApiFixture.DefaultPassword);
            ByTestId("submit-login").Click();
            Assert.NotNull(ByTestId("profile-own-badge"));
        }

        [Fact]
        public void US20_ChangePassword_WrongCurrentPassword_ShowsError()
        {
            CreatePlayerAndOpenSettings();

            ChangePassword("forkert", "nytpassword", "nytpassword");

            Assert.Contains("Forkert password", ByTestId("password-error").Text);
        }
    }
}
