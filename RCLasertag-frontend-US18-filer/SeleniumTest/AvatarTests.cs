using OpenQA.Selenium;

namespace SeleniumTest
{
    // US18: vælg et profilikon blandt 8 faste ikoner (som profilbillederne på Netflix) - ingen upload
    [Collection("Frontend")]
    public class AvatarTests : FrontendTestBase
    {
        public AvatarTests(MockApiFixture api) : base(api) { }

        private static string UniqueUsername() => "Pilot" + Guid.NewGuid().ToString("N")[..6];

        private IReadOnlyCollection<IWebElement> AvatarOptions() =>
            Driver.FindElements(By.CssSelector("[data-testid^='avatar-option-']"));

        private void ChooseAvatar(string avatar) => ByTestId($"avatar-option-{avatar}").Click();

        // Opretter en ny spiller med det valgte ikon. Spilleren er logget ind bagefter.
        private string RegisterPlayer(string? avatar)
        {
            var username = UniqueUsername();
            GoTo("/register");

            ByTestId("input-username").SendKeys(username);
            ByTestId("input-email").SendKeys($"{username}@test.dk");
            ByTestId("input-password").SendKeys("hemmelig1");
            Driver.FindElement(By.CssSelector("[data-testid='select-truck'] option[value='Iron Hammer']")).Click();
            if (avatar != null) ChooseAvatar(avatar);

            ByTestId("submit-register").Click();
            return username;
        }

        private string ProfileAvatar() => ByTestId("profile-avatar").GetDomAttribute("data-avatar")!;

        [Fact]
        public void RegisterPage_ShowsExactlyEightAvatarOptions()
        {
            GoTo("/register");
            ByTestId("avatar-option-flame"); // vent på at ikonerne er hentet fra API'en

            Assert.Equal(8, AvatarOptions().Count);
            foreach (var avatar in MockApiFixture.Avatars)
                Assert.NotNull(ByTestId($"avatar-option-{avatar}"));
        }

        [Fact]
        public void RegisterPage_HasNoUploadField()
        {
            GoTo("/register");
            ByTestId("avatar-option-flame");

            Assert.False(ExistsNow(By.CssSelector("input[type='file']")));
        }

        [Fact]
        public void RegisterPage_PreselectsFirstAvatar()
        {
            GoTo("/register");

            Assert.Equal("true", ByTestId("avatar-option-flame").GetDomAttribute("aria-checked"));
            Assert.Equal("false", ByTestId("avatar-option-bolt").GetDomAttribute("aria-checked"));
        }

        [Fact]
        public void RegisterPage_ClickingAnAvatarSelectsOnlyThatAvatar()
        {
            GoTo("/register");

            ChooseAvatar("skull");

            Assert.Equal("true", ByTestId("avatar-option-skull").GetDomAttribute("aria-checked"));
            Assert.Equal("false", ByTestId("avatar-option-flame").GetDomAttribute("aria-checked"));
        }

        [Fact]
        public void Register_WithChosenAvatar_ShowsItOnProfile()
        {
            RegisterPlayer("skull");

            Assert.Equal("skull", ProfileAvatar());
        }

        [Fact]
        public void Register_WithoutChangingAvatar_GetsTheFirstOne()
        {
            RegisterPlayer(null);

            Assert.Equal("flame", ProfileAvatar());
        }

        [Fact]
        public void Profile_ShowsPlayersAvatar()
        {
            GoTo("/frederik");

            Assert.Equal("bolt", ProfileAvatar());
        }

        [Fact]
        public void OwnProfile_CanChangeAvatar()
        {
            RegisterPlayer("flame");
            Assert.Equal("flame", ProfileAvatar());

            ByTestId("change-avatar").Click();
            ChooseAvatar("crown");

            Assert.Equal("crown", WaitForProfileAvatar("crown"));
        }

        [Fact]
        public void OwnProfile_ChangedAvatarSurvivesRefresh()
        {
            RegisterPlayer("flame");

            ByTestId("change-avatar").Click();
            ChooseAvatar("tire");
            WaitForProfileAvatar("tire");

            Driver.Navigate().Refresh();

            Assert.Equal("tire", ProfileAvatar());
        }

        [Fact]
        public void OtherPlayersProfile_HasNoChangeAvatarButton()
        {
            GoTo("/frederik");
            ByTestId("profile-username");

            Assert.False(ExistsNow(By.CssSelector("[data-testid='change-avatar']")));
        }

        [Fact]
        public void LoggedOut_ProfileHasNoChangeAvatarButton()
        {
            GoTo("/dustqueen");
            ByTestId("profile-username");

            Assert.False(ExistsNow(By.CssSelector("[data-testid='change-avatar']")));
        }

        [Fact]
        public void Leaderboard_ShowsAnAvatarForEveryPlayer()
        {
            GoTo("/leaderboard");
            ByTestId("leaderboard-row");

            var rows = Driver.FindElements(By.CssSelector("[data-testid='leaderboard-row']"));
            Assert.All(rows, row => Assert.Single(row.FindElements(By.CssSelector("[data-avatar]"))));
        }

        // FindElement venter kun på at elementet findes - ikke på at ikonet er skiftet.
        // Derfor poller vi (maks. 5 sek.) indtil API-kaldet er færdigt og profilen er opdateret.
        private string WaitForProfileAvatar(string expected)
        {
            var deadline = DateTime.UtcNow.AddSeconds(5);
            while (DateTime.UtcNow < deadline && ProfileAvatar() != expected)
                Thread.Sleep(100);

            return ProfileAvatar();
        }
    }
}
