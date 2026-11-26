namespace SeleniumTest
{
    [Collection("Frontend")]
    public class ProfilePageTests : FrontendTestBase
    {
        public ProfilePageTests(MockApiFixture api) : base(api) { }

        [Fact]
        public void ProfileUrl_ShowsPlayer()
        {
            GoTo("/frederik");

            Assert.Equal("frederik", ByTestId("profile-username").Text);
            Assert.Equal("Inferno X", ByTestId("profile-truck").Text);
            Assert.Equal("1,824", ByTestId("profile-score").Text); // 14 * 100 + 212 * 2
        }

        [Fact]
        public void ProfileUrl_IsCaseInsensitive()
        {
            GoTo("/FREDERIK");

            Assert.Equal("frederik", ByTestId("profile-username").Text);
        }

        [Fact]
        public void ProfileUrl_UnknownPlayer_ShowsNotFound()
        {
            GoTo("/findesikke");

            Assert.Contains("findes ikke", ByTestId("not-found").Text);
        }
    }
}
