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
        public void Settings_OtherPlayersProfile_AreNotShown()
        {
            Login("frederik", MockApiFixture.SeedPassword);
            GoTo("/dustqueen");
            ByTestId("profile-username"); // vent på at profilen er indlæst

            Assert.False(ExistsNow(By.CssSelector("[data-testid='profile-settings-toggle']")));
        }

        [Fact]
        public void Settings_AreHiddenUntilToggled()
        {
            Login("frederik", MockApiFixture.SeedPassword);

            Assert.False(ExistsNow(By.CssSelector("[data-testid='profile-settings']")));
            ByTestId("profile-settings-toggle").Click();
            Assert.True(ByTestId("username-form").Displayed);
        }

        [Fact]
        public void ChangeUsername_Valid_UpdatesProfileAndUrl()
        {
            CreatePlayerAndOpenSettings();
            var newUsername = "Renamed" + Guid.NewGuid().ToString("N")[..6];

            ChangeUsername(newUsername, MockApiFixture.DefaultPassword);

            Assert.Contains("ændret", ByTestId("username-success").Text);
            Assert.Equal(newUsername, ByTestId("profile-username").Text);
            Assert.EndsWith("/" + newUsername, Driver.Url);

            // Den nye URL virker også efter genindlæsning, og man er stadig logget ind som sig selv
            Driver.Navigate().Refresh();
            Assert.Equal(newUsername, ByTestId("profile-username").Text);
            Assert.NotNull(ByTestId("profile-own-badge"));
        }

        [Fact]
        public void ChangeUsername_Valid_UpdatesProfileLinkInNavBar()
        {
            CreatePlayerAndOpenSettings();
            var newUsername = "Renamed" + Guid.NewGuid().ToString("N")[..6];

            ChangeUsername(newUsername, MockApiFixture.DefaultPassword);
            ByTestId("username-success"); // vent på at navnet er skiftet

            Assert.EndsWith("/" + newUsername, ByTestId("nav-profile").GetDomProperty("href"));
        }

        [Fact]
        public void ChangeUsername_WrongPassword_ShowsError()
        {
            var username = CreatePlayerAndOpenSettings();

            ChangeUsername("Something_new", "forkert");

            Assert.Contains("Forkert password", ByTestId("username-error").Text);
            Assert.Equal(username, ByTestId("profile-username").Text);
        }

        [Fact]
        public void ChangeUsername_Taken_ShowsError()
        {
            CreatePlayerAndOpenSettings();

            ChangeUsername("dustqueen", MockApiFixture.DefaultPassword);

            Assert.Contains("allerede taget", ByTestId("username-error").Text);
        }

        [Fact]
        public void ChangeUsername_InvalidCharacters_ShowsFieldError()
        {
            CreatePlayerAndOpenSettings();

            ChangeUsername("ugyldigt navn!", MockApiFixture.DefaultPassword);

            Assert.Contains("3-20 tegn", ByTestId("error-new-username").Text);
        }

        [Fact]
        public void ChangePassword_Valid_ShowsSuccessAndNewPasswordWorks()
        {
            CreatePlayerAndOpenSettings();

            ChangePassword(MockApiFixture.DefaultPassword, "nytpassword", "nytpassword");
            Assert.Contains("ændret", ByTestId("password-success").Text);

            // Det gamle password virker ikke længere, det nye gør
            ChangeUsername("Pw" + Guid.NewGuid().ToString("N")[..6], MockApiFixture.DefaultPassword);
            Assert.Contains("Forkert password", ByTestId("username-error").Text);

            ByTestId("input-username-current-password").Clear();
            ByTestId("input-username-current-password").SendKeys("nytpassword");
            ByTestId("submit-username").Click();
            Assert.Contains("ændret", ByTestId("username-success").Text);
        }

        [Fact]
        public void ChangePassword_Valid_KeepsYouLoggedIn()
        {
            CreatePlayerAndOpenSettings();
            ChangePassword(MockApiFixture.DefaultPassword, "nytpassword", "nytpassword");
            ByTestId("password-success"); // vent på at passwordet er skiftet

            // Kræver et gyldigt login
            ByTestId("change-avatar").Click();
            ByTestId("avatar-option-crown").Click();

            Assert.NotNull(Driver.FindElement(By.CssSelector("[data-testid='profile-avatar'][data-avatar='crown']")));
        }

        [Fact]
        public void ExpiredLogin_SendsYouToLoginWithExplanation()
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
        public void ChangePassword_WrongCurrentPassword_ShowsError()
        {
            CreatePlayerAndOpenSettings();

            ChangePassword("forkert", "nytpassword", "nytpassword");

            Assert.Contains("Forkert password", ByTestId("password-error").Text);
        }

        [Fact]
        public void ChangePassword_ConfirmationMismatch_ShowsFieldError()
        {
            CreatePlayerAndOpenSettings();

            ChangePassword(MockApiFixture.DefaultPassword, "nytpassword", "noget-andet");

            Assert.Contains("ikke ens", ByTestId("error-confirm-password").Text);
        }

        [Fact]
        public void ChangePassword_TooShort_ShowsFieldError()
        {
            CreatePlayerAndOpenSettings();

            ChangePassword(MockApiFixture.DefaultPassword, "123", "123");

            Assert.Contains("mindst 6 tegn", ByTestId("error-new-password").Text);
        }
    }
}
