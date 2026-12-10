using OpenQA.Selenium;

namespace SeleniumTest
{
    [Collection("Frontend")]
    public class LandingPageTests : FrontendTestBase
    {
        public LandingPageTests(MockApiFixture api) : base(api) { }

        // US14: en tilfældig joke vises på forsiden
        [Fact]
        public void US14_LandingPage_ShowsRandomJokeFromApi()
        {
            GoTo("/");

            var joke = ByTestId("joke");

            Assert.Contains(MockApiFixture.Jokes, j => joke.Text.Contains(j));
        }
    }
}
