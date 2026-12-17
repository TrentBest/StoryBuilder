using System.Diagnostics;
using StoryBuilder.Core.Models;
using System.Net;
using System.Net.Sockets;
using Microsoft.Playwright;
using Xunit;

namespace StoryBuilder.WebDemo.BrowserTests;

public sealed class HostWorkspaceBrowserTests
{
    [Fact]
    public async Task ManuscriptSurvivesBrowserReloadAndWebHostRestart()
    {
        var repositoryRoot = FindRepositoryRoot();
        var appDll = Path.Combine(repositoryRoot, "samples", "StoryBuilder.WebDemo", "bin", "Release", "net10.0", "StoryBuilder.WebDemo.dll");
        Assert.True(File.Exists(appDll), $"WebDemo build output was not found: {appDll}");

        var workspacePath = Path.Combine(Path.GetTempPath(), $"storybuilder-browser-{Guid.NewGuid():N}");
        Directory.CreateDirectory(workspacePath);
        var port = GetFreePort();
        var address = $"http://127.0.0.1:{port}";
        Process? host = null;

        try
        {
            using var playwright = await Playwright.CreateAsync();
            await using var browser = await playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions { Headless = true });
            var page = await browser.NewPageAsync();
            page.SetDefaultTimeout(10_000);

            host = StartHost(appDll, repositoryRoot, workspacePath, address);
            await NavigateWhenReadyAsync(page, $"{address}/book");

            const string manuscriptTitle = "Browser persistence proof";
            const string sectionTitle = "A stable chapter";
            const string manuscriptText = "This text must survive a real browser reload and a host process restart.";

            await page.GetByLabel("New book title").FillAsync(manuscriptTitle);
            await page.GetByRole(AriaRole.Button, new() { Name = "Create book" }).ClickAsync();
            var manuscriptId = await page.Locator(".workbench-grid .panel").First
                .Locator(".list-item").First.Locator("span").Nth(1).InnerTextAsync();
            Assert.False(string.IsNullOrWhiteSpace(manuscriptId));
            await page.GetByLabel("Section title").FillAsync(sectionTitle);
            await page.GetByRole(AriaRole.Button, new() { Name = "Add section" }).ClickAsync();
            await page.GetByLabel("Actual manuscript text").FillAsync(manuscriptText);
            await page.GetByRole(AriaRole.Button, new() { Name = "Save and refresh product preview" }).ClickAsync();
            await WaitForHostContentAsync(workspacePath, manuscriptTitle, sectionTitle, manuscriptText);
            Assert.True(File.Exists(Path.Combine(workspacePath, "bundle-0000000000000001.sbwa")));
            Assert.False(File.Exists(Path.Combine(workspacePath, "bundle-0000000000000001.sbws")));

            await ExpectWorkspaceContentAsync(page, manuscriptTitle, manuscriptId, sectionTitle, manuscriptText);

            await page.ReloadAsync(new PageReloadOptions { WaitUntil = WaitUntilState.DOMContentLoaded });
            await ExpectWorkspaceContentAsync(page, manuscriptTitle, manuscriptId, sectionTitle, manuscriptText);

            StopHost(host);
            host = StartHost(appDll, repositoryRoot, workspacePath, address);
            await NavigateWhenReadyAsync(page, $"{address}/book");
            await ExpectWorkspaceContentAsync(page, manuscriptTitle, manuscriptId, sectionTitle, manuscriptText);
        }
        finally
        {
            if (host is not null)
                StopHost(host);
            try { Directory.Delete(workspacePath, recursive: true); }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
        }
    }


    [Fact]
    public async Task BrowserStorageDenialIsVisibleAndExplicitFreshStartStillSavesToHost()
    {
        var repositoryRoot = FindRepositoryRoot();
        var appDll = Path.Combine(repositoryRoot, "samples", "StoryBuilder.WebDemo", "bin", "Release", "net10.0", "StoryBuilder.WebDemo.dll");
        Assert.True(File.Exists(appDll), $"WebDemo build output was not found: {appDll}");

        var workspacePath = Path.Combine(Path.GetTempPath(), $"storybuilder-denied-storage-{Guid.NewGuid():N}");
        Directory.CreateDirectory(workspacePath);
        var address = $"http://127.0.0.1:{GetFreePort()}";
        Process? host = null;

        try
        {
            using var playwright = await Playwright.CreateAsync();
            await using var browser = await playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions { Headless = true });
            await using var context = await browser.NewContextAsync();
            await context.AddInitScriptAsync("Object.defineProperty(window, 'localStorage', { configurable: true, get() { throw new DOMException('Access denied', 'SecurityError'); } });");
            var page = await context.NewPageAsync();
            page.SetDefaultTimeout(10_000);

            host = StartHost(appDll, repositoryRoot, workspacePath, address);
            await NavigateUntilLoadErrorAsync(page, $"{address}/book");

            await page.GetByRole(AriaRole.Button, new() { Name = "Discard unreadable save and start fresh" }).ClickAsync();
            await page.WaitForFunctionAsync(
                "() => (document.querySelector('.persist-banner')?.textContent ?? '').includes('saved to host storage, but the legacy browser snapshot could not be cleared')",
                null,
                new PageWaitForFunctionOptions { Timeout = 15_000 });

            Assert.True(File.Exists(Path.Combine(workspacePath, "bundle-0000000000000001.sbwa")));
        }
        finally
        {
            if (host is not null)
                StopHost(host);
            try { Directory.Delete(workspacePath, recursive: true); }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
        }
    }

    [Fact]
    public async Task StoryForgeTemporalArchiveSurvivesBrowserReloadAndHostRestart()
    {
        var repositoryRoot = FindRepositoryRoot();
        var appDll = Path.Combine(repositoryRoot, "samples", "StoryBuilder.WebDemo", "bin", "Release", "net10.0", "StoryBuilder.WebDemo.dll");
        Assert.True(File.Exists(appDll), $"WebDemo build output was not found: {appDll}");

        var workspacePath = Path.Combine(Path.GetTempPath(), $"storybuilder-story-forge-{Guid.NewGuid():N}");
        Directory.CreateDirectory(workspacePath);
        var address = $"http://127.0.0.1:{GetFreePort()}";
        Process? host = null;

        try
        {
            using var playwright = await Playwright.CreateAsync();
            await using var browser = await playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions { Headless = true });
            var page = await browser.NewPageAsync();
            page.SetDefaultTimeout(10_000);

            host = StartHost(appDll, repositoryRoot, workspacePath, address);
            await NavigateWhenReadyAsync(page, $"{address}/story-forge");

            await page.GetByLabel("Timeline name").FillAsync("Relay History");
            await page.GetByLabel("Unit").FillAsync("year");
            await page.GetByLabel("Major tick interval").FillAsync("1");
            await page.GetByRole(AriaRole.Button, new() { Name = "Create timeline" }).ClickAsync();

            const string eventTitle = "The first signal";
            const string factValue = "Relay watch";
            await page.GetByLabel("Event title").FillAsync(eventTitle);
            await page.GetByLabel("Story-time coordinate", new PageGetByLabelOptions { Exact = true }).FillAsync("42");
            await page.GetByLabel("Participant / entity ID").FillAsync("mara");
            await page.GetByLabel("Description", new PageGetByLabelOptions { Exact = true }).FillAsync("A signal arrives beyond the relay.");
            await page.GetByRole(AriaRole.Button, new() { Name = "Record event" }).ClickAsync();

            await page.GetByLabel("Entity ID", new PageGetByLabelOptions { Exact = true }).FillAsync("mara");
            await page.GetByLabel("Property").FillAsync("assignment");
            await page.GetByLabel("Value").FillAsync(factValue);
            await page.GetByLabel("Valid from").FillAsync("40");
            await page.GetByLabel("Valid until (exclusive)").FillAsync("50");
            await page.GetByRole(AriaRole.Button, new() { Name = "Record state fact" }).ClickAsync();

            await page.GetByLabel("At story-time coordinate").FillAsync("42");
            await page.GetByLabel("Focus entity (optional)").FillAsync("mara");
            await page.GetByRole(AriaRole.Button, new() { Name = "Query temporal archive" }).ClickAsync();
            await page.GetByText(eventTitle, new PageGetByTextOptions { Exact = true }).First.WaitForAsync();
            await page.Locator(".result-panel .list-item").Filter(new LocatorFilterOptions { HasText = factValue }).First.WaitForAsync();
            await WaitForStoryForgeArchiveAsync(workspacePath, eventTitle, factValue);

            await page.ReloadAsync(new PageReloadOptions { WaitUntil = WaitUntilState.DOMContentLoaded });
            await page.GetByText(eventTitle, new PageGetByTextOptions { Exact = true }).First.WaitForAsync();
            await page.Locator(".list-item").Filter(new LocatorFilterOptions { HasText = factValue }).First.WaitForAsync();
            await page.GetByRole(AriaRole.Button, new() { Name = "Query temporal archive" }).ClickAsync();
            var reloadQuery = page.Locator(".result-panel");
            await reloadQuery.GetByText(eventTitle, new LocatorGetByTextOptions { Exact = true }).WaitForAsync();
            await reloadQuery.Locator(".list-item").Filter(new LocatorFilterOptions { HasText = factValue }).First.WaitForAsync();

            StopHost(host);
            host = StartHost(appDll, repositoryRoot, workspacePath, address);
            await NavigateWhenReadyAsync(page, $"{address}/story-forge");
            await page.GetByText(eventTitle, new PageGetByTextOptions { Exact = true }).First.WaitForAsync();
            await page.Locator(".list-item").Filter(new LocatorFilterOptions { HasText = factValue }).First.WaitForAsync();
            await page.GetByRole(AriaRole.Button, new() { Name = "Query temporal archive" }).ClickAsync();
            var restartQuery = page.Locator(".result-panel");
            await restartQuery.GetByText(eventTitle, new LocatorGetByTextOptions { Exact = true }).WaitForAsync();
            await restartQuery.Locator(".list-item").Filter(new LocatorFilterOptions { HasText = factValue }).First.WaitForAsync();
        }
        finally
        {
            if (host is not null)
                StopHost(host);
            try { Directory.Delete(workspacePath, recursive: true); }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
        }
    }

    [Fact]
    public async Task CampaignJournalAdjudicationAndInterventionSurviveBrowserReloadAndHostRestart()
    {
        var repositoryRoot = FindRepositoryRoot();
        var appDll = Path.Combine(repositoryRoot, "samples", "StoryBuilder.WebDemo", "bin", "Release", "net10.0", "StoryBuilder.WebDemo.dll");
        Assert.True(File.Exists(appDll), $"WebDemo build output was not found: {appDll}");

        var workspacePath = Path.Combine(Path.GetTempPath(), $"storybuilder-campaign-browser-{Guid.NewGuid():N}");
        Directory.CreateDirectory(workspacePath);
        var address = $"http://127.0.0.1:{GetFreePort()}";
        Process? host = null;

        try
        {
            using var playwright = await Playwright.CreateAsync();
            await using var browser = await playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions { Headless = true });
            var page = await browser.NewPageAsync();
            var browserErrors = new List<string>();
            page.PageError += (_, error) => browserErrors.Add(error);
            page.SetDefaultTimeout(10_000);

            host = StartHost(appDll, repositoryRoot, workspacePath, address);
            await NavigateWhenReadyAsync(page, $"{address}/campaigns");

            await page.GetByLabel("Campaign name").FillAsync("The North Gate");
            await page.WaitForFunctionAsync(
                "() => [...document.querySelectorAll('button')].some(button => button.textContent?.trim() === 'Create campaign' && !button.disabled)");
            await page.GetByRole(AriaRole.Button, new() { Name = "Create campaign" }).ClickAsync();

            await page.GetByLabel("What did the participant choose?").FillAsync("Mara questions the keeper.");
            await page.GetByRole(AriaRole.Button, new() { Name = "Record participant choice" }).ClickAsync();

            await page.GetByLabel("Session title").FillAsync("The first watch");
            await page.GetByRole(AriaRole.Button, new() { Name = "Schedule session for selected campaign" }).ClickAsync();
            await page.GetByRole(AriaRole.Button, new() { Name = "Mark prepared" }).ClickAsync();
            await page.GetByRole(AriaRole.Button, new() { Name = "Start session" }).ClickAsync();

            const string journalText = "The keeper recognized the crest.";
            await page.GetByLabel("Recorded by").FillAsync("Mara");
            await page.GetByLabel("What happened?").FillAsync(journalText);
            await page.GetByRole(AriaRole.Button, new() { Name = "Append journal entry" }).ClickAsync();

            const string adjudicationRationale = "The question is deferred until the archive is examined.";
            await page.Locator(".field").Filter(new LocatorFilterOptions { HasText = "Decision" }).Locator("select").SelectOptionAsync("Deferred");
            await page.Locator(".field").Filter(new LocatorFilterOptions { HasText = "Private GM rationale" }).Locator("textarea").FillAsync(adjudicationRationale);
            await page.GetByRole(AriaRole.Button, new() { Name = "Record GM decision" }).ClickAsync();
            await page.GetByText("GM decision appended. The participant proposal itself remains unchanged.", new PageGetByTextOptions { Exact = true }).WaitForAsync();
            Assert.Empty(browserErrors);
            await WaitForCampaignAdjudicationAsync(workspacePath, adjudicationRationale);

            const string interventionRationale = "Pause play while the table checks in.";
            await page.Locator(".field").Filter(new LocatorFilterOptions { HasText = "Intervention kind" }).Locator("select").SelectOptionAsync("SafetyPause");
            await page.Locator(".field").Filter(new LocatorFilterOptions { HasText = "Private rationale" }).Locator("textarea").FillAsync(interventionRationale);
            await page.GetByRole(AriaRole.Button, new() { Name = "Record GM intervention" }).ClickAsync();

            await page.GetByText(journalText, new PageGetByTextOptions { Exact = true }).WaitForAsync();
            await page.GetByText($"Private rationale: {adjudicationRationale}", new PageGetByTextOptions { Exact = true }).WaitForAsync();
            await page.GetByText($"Private rationale: {interventionRationale}", new PageGetByTextOptions { Exact = true }).WaitForAsync();
            await WaitForCampaignOperationsAsync(
                workspacePath, "The North Gate", journalText, adjudicationRationale, interventionRationale);

            var repository = new StoryBuilder.Persistence.LocalStoryWorkspaceRepository(workspacePath);
            var saved = await repository.LoadAuthoringAsync(1);
            var savedWorkspace = saved!.Session!.Workspace;
            Assert.Equal(CampaignSessionStatus.InProgress, Assert.Single(savedWorkspace.CampaignSessions).Status);
            Assert.Equal(journalText, Assert.Single(savedWorkspace.CampaignSessionJournal).Narrative);
            Assert.Equal(ParticipantActionDecisionKind.Deferred,
                Assert.Single(savedWorkspace.ParticipantActionAdjudications).Decision);
            Assert.Equal(interventionRationale,
                Assert.Single(savedWorkspace.GameMasterInterventions).PrivateRationale);

            await page.ReloadAsync(new PageReloadOptions { WaitUntil = WaitUntilState.DOMContentLoaded });
            await page.GetByText(journalText, new PageGetByTextOptions { Exact = true }).WaitForAsync();
            await page.GetByText($"Private rationale: {adjudicationRationale}", new PageGetByTextOptions { Exact = true }).WaitForAsync();
            await page.GetByText($"Private rationale: {interventionRationale}", new PageGetByTextOptions { Exact = true }).WaitForAsync();

            StopHost(host);
            host = StartHost(appDll, repositoryRoot, workspacePath, address);
            await NavigateWhenReadyAsync(page, $"{address}/campaigns");
            await page.GetByText(journalText, new PageGetByTextOptions { Exact = true }).WaitForAsync();
            await page.GetByText($"Private rationale: {adjudicationRationale}", new PageGetByTextOptions { Exact = true }).WaitForAsync();
            await page.GetByText($"Private rationale: {interventionRationale}", new PageGetByTextOptions { Exact = true }).WaitForAsync();
        }
        finally
        {
            if (host is not null)
                StopHost(host);
            try { Directory.Delete(workspacePath, recursive: true); }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
        }
    }

    private static async Task WaitForCampaignAdjudicationAsync(string workspacePath, string rationale)
    {
        var repository = new StoryBuilder.Persistence.LocalStoryWorkspaceRepository(workspacePath);
        var deadline = DateTime.UtcNow.AddSeconds(15);
        while (DateTime.UtcNow < deadline)
        {
            var snapshot = await repository.LoadAuthoringAsync(1);
            if (snapshot?.Session?.Workspace.ParticipantActionAdjudications.Any(item => item.Rationale == rationale) == true)
                return;

            await Task.Delay(100);
        }

        throw new TimeoutException("The GM decision handler reported success, but the adjudication was not persisted to the host workspace.");
    }

    private static async Task WaitForCampaignOperationsAsync(
        string workspacePath,
        string campaignName,
        string journalText,
        string adjudicationRationale,
        string interventionRationale)
    {
        var repository = new StoryBuilder.Persistence.LocalStoryWorkspaceRepository(workspacePath);
        var deadline = DateTime.UtcNow.AddSeconds(15);
        while (DateTime.UtcNow < deadline)
        {
            var snapshot = await repository.LoadAuthoringAsync(1);
            var workspace = snapshot?.Session?.Workspace;
            if (workspace is not null &&
                workspace.Campaigns.Any(item => item.Name == campaignName) &&
                workspace.CampaignSessionJournal.Any(item => item.Narrative == journalText) &&
                workspace.ParticipantActionAdjudications.Any(item => item.Rationale == adjudicationRationale) &&
                workspace.GameMasterInterventions.Any(item => item.PrivateRationale == interventionRationale))
                return;

            await Task.Delay(100);
        }

        throw new TimeoutException("Campaign journal, adjudication, and intervention records were not persisted to the host workspace.");
    }

    private static async Task ExpectWorkspaceContentAsync(IPage page, string title, string manuscriptId, string section, string body)
    {
        await page.GetByRole(AriaRole.Heading, new() { Name = title }).WaitForAsync();
        await page.GetByText(manuscriptId, new PageGetByTextOptions { Exact = true }).WaitForAsync();
        await page.GetByRole(AriaRole.Heading, new() { Name = section }).WaitForAsync();
        await page.GetByText(body, new PageGetByTextOptions { Exact = true }).WaitForAsync();
    }

    private static async Task WaitForStoryForgeArchiveAsync(
        string workspacePath,
        string eventTitle,
        string stateValue)
    {
        var repository = new StoryBuilder.Persistence.LocalStoryWorkspaceRepository(workspacePath);
        var deadline = DateTime.UtcNow.AddSeconds(15);
        while (DateTime.UtcNow < deadline)
        {
            var snapshot = await repository.LoadAuthoringAsync(1);
            var storyEvent = snapshot?.StoryForge.Events.FirstOrDefault(item => item.Title == eventTitle);
            if (storyEvent is not null &&
                storyEvent.Provenance.Any(item => item.SourceId == "captains-log-01") &&
                snapshot!.StoryForge.StateFacts.Any(item => item.Value == stateValue))
                return;

            await Task.Delay(100);
        }

        throw new TimeoutException(
            "The host authoring snapshot did not contain the Story Forge event and state fact after save.");
    }

    private static async Task WaitForHostContentAsync(
        string workspacePath,
        string manuscriptTitle,
        string sectionTitle,
        string manuscriptText)
    {
        var repository = new StoryBuilder.Persistence.LocalStoryWorkspaceRepository(workspacePath);
        var deadline = DateTime.UtcNow.AddSeconds(15);
        while (DateTime.UtcNow < deadline)
        {
            var snapshot = await repository.LoadAuthoringAsync(1);
            var session = snapshot?.Session;
            var manuscript = session?.Workspace.Manuscripts
                .FirstOrDefault(item => item.Title == manuscriptTitle);
            var section = manuscript?.Sections
                .FirstOrDefault(item => item.Title == sectionTitle);
            if (section?.Body == manuscriptText)
                return;

            await Task.Delay(100);
        }

        throw new TimeoutException(
            "The host workspace did not contain the saved manuscript text after the browser save completed.");
    }


    private static async Task NavigateUntilLoadErrorAsync(IPage page, string address)
    {
        Exception? lastError = null;
        for (var attempt = 0; attempt < 30; attempt++)
        {
            try
            {
                await page.GotoAsync(address, new PageGotoOptions
                {
                    WaitUntil = WaitUntilState.DOMContentLoaded,
                    Timeout = 2_000
                });
                await page.WaitForFunctionAsync(
                    "() => (document.querySelector('.persist-banner')?.textContent ?? '').includes('could not be loaded and has been left untouched')",
                    null,
                    new PageWaitForFunctionOptions { Timeout = 5_000 });
                return;
            }
            catch (PlaywrightException ex)
            {
                lastError = ex;
                await Task.Delay(500);
            }
        }

        throw new InvalidOperationException($"WebDemo did not reach the expected storage-denied state at {address}.", lastError);
    }

    private static async Task NavigateWhenReadyAsync(IPage page, string address)
    {
        Exception? lastError = null;
        for (var attempt = 0; attempt < 30; attempt++)
        {
            try
            {
                await page.GotoAsync(address, new PageGotoOptions
                {
                    WaitUntil = WaitUntilState.DOMContentLoaded,
                    Timeout = 2_000
                });
                await page.WaitForFunctionAsync(
                    "() => { const text = document.querySelector('.persist-banner')?.textContent ?? ''; return text.includes('Host workspace autosave is ready') || text.includes('Saved on host'); }",
                    null,
                    new PageWaitForFunctionOptions { Timeout = 10_000 });
                return;
            }
            catch (PlaywrightException ex)
            {
                lastError = ex;
                await Task.Delay(500);
            }
        }

        throw new InvalidOperationException($"WebDemo did not become ready at {address}.", lastError);
    }

    private static Process StartHost(string appDll, string repositoryRoot, string workspacePath, string address)
    {
        var start = new ProcessStartInfo("dotnet")
        {
            WorkingDirectory = repositoryRoot,
            UseShellExecute = false
        };
        start.ArgumentList.Add(appDll);
        start.Environment["ASPNETCORE_ENVIRONMENT"] = "Development";
        start.Environment["ASPNETCORE_URLS"] = address;
        start.Environment["StoryBuilder__Workspaces__StoragePath"] = workspacePath;

        var process = Process.Start(start) ?? throw new InvalidOperationException("Could not start the StoryBuilder WebDemo host.");
        return process;
    }

    private static void StopHost(Process process)
    {
        if (process.HasExited)
        {
            process.Dispose();
            return;
        }

        process.Kill(entireProcessTree: true);
        if (!process.WaitForExit(10_000))
            throw new TimeoutException("StoryBuilder WebDemo host did not stop.");
        process.Dispose();
    }

    private static int GetFreePort()
    {
        using var listener = new TcpListener(IPAddress.Loopback, 0);
        listener.Start();
        return ((IPEndPoint)listener.LocalEndpoint).Port;
    }

    private static string FindRepositoryRoot()
    {
        foreach (var start in new[] { Directory.GetCurrentDirectory(), AppContext.BaseDirectory })
        {
            var directory = new DirectoryInfo(start);
            while (directory is not null)
            {
                if (Directory.Exists(Path.Combine(directory.FullName, "samples", "StoryBuilder.WebDemo")))
                    return directory.FullName;
                directory = directory.Parent;
            }
        }

        throw new DirectoryNotFoundException("Could not locate the StoryBuilder repository root.");
    }
}
