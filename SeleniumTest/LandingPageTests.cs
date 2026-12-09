using OpenQA.Selenium;

namespace SeleniumTest
{
    [Collection("Frontend")]
    public class LandingPageTests : FrontendTestBase
    {
        public LandingPageTests(MockApiFixture api) : base(api) { }

        [Fact]
        public void LandingPage_DisplaysHeroTitle()
        {
            GoTo("/");

            var title = ByTestId("hero-title");

            Assert.Contains("BATTLE", title.Text);
            Assert.Contains("ARENA", title.Text);
        }

        [Fact]
        public void LandingPage_ShowsPilotCountFromApi()
        {
            GoTo("/");

            var pilotCount = ByTestId("pilot-count");

            Assert.Contains("pilots", pilotCount.Text);
        }

        // US14: en tilfældig joke vises på forsiden
        [Fact]
        public void LandingPage_ShowsRandomJokeFromApi()
        {
            GoTo("/");

            var joke = ByTestId("joke");

            Assert.Contains(MockApiFixture.Jokes, j => joke.Text.Contains(j));
        }

        [Fact]
        public void CreateAccountButton_NavigatesToRegister()
        {
            GoTo("/");

            ByTestId("create-account").Click();

            Assert.True(ByTestId("register-form").Displayed);
            Assert.EndsWith("/register", Driver.Url);
        }

        // Før US5/US6 måtte forsiden ikke have login/logout. Nu skal en
        // ikke-indlogget bruger kunne finde LOG IND, men ikke LOG UD.
        [Fact]
        public void LandingPage_LoggedOut_ShowsLoginButNotLogout()
        {
            GoTo("/");
            ByTestId("hero-title"); // vent til siden er renderet

            Assert.Equal("LOG IND", ByTestId("nav-login").Text);
            Assert.False(ExistsNow(By.CssSelector("[data-testid='nav-logout']")));
        }

        [Fact]
        public void LoginButton_NavigatesToLogin()
        {
            GoTo("/");

            ByTestId("nav-login").Click();

            Assert.True(ByTestId("login-form").Displayed);
            Assert.EndsWith("/login", Driver.Url);
        }
    }
}
