const { test, expect } = require("@playwright/test");

async function loginAsStudent(page, userId) {
    await page.goto("/MockLogin");
    await page.locator("#role").selectOption("Student");
    await page.getByRole("button", { name: "Show accounts" }).click();
    await expect(page.locator(`#userId option[value="${userId}"]`),
        `MockLogin should list student ${userId}`).toHaveCount(1);
    await page.locator("#userId").selectOption(userId);
    await page.getByRole("button", { name: "Continue as this user" }).click();
}

test("T-S13-11: Project roles are selected from a dropdown", async ({ page }) => {
    await loginAsStudent(page, "1010");
    await page.goto("/Groups/Create");

    await expect(page.locator("#createGroupForm"),
        "Student 1010 needs to be unassigned").toBeVisible();

    const member = page.locator("#selectedMembers .selected-member");
    await expect(member).toHaveCount(1);
    await member.getByRole("button", { name: "Add role", exact: true }).click();

    const role = member.locator("select[data-role]");
    await expect(role).toBeVisible();

    const developer = role.locator("option").filter({ hasText: /^\s*Developer\s*$/i });
    await expect(developer).toHaveCount(1);
    const roleValue = await developer.getAttribute("value");
    expect(roleValue).toBeTruthy();

    await role.selectOption(roleValue);
    await expect(role).toHaveValue(roleValue);
    await expect(member.locator("[data-role-badge]")).toHaveText(/^Role:\s*Developer$/i);
});

test("T-S12-07: Student dashboard displays the module name", async ({ page }) => {
    await loginAsStudent(page, "1028");
    await page.goto("/Students/Index");

    await expect(page.locator(".dashboard-group-title")).toHaveText("Code Mentors");
    await expect(page.locator(".dashboard-group"))
        .toContainText("Advanced Software Engineering");
});

test("T-S15-11: Request form prompts for a destination group", async ({ page }) => {
    await loginAsStudent(page, "1051");
    await page.goto("/GroupChangeRequests/Index");

    const reason = page.getByLabel("Reason", { exact: true });
    await expect(reason, "Student 1051 needs an active group and no pending request")
        .toBeVisible();
    await expect(reason).toHaveAttribute(
        "placeholder",
        /specify the group you wish to transfer to and your reason/i
    );
});

test("T-S13-13: Student can create an individual group", async ({ page }) => {
    await loginAsStudent(page, "1011");
    await page.goto("/Groups/Create");

    await expect(page.locator("#createGroupForm"),
        "Student 1011 needs to be unassigned").toBeVisible();

    const groupName = `Individual Playwright Group ${Date.now()}`;
    await page.getByLabel("Group Name", { exact: true }).fill(groupName);
    await page.getByLabel("Project Name", { exact: true }).fill("Individual project");
    await page.getByLabel("Project Summary", { exact: true }).fill("Individual group test.");

    const member = page.locator("#selectedMembers .selected-member");
    await expect(member).toHaveCount(1);
    const studentName = await member.locator("[data-name]").innerText();

    await member.getByRole("button", { name: "Add role", exact: true }).click();
    const role = await member.locator("select[data-role]").selectOption({ index: 1 });
    expect(role[0]).toBeTruthy();

    await page.locator("#supervisorSearch").fill("Samir");
    await page.locator("#supervisorResults")
        .getByRole("button", { name: "Add Samir Ahmed", exact: true }).click();
    await expect(page.locator("#supervisorId")).toHaveValue("2002");

    page.once("dialog", dialog => dialog.accept());
    await page.getByRole("button", { name: "Create Group", exact: true }).click();

    await expect(page.locator(".dashboard-group-title")).toHaveText(groupName);
    await page.reload();
    await expect(page.locator(".dashboard-group-title")).toHaveText(groupName);
    const members = page.locator(".dashboard-members li");
    await expect(members).toHaveCount(1);
    await expect(members.first()).toContainText(studentName);
});
