using OpenQA.Selenium;

namespace SeleniumTest
{
    // US18
    [Collection("Frontend")]
    public class AvatarTests : FrontendTestBase
    {
        public AvatarTests(MockApiFixture api) : base(api) { }

        private void ChooseAvatar(string avatar) => ByTestId($"avatar-option-{avatar}").Click();

        // Opretter en ny spiller med det valgte ikon. Spilleren er logget ind bagefter.
        private void RegisterPlayer(string avatar)
        {
            var username = "Pilot" + Guid.NewGuid().ToString("N")[..6];
            GoTo("/register");

            ByTestId("input-username").SendKeys(username);
            ByTestId("input-email").SendKeys($"{username}@test.dk");
            ByTestId("input-password").SendKeys("hemmelig1");
            Driver.FindElement(By.CssSelector("[data-testid='select-truck'] option[value='Iron Hammer']")).Click();
            ChooseAvatar(avatar);

            ByTestId("submit-register").Click();
        }

        private string ProfileAvatar() => ByTestId("profile-avatar").GetDomAttribute("data-avatar")!;

        [Fact]
        public void US18_OwnProfile_CanChangeAvatar()
        {
            RegisterPlayer("flame");
            Assert.Equal("flame", ProfileAvatar());

            ByTestId("change-avatar").Click();
            ChooseAvatar("crown");

            Assert.Equal("crown", WaitForProfileAvatar("crown"));
        }

        // FindElement venter ikke på at ikonet er skiftet, så vi poller i op til 5 sek.
        private string WaitForProfileAvatar(string expected)
        {
            var deadline = DateTime.UtcNow.AddSeconds(5);
            while (DateTime.UtcNow < deadline && ProfileAvatar() != expected)
                Thread.Sleep(100);

            return ProfileAvatar();
        }
    }
}