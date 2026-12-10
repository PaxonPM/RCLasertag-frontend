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
        public void US25_RegularPlayer_HasNoRemoveButton()
        {
            Login("frederik", MockApiFixture.SeedPassword);

            GoTo("/dustqueen");
            ByTestId("profile-username");

            Assert.False(HasRemoveButton());
        }

        // Acceptkriterie: brugeren kan ikke længere ses på leaderboardet
        [Fact]
        public void US25_Remove_SendsAdministratorToLeaderboard_WhereTheUserIsGone()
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
    }
}
