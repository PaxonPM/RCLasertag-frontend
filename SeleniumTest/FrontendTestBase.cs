using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace SeleniumTest
{
    public abstract class FrontendTestBase : IDisposable
    {
        protected readonly IWebDriver Driver;
        protected readonly string BaseUrl;

        protected FrontendTestBase(MockApiFixture api)
        {
            BaseUrl = (Environment.GetEnvironmentVariable("FRONTEND_BASE_URL") ?? "http://localhost:8080").TrimEnd('/');

            var options = new ChromeOptions();
            options.AddArgument("--headless=new");
            options.AddArgument("--no-sandbox");
            options.AddArgument("--disable-dev-shm-usage");

            Driver = new ChromeDriver(options);

            // FindElement venter op til 5 sek. på at Vue har hentet data og vist elementet
            Driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(5);

            // Peg frontenden mod mock-API'en (læses af src/config.js)
            Driver.Navigate().GoToUrl(BaseUrl + "/");
            ((IJavaScriptExecutor)Driver).ExecuteScript("localStorage.setItem('apiBaseUrl', arguments[0]);", api.BaseUrl);
        }

        protected void GoTo(string path) => Driver.Navigate().GoToUrl(BaseUrl + path);

        protected IWebElement ByTestId(string testId) =>
            Driver.FindElement(By.CssSelector($"[data-testid='{testId}']"));

        /// <summary>Tjekker om et element findes lige nu, uden at vente.</summary>
        protected bool ExistsNow(By by)
        {
            var timeouts = Driver.Manage().Timeouts();
            var oldWait = timeouts.ImplicitWait;
            timeouts.ImplicitWait = TimeSpan.Zero;
            try
            {
                return Driver.FindElements(by).Count > 0;
            }
            finally
            {
                timeouts.ImplicitWait = oldWait;
            }
        }

        public void Dispose()
        {
            Driver.Quit();
            GC.SuppressFinalize(this);
        }
    }
}
