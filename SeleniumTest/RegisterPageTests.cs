using OpenQA.Selenium;

namespace SeleniumTest
{
    [Collection("Frontend")]
    public class RegisterPageTests : FrontendTestBase
    {
        public RegisterPageTests(MockApiFixture api) : base(api) { }

        // Unikt navn pr. test, da mock-API'en deles mellem testene
        private static string UniqueUsername() => "Pilot" + Guid.NewGuid().ToString("N")[..6];

        private void FillForm(string username, string email, string truck, string password = "hemmelig1")
        {
            GoTo("/register");

            ByTestId("input-username").SendKeys(username);
            ByTestId("input-email").SendKeys(email);
            ByTestId("input-password").SendKeys(password);
            // Vent på at trucks er hentet fra API'en, og vælg en
            Driver.FindElement(By.CssSelector($"[data-testid='select-truck'] option[value='{truck}']")).Click();
        }

        [Fact]
        public void RegisterPage_LoadsTrucksFromApi()
        {
            GoTo("/register");

            foreach (var truck in MockApiFixture.Trucks)
            {
                var option = Driver.FindElement(By.CssSelector($"[data-testid='select-truck'] option[value='{truck}']"));
                Assert.Equal(truck, option.Text);
            }
        }

        [Fact]
        public void Register_ValidPlayer_RedirectsToProfileUrl()
        {
            var username = UniqueUsername();
            FillForm(username, $"{username}@test.dk", "Iron Hammer");

            ByTestId("submit-register").Click();

            // Profilen vises på /{brugernavn}
            Assert.Equal(username, ByTestId("profile-username").Text);
            Assert.EndsWith("/" + username, Driver.Url);
            Assert.Equal("Iron Hammer", ByTestId("profile-truck").Text);

            // Ny spiller er logget ind med det samme
            Assert.NotNull(ByTestId("nav-logout"));
        }

        [Fact]
        public void Register_ExistingUsername_ShowsError()
        {
            FillForm("frederik", "ny@test.dk", "Inferno X");

            ByTestId("submit-register").Click();

            Assert.Contains("allerede taget", ByTestId("form-error").Text);
            Assert.EndsWith("/register", Driver.Url);
        }

        [Fact]
        public void Register_ReservedUsername_ShowsError()
        {
            FillForm("leaderboard", "reserveret@test.dk", "Inferno X");

            ByTestId("submit-register").Click();

            Assert.Contains("reserveret", ByTestId("form-error").Text);
            Assert.EndsWith("/register", Driver.Url);
        }

        [Fact]
        public void Register_TooShortUsername_ShowsFieldError()
        {
            FillForm("ab", "ab@test.dk", "Inferno X");

            ByTestId("submit-register").Click();

            Assert.Contains("3-20 tegn", ByTestId("error-username").Text);
        }

        [Fact]
        public void Register_TooShortPassword_ShowsFieldError()
        {
            var username = UniqueUsername();
            FillForm(username, $"{username}@test.dk", "Inferno X", password: "123");

            ByTestId("submit-register").Click();

            Assert.Contains("mindst 6 tegn", ByTestId("error-password").Text);
            Assert.EndsWith("/register", Driver.Url);
        }
    }
}
