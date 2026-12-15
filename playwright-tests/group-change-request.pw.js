const { test, expect } = require("@playwright/test");

async function login(page, role, userId) {
    await page.goto("/MockLogin");

    await page.locator("#role").selectOption(role);

    await page.getByRole("button", {
        name: "Show accounts"
    }).click();

    await page.locator("#userId").selectOption(userId);

    await page.getByRole("button", {
        name: "Continue as this user"
    }).click();
}

test("T-S15-01, T-S15-05, T-S15-07, T-S15-08: Submit and review group change request", async ({ page }) => {

    const reason = `Request to transfer to another group. Test ${Date.now()}`;

    await login(page, "Student", "1004");

    await page.getByRole("link", {
        name: "Group Change Request",
        exact: true
    }).click();

    await expect(page.locator("#requestReason")).toBeVisible();

    await page.locator("#requestReason").fill(reason);

    await page.getByRole("button", {
        name: "Submit",
        exact: true
    }).click();

    await expect(page.getByText(
        "Group change request submitted.",
        { exact: true }
    )).toBeVisible();

    const request = page.locator(".request-card")
        .filter({ hasText: reason });

    await expect(request).toBeVisible();

    await expect(request.getByText("Pending", {
        exact: true
    })).toBeVisible();

    await expect(page.getByText(
        "You already have a pending request. You can withdraw it below."
    )).toBeVisible();

    await expect(page.locator("#requestReason")).toHaveCount(0);

    await login(page, "Supervisor", "2002");

    await page.goto("/GroupChangeRequests/Review");

    await expect(page.getByText(reason, {
        exact: true
    })).toBeVisible();

    await expect(page.getByText(
        "Theo Williams",
        { exact: false }
    ).first()).toBeVisible();

    await login(page, "Student", "1004");

    await page.goto("/GroupChangeRequests/Index");

    await expect(page.locator(".request-card")
        .filter({ hasText: reason })).toBeVisible();

    await expect(page.locator(".request-card")
        .filter({ hasText: reason })
        .getByText("Pending", { exact: true })).toBeVisible();
});

test("T-S15-06: Supervisor accepts a group change request and transfers student", async ({ page }) => {

    const groupName = `Individual Test Group ${Date.now()}`;
    const projectName = "Individual Transfer Project";
    const projectSummary = "Testing automatic student transfer.";
    const notes = "Request accepted. Individual group approved.";

    await login(page, "Supervisor", "2002");

    await page.goto("/GroupChangeRequests/Review");

    const request = page.locator(".request-card").filter({
        has: page.getByRole("heading", {
            name: "Theo Williams",
            exact: true
        })
    });

    await expect(request).toHaveCount(1);
    await expect(request).toBeVisible();

    const reason = await request.locator(".request-text")
        .first().innerText();

    await request.locator('[name="targetGroupId"]')
        .selectOption("-1");

    await request.locator('[name="newGroupName"]')
        .fill(groupName);

    await request.locator('[name="newProjectName"]')
        .fill(projectName);

    await request.locator('[name="newProjectSummary"]')
        .fill(projectSummary);

    await request.locator('[name="notes"]')
        .fill(notes);

    await request.getByRole("button", {
        name: "Accept & Transfer",
        exact: true
    }).click();

    await expect(page.getByText(
        `Student successfully transferred to ${groupName}.`,
        { exact: true }
    )).toBeVisible();

    await expect(request).toHaveCount(0);

    await login(page, "Student", "1004");

    await page.goto("/GroupChangeRequests/Index");

    const acceptedRequest = page.locator(".request-card")
        .filter({ hasText: reason });

    await expect(acceptedRequest.getByText("Accepted", {
        exact: true
    })).toBeVisible();

    await expect(acceptedRequest.getByText(notes, {
        exact: true
    })).toBeVisible();

    await page.goto("/Students/Index");

    await expect(page.locator(".dashboard-group-title"))
        .toHaveText(groupName);

    await expect(page.locator("#projectHeading"))
        .toHaveText(projectName);

    await expect(page.locator(".dashboard-project"))
        .toContainText("Samir Ahmed");

    await expect(page.locator(".dashboard-members li"))
        .toHaveCount(1);

    await expect(page.locator(".dashboard-members"))
        .toContainText("Theo Williams");
});
