const { test, expect } = require("@playwright/test");

async function showAccounts(page, role) {
    await page.goto("/MockLogin");
    await page.locator("#role").selectOption(role);
    await page.getByRole("button", { name: "Show accounts" }).click();
}

async function continueAs(page, userId) {
    await page.locator("#userId").selectOption(userId);
    await page.getByRole("button", { name: "Continue as this user" }).click();
}

test("T-S12-01, T-S12-04, T-S12-05, T-S14-04: Student views assigned group details", async ({ page }) => {
    await showAccounts(page, "Student");

    const expectedMembers = [];
    for (const userId of ["1004", "1005", "1006"]) {
        const option = page.locator(`#userId option[value="${userId}"]`);
        await expect(option).toHaveCount(1);
        const label = await option.innerText();
        expectedMembers.push(
            label.replace(/\s*[\u2013\u2014-]\s*ID\s+\d+\s*$/i, "").trim()
        );
    }

    await continueAs(page, "1004");

    await expect(page).toHaveURL(/\/Students(?:\/Index)?\/?$/i);
    await expect(page.locator("#dashboardTitle")).toContainText("Theo Williams");
    await expect(page.locator(".dashboard-group-title")).toHaveText("Access for All");
    await expect(page.locator("#groupMembersHeading")).toBeVisible();

    const members = page.locator(".dashboard-members li");
    await expect(members).toHaveCount(expectedMembers.length);
    for (const name of expectedMembers) {
        await expect(members.filter({
            has: page.getByText(name, { exact: true })
        })).toHaveCount(1);
    }

    await expect(page.locator("#projectHeading")).toHaveText("Accessible Campus Map");
    await expect(page.locator(".dashboard-project"))
        .toContainText("Creating an accessible map of campus facilities and routes.");
    await expect(page.locator(".dashboard-project")).toContainText("Samir Ahmed");
});

test("T-S12-02, T-S12-06: Supervisor cannot access student dashboard", async ({ page }) => {
    await showAccounts(page, "Supervisor");
    await continueAs(page, "2002");
    await expect(page).toHaveURL(/\/Supervisor(?:\/Index)?\/?$/i);

    const response = await page.goto("/Students/Index");
    const accessDenied = [401, 403, 404].includes(response?.status()) ||
        /\/Account\/(?:Login|AccessDenied)(?:[/?#]|$)/i.test(page.url());

    expect(accessDenied, `Expected access denied, received ${response?.status()} at ${page.url()}`)
        .toBe(true);
    await expect(page.locator("#dashboardTitle")).not.toBeVisible();
});

test("T-S12-03: Student without a group sees empty dashboard", async ({ page }) => {
    await showAccounts(page, "Student");
    await continueAs(page, "1007");

    await expect(page.locator("#dashboardTitle")).toContainText("Priya Shah");
    await expect(page.getByText("No active groups")).toBeVisible();
    await expect(page.getByRole("link", { name: "Create Group" })).toBeVisible();
    await expect(page.locator(".dashboard-group")).toHaveCount(0);
});
