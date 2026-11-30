using Microsoft.Playwright;
using Microsoft.Playwright.Xunit.v3;

namespace SDApp.EndToEndTests;

public class HomePageTests(AppFixture app) : PageTest
{
    public override BrowserNewContextOptions ContextOptions() => new()
    {
        BaseURL = app.ServerAddress.ToString()
    };

    [Fact]
    public async Task HomePageHasStartButton()
    {
        await Page.GotoAsync("/");

        await Expect(Page.GetButtonByText("Start")).ToBeVisibleAsync();
    }
}
