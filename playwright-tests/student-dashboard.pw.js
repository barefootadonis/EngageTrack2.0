const { test, expect } = require("@playwright/test");

async function login(page, role, userId) {
    await page.goto("/MockLogin");

    await page.locator("#role").selectOption(role);
    await page.getByRole("button", { name: "Show accounts" }).click();

    await page.locator("#userId").selectOption(userId);
    await page.getByRole("button", {
        name: "Continue as this user"
    }).click();
}

test("T-S12-01, T-S12-04, T-S12-05, T-S14-04: Student views assigned group details", async ({ page }) => {

    await login(page, "Student", "1004");

    await expect(page).toHaveURL(/\/Students(?:\/Index)?\/?$/);

    await expect(page.locator("#dashboardTitle"))
        .toContainText("Theo Williams");

    await expect(page.locator(".dashboard-group-title"))
        .toHaveText("Access for All");

    await expect(page.locator("#groupMembersHeading"))
        .toBeVisible();

    await expect(page.locator(".dashboard-members"))
        .toContainText("Theo Williams");

    await expect(page.locator(".dashboard-members"))
        .toContainText("Aisha Khan");

    await expect(page.locator(".dashboard-members"))
        .toContainText("Oliver James");

    await expect(page.locator("#projectHeading"))
        .toHaveText("Accessible Campus Map");

    await expect(page.locator(".dashboard-project"))
        .toContainText("Creating an accessible map of campus facilities and routes.");

    await expect(page.locator(".dashboard-project"))
        .toContainText("Samir Ahmed");
});

test("T-S12-02, T-S12-06: Supervisor cannot access student dashboard", async ({ page }) => {

    await login(page, "Supervisor", "2002");

    const response = await page.goto("/Students/Index");

    const accessDenied =
        [401, 403, 404].includes(response.status()) ||
        /login|accessdenied/i.test(page.url());

    expect(accessDenied).toBe(true);

    await expect(page.locator("#dashboardTitle"))
        .not.toBeVisible();
});

test("T-S12-03: Student without a group sees empty dashboard", async ({ page }) => {

    await login(page, "Student", "1007");

    await expect(page.locator("#dashboardTitle"))
        .toContainText("Priya Shah");

    await expect(page.getByText("No active groups"))
        .toBeVisible();

    await expect(page.getByRole("link", { name: "Create Group" }))
        .toBeVisible();

    await expect(page.locator(".dashboard-group"))
        .toHaveCount(0);
});
