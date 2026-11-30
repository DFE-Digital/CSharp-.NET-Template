using GovUk.Frontend.AspNetCore.Testing;
using Microsoft.AspNetCore.Mvc.Testing;

namespace SDApp.Web.Tests;

public class HomeTests(WebApplicationFactory<Program> factory) : IClassFixture<WebApplicationFactory<Program>>
{
    [Fact]
    public async Task IndexRendersStartButton()
    {
        // Arrange
        var client = factory.CreateClient();

        // Act
        using var response = await client.GetAsync(new Uri("/", UriKind.Relative), TestContext.Current.CancellationToken);

        // Assert
        var doc = await Assert.HtmlResponseAsync(response, cancellationToken: TestContext.Current.CancellationToken);
        var startButton = doc.GetButtonByText("Start");
        Assert.True(startButton.IsStartButton);
    }
}
