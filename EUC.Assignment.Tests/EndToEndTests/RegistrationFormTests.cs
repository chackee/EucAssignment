using EUC.Assignment.Tests.Helpers;
using Microsoft.Playwright;
using System.Diagnostics;
using System.Text.Json.Nodes;

namespace EUC.Assignment.Tests.EndToEndTests;

[Parallelizable(ParallelScope.Self)]
[TestFixture]
public class RegistrationFormTests : PageTest
{
    private const string WebBaseUrl = "http://localhost:5010";
    private const string ServerBaseUrl = "http://localhost:5078";

    private Process? _serverProcess;
    private Process? _webProcess;

    [OneTimeSetUp]
    public async Task GlobalSetup()
    {
        // path k solution rootu: ...\EUC.Assignment\tests\bin\...
        var root = Path.GetFullPath(
            Path.Combine(TestContext.CurrentContext.TestDirectory, "..", "..", "..", ".."));

        var serverProject = Path.Combine(root, "EUC.Assignment.Server");
        var webProject = Path.Combine(root, "EUC.Assignment.Web");

        _serverProcess = TestHost.StartDotnetProject(serverProject, "Test", "run --launch-profile test", ServerBaseUrl);
        _webProcess = TestHost.StartDotnetProject(webProject, "Development", "run", WebBaseUrl);

        await TestHost.WaitForReadyAsync($"{WebBaseUrl}/");
    }

    [OneTimeTearDown]
    public void GlobalTeardown()
    {
        TestHost.StopProcess(_webProcess);
        TestHost.StopProcess(_serverProcess);

        _webProcess?.Dispose();
        _serverProcess?.Dispose();
    }

    [Test]
    public async Task RegistrationForm_Submit_DownloadsJsonFile()
    {
        await Page.GotoAsync($"{WebBaseUrl}/registration");

        await Page.GetByLabel(new Regex("^First name")).FillAsync("TestFirstName");
        await Page.GetByLabel(new Regex("^Last name")).FillAsync("TestLastName");
        await Page.GetByLabel(new Regex("^Birth number")).FillAsync("8557034444");
        await Page.GetByLabel(new Regex("^Email")).FillAsync("test@test.com");
        await Page.GetByLabel(new Regex("^Nationality")).SelectOptionAsync(new[] { "CZ" });
        await Page.GetByLabel(new Regex("^GDPR Consent")).CheckAsync();

        var download = await Page.RunAndWaitForDownloadAsync(async () =>
        {
            await Page.GetByRole(AriaRole.Button, new() { Name = "Submit" }).ClickAsync();
        });

        Assert.That(download, Is.Not.Null);
        Assert.That(download.SuggestedFilename, Does.EndWith(".json"));

        await using var stream = await download.CreateReadStreamAsync();
        using var ms = new MemoryStream();
        await stream.CopyToAsync(ms);
        ms.Position = 0;

        var json = await JsonNode.ParseAsync(ms);
        Assert.That(json, Is.Not.Null);

        Assert.That((string?)json!["FirstName"], Is.EqualTo("TestFirstName"));
        Assert.That((string?)json["LastName"], Is.EqualTo("TestLastName"));
        Assert.That((string?)json["Email"], Is.EqualTo("test@test.com"));
    }
}
