//using Microsoft.Playwright;
//using Xunit;

//namespace EngageTrack.Tests;

//public class NotificationPlaywrightTests
//{
//    [Fact]
//    public async Task TheoWilliams_SeesGitHubInactivityButNotJiraInactivity()
//    {
//        using var playwright = await Playwright.CreateAsync();

//        await using var browser = await playwright.Chromium.LaunchAsync(
//            new BrowserTypeLaunchOptions
//            {
//                Headless = true
//            });

//        var context = await browser.NewContextAsync(
//            new BrowserNewContextOptions
//            {
//                IgnoreHTTPSErrors = true
//            });

//        var page = await context.NewPageAsync();

//        await page.GotoAsync(
//            "https://localhost:7162/MockLogin?role=Student");

//        await page.Locator("#userId").SelectOptionAsync("1004");

//        await page.GetByRole(
//            AriaRole.Button,
//            new PageGetByRoleOptions
//            {
//                Name = "Continue as this user"
//            }).ClickAsync();

//        await page.GotoAsync(
//            "https://localhost:7162/Notifications");

//        await Assertions.Expect(
//            page.Locator("h2").First
//            ).ToContainTextAsync("Notifications");

//        await Assertions.Expect(
//            page.GetByText(
//                "GitHub: No recent activity recorded.",
//                new PageGetByTextOptions { Exact = true }
//            )).ToBeVisibleAsync();

//        await Assertions.Expect(
//            page.GetByText(
//                "Jira: No recent activity recorded.",
//                new PageGetByTextOptions { Exact = true }
//            )).ToHaveCountAsync(0);

//        await context.CloseAsync();
//    }
//}