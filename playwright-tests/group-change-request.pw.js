const { test, expect } = require("@playwright/test");

async function login(page, role, userId) {
    await page.goto("/MockLogin");
    await page.locator("#role").selectOption(role);
    await page.getByRole("button", { name: "Show accounts" }).click();
    await page.locator("#userId").selectOption(userId);
    await page.getByRole("button", { name: "Continue as this user" }).click();
}

function requestCard(page, reason) {
    return page.locator(".request-card").filter({ hasText: reason });
}

async function submitRequest(page, studentId, reason) {
    await login(page, "Student", studentId);
    await page.goto("/GroupChangeRequests/Index");

    const reasonField = page.locator("#requestReason");
    await expect(reasonField,
        `Student ${studentId} needs an active group and no pending request`).toBeVisible();
    const originalGroup = await page.getByLabel("Current Group", { exact: true }).inputValue();

    await reasonField.fill(reason);
    await page.getByRole("button", { name: "Submit", exact: true }).click();
    await expect(page.getByText("Group change request submitted.", { exact: true })).toBeVisible();
    await expect(requestCard(page, reason).getByText("Pending", { exact: true })).toBeVisible();
    return originalGroup;
}

async function openReview(page) {
    await login(page, "Supervisor", "2002");
    await page.goto("/GroupChangeRequests/Review");
}

test("T-S15-01, T-S15-05, T-S15-07, T-S15-08: Submit and review group change request", async ({ page }) => {
    const reason = `Request to transfer to another group. Test ${Date.now()}`;
    await submitRequest(page, "1004", reason);

    await expect(page.getByText("You already have a pending request. You can withdraw it below."))
        .toBeVisible();
    await expect(page.locator("#requestReason")).toHaveCount(0);

    await openReview(page);
    await expect(requestCard(page, reason)
        .getByRole("heading", { name: "Theo Williams", exact: true })).toBeVisible();

    await login(page, "Student", "1004");
    await page.goto("/GroupChangeRequests/Index");
    await expect(requestCard(page, reason).getByText("Pending", { exact: true })).toBeVisible();
});

test("T-S15-06: Supervisor accepts a group change request and transfers student", async ({ page }) => {
    const studentId = "1040";
    const groupName = `Individual Test Group ${Date.now()}`;
    const projectName = "Individual Transfer Project";
    const notes = "Request accepted. Individual group approved.";
    const reason = `Playwright individual transfer ${Date.now()}`;

    await submitRequest(page, studentId, reason);
    await openReview(page);

    const request = requestCard(page, reason);
    await expect(request).toHaveCount(1);
    await request.locator('[name="targetGroupId"]').selectOption("-1");
    await request.locator('[name="newGroupName"]').fill(groupName);
    await request.locator('[name="newProjectName"]').fill(projectName);
    await request.locator('[name="newProjectSummary"]').fill("Testing automatic student transfer.");
    await request.locator('[name="notes"]').fill(notes);

    await request.getByRole("button", { name: "Accept & Transfer", exact: true }).click();
    await expect(page.getByText(`Student successfully transferred to ${groupName}.`, { exact: true }))
        .toBeVisible();
    await expect(request).toHaveCount(0);

    await login(page, "Student", studentId);
    await page.goto("/GroupChangeRequests/Index");
    const acceptedRequest = requestCard(page, reason);
    await expect(acceptedRequest.getByText("Accepted", { exact: true })).toBeVisible();
    await expect(acceptedRequest.getByText(notes, { exact: true })).toBeVisible();

    await page.goto("/Students/Index");
    await expect(page.locator(".dashboard-group-title")).toHaveText(groupName);
    await expect(page.locator("#projectHeading")).toHaveText(projectName);
    await expect(page.locator(".dashboard-project")).toContainText("Samir Ahmed");
    await expect(page.locator(".dashboard-members li")).toHaveCount(1);
    await expect(page.locator(".dashboard-members")).toContainText("Sam Taylor");
});

test("T-S15-06b: Acceptance transfers a student into an existing group", async ({ page }) => {
    const studentId = "1026";
    const destinationId = "4008";
    const destinationName = "Event Horizon";
    const reason = `Playwright existing-group transfer ${Date.now()}`;

    const originalGroup = await submitRequest(page, studentId, reason);
    expect(originalGroup).toBe("Travel Smart");
    await openReview(page);

    const reviewEntry = requestCard(page, reason);
    await expect(reviewEntry).toHaveCount(1);
    const destination = reviewEntry.locator('select[name="targetGroupId"]');
    await expect(destination.locator(`option[value="${destinationId}"]`),
        "Event Horizon needs a free place in the test database").toHaveCount(1);
    await destination.selectOption(destinationId);

    await reviewEntry.getByRole("button", { name: "Accept & Transfer", exact: true }).click();
    await expect(page.getByText(`Student successfully transferred to ${destinationName}.`, { exact: true }))
        .toBeVisible();
    await expect(reviewEntry).toHaveCount(0);

    await login(page, "Student", studentId);
    await page.goto("/GroupChangeRequests/Index");
    await expect(requestCard(page, reason).getByText("Accepted", { exact: true })).toBeVisible();

    await page.goto("/Students/Index");
    await expect(page.locator(".dashboard-group-title")).toHaveText(destinationName);
    await page.reload();
    await expect(page.locator(".dashboard-group-title")).toHaveText(destinationName);
});
