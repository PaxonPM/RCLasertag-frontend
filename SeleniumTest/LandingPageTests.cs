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

        [Fact]
        public void CreateAccountButton_NavigatesToRegister()
        {
            GoTo("/");

            ByTestId("create-account").Click();

            Assert.True(ByTestId("register-form").Displayed);
            Assert.EndsWith("/register", Driver.Url);
        }

        [Fact]
        public void LandingPage_HasNoLoginOrLogout()
        {
            GoTo("/");
            ByTestId("hero-title"); // vent til siden er renderet

            var pageText = Driver.FindElement(By.TagName("body")).Text.ToUpper();

            Assert.DoesNotContain("LOGIN", pageText);
            Assert.DoesNotContain("LOG IND", pageText);
            Assert.DoesNotContain("LOG UD", pageText);
            Assert.DoesNotContain("LOGOUT", pageText);
        }
    }
}
