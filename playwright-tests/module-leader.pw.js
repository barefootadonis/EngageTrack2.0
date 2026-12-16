const { test, expect } = require("@playwright/test");

async function loginAsModuleLeader(page) {
    await page.goto("/MockLogin");
    await page.locator("#role").selectOption("ModuleLeader");
    await page.getByRole("button", { name: "Show accounts" }).click();
    await page.locator("#userId").selectOption("3001");
    await page.getByRole("button", { name: "Continue as this user" }).click();

    await expect(page).toHaveURL(/\/ModuleLeader(?:\/Index)?\/?(?:[?#].*)?$/i);
    await expect(page.getByRole("heading", { name: "Module Leader Dashboard" })).toBeVisible();
}

test("T-S13-09: Module leader cannot see Create Group button", async ({ page }) => {
    await loginAsModuleLeader(page);

    await expect(page.getByRole("link", { name: /create (new )?group/i })).toHaveCount(0);
    await expect(page.getByRole("button", { name: /create (new )?group/i })).toHaveCount(0);
    await expect(page.locator('a[href*="/Groups/Create" i]')).toHaveCount(0);
});

test("T-S13-10: Module leader cannot access group creation URL", async ({ page }) => {
    await loginAsModuleLeader(page);

    const response = await page.goto("/Groups/Create");
    const accessDenied = [401, 403, 404].includes(response?.status()) ||
        /\/Account\/(?:Login|AccessDenied)(?:[/?#]|$)/i.test(page.url());

    expect(accessDenied, `Expected access denied, received ${response?.status()} at ${page.url()}`)
        .toBe(true);
    await expect(page.locator("#createGroupForm")).not.toBeVisible();
});
