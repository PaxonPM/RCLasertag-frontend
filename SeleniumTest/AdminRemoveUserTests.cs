using OpenQA.Selenium;

namespace SeleniumTest
{
    // US25: som administrator kan jeg fjerne en bruger, så leaderboardet er fri for falske profiler
    [Collection("Frontend")]
    public class AdminRemoveUserTests : FrontendTestBase
    {
        private readonly MockApiFixture _api;

        public AdminRemoveUserTests(MockApiFixture api) : base(api)
        {
            _api = api;
        }

        // Unikt navn pr. test, da mock-API'et deles mellem testene
        private static string UniqueUsername(string prefix) => prefix + Guid.NewGuid().ToString("N")[..6];

        private void Login(string username, string password = MockApiFixture.DefaultPassword)
        {
            GoTo("/login");
            ByTestId("input-login-username").SendKeys(username);
            ByTestId("input-login-password").SendKeys(password);
            ByTestId("submit-login").Click();
            ByTestId("profile-own-badge"); // vent på egen profil
        }

        // En administrator der er logget ind, og en almindelig (falsk) spiller der kan fjernes
        private string LoginAsAdminAndCreateVictim()
        {
            var victim = UniqueUsername("Fake");
            var admin = UniqueUsername("Admin");
            _api.CreatePlayer(victim);
            _api.CreateAdmin(admin);
            Login(admin);
            return victim;
        }

        private void RemoveWithConfirmation(string username)
        {
            GoTo("/" + username);
            ByTestId("remove-user").Click();
            ByTestId("confirm-remove-user").Click();
        }

        private bool HasRemoveButton() => ExistsNow(By.CssSelector("[data-testid='remove-user']"));

        [Fact]
        public void Administrator_SeesRemoveButtonOnOtherPlayersProfile()
        {
            var victim = LoginAsAdminAndCreateVictim();

            GoTo("/" + victim);

            Assert.NotNull(ByTestId("remove-user"));
        }

        [Fact]
        public void Administrator_HasNoRemoveButtonOnOwnProfile()
        {
            LoginAsAdminAndCreateVictim(); // lander på administratorens egen profil

            Assert.False(HasRemoveButton());
        }

        [Fact]
        public void RegularPlayer_HasNoRemoveButton()
        {
            Login("frederik", MockApiFixture.SeedPassword);

            GoTo("/dustqueen");
            ByTestId("profile-username");

            Assert.False(HasRemoveButton());
        }

        [Fact]
        public void LoggedOut_HasNoRemoveButton()
        {
            GoTo("/dustqueen");
            ByTestId("profile-username");

            Assert.False(HasRemoveButton());
        }

        [Fact]
        public void Remove_AsksForConfirmation_AndCancelKeepsTheUser()
        {
            var victim = LoginAsAdminAndCreateVictim();
            GoTo("/" + victim);

            ByTestId("remove-user").Click();
            Assert.Contains(victim, ByTestId("remove-confirm-text").Text);

            ByTestId("cancel-remove-user").Click();
            Assert.NotNull(ByTestId("remove-user"));

            GoTo("/" + victim);
            Assert.Equal(victim, ByTestId("profile-username").Text);
        }

        // Acceptkriterie: brugeren kan ikke længere ses på leaderboardet
        [Fact]
        public void Remove_SendsAdministratorToLeaderboard_WhereTheUserIsGone()
        {
            var victim = LoginAsAdminAndCreateVictim();
            GoTo("/leaderboard");
            ByTestId("leaderboard-table");
            Assert.True(ExistsNow(By.LinkText(victim)));

            RemoveWithConfirmation(victim);

            ByTestId("leaderboard-table"); // venter på siden efter videresendelsen
            Assert.EndsWith("/leaderboard", Driver.Url);
            Assert.False(ExistsNow(By.LinkText(victim)));
        }

        [Fact]
        public void Remove_ProfileUrlShowsNotFound()
        {
            var victim = LoginAsAdminAndCreateVictim();

            RemoveWithConfirmation(victim);
            ByTestId("leaderboard-table");
            GoTo("/" + victim);

            Assert.Contains("findes ikke", ByTestId("not-found").Text);
        }

        // Acceptkriterie: brugeren kan ikke længere logge ind
        [Fact]
        public void Remove_UserCanNoLongerLogIn()
        {
            var victim = LoginAsAdminAndCreateVictim();

            RemoveWithConfirmation(victim);
            ByTestId("leaderboard-table");

            // Log administratoren ud lokalt, så login-siden ikke sender videre til hendes profil
            ((IJavaScriptExecutor)Driver).ExecuteScript("localStorage.removeItem('session');");
            GoTo("/login");
            ByTestId("input-login-username").SendKeys(victim);
            ByTestId("input-login-password").SendKeys(MockApiFixture.DefaultPassword);
            ByTestId("submit-login").Click();

            Assert.Contains("Forkert", ByTestId("login-error").Text);
            Assert.EndsWith("/login", Driver.Url);
        }

        [Fact]
        public void Remove_AnotherAdministrator_ShowsErrorAndKeepsThem()
        {
            var otherAdmin = UniqueUsername("Admin");
            _api.CreateAdmin(otherAdmin);
            LoginAsAdminAndCreateVictim();

            RemoveWithConfirmation(otherAdmin);

            Assert.Contains("administrator", ByTestId("remove-error").Text, StringComparison.OrdinalIgnoreCase);
            Assert.EndsWith("/" + otherAdmin, Driver.Url);
            Assert.NotNull(ByTestId("profile-username"));
        }
    }
}
