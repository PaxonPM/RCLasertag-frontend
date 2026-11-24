using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace SeleniumTest
{
    public class HomePageTests : IDisposable
    {
        private readonly IWebDriver _driver;
        private readonly string _baseUrl;

        public HomePageTests()
        {
            _baseUrl = Environment.GetEnvironmentVariable("FRONTEND_BASE_URL") ?? "http://localhost:8080";

            var options = new ChromeOptions();
            options.AddArgument("--headless=new");
            options.AddArgument("--no-sandbox");
            options.AddArgument("--disable-dev-shm-usage");

            _driver = new ChromeDriver(options);
        }

        [Fact]
        public void HomePage_DisplaysAppName()
        {
            _driver.Navigate().GoToUrl(_baseUrl);

            var heading = _driver.FindElement(By.TagName("h1"));

            Assert.Equal("RC Lasertag", heading.Text);
        }

        public void Dispose()
        {
            _driver.Quit();
        }
    }
}
