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

test("T-S13-02, T-S13-03, T-S13-06, T-S13-07, T-S13-08: Supervisor creates a group and students view it", async ({ page }) => {

    const groupName = `Test Group ${Date.now()}`;
    const projectName = "Playwright Test Project";
    const projectSummary = "Group creation end-to-end testing.";

    await login(page, "Supervisor", "2002");

    await page.getByRole("link", {
        name: "Create New Group"
    }).click();

    await expect(page.locator("#createGroupForm")).toBeVisible();

    await page.locator("#groupName").fill(groupName);
    await page.locator("#projectName").fill(projectName);
    await page.locator("#projectSummary").fill(projectSummary);

    const availableStudents = await page.locator("#studentOptions")
        .evaluate(template => {
            return Array.from(template.content.children).map(student => ({
                id: student.dataset.personId,
                name: student.dataset.name,
                email: student.dataset.email
            }));
        });

    expect(availableStudents.length).toBeGreaterThanOrEqual(2);

    const selectedStudents = availableStudents.slice(0, 2);

    for (const student of selectedStudents) {

        await page.locator("#memberSearch").fill(student.email);

        await page.locator("#memberResults")
            .getByRole("button", {
                name: `Add ${student.name}`,
                exact: true
            }).click();

        const member = page.locator(".selected-member")
            .filter({ hasText: student.email });

        await expect(member).toBeVisible();

        await member.getByRole("button", {
            name: "Add role"
        }).click();

        await member.locator("[data-role]")
            .selectOption({ label: "Developer" });
    }

    await expect(page.locator("#memberCount"))
        .toHaveText("2 of 5 members added");

    if (await page.locator("#supervisorId").inputValue() !== "2002") {

        await page.locator("#supervisorSearch").fill("Samir");

        await page.locator("#supervisorResults")
            .getByRole("button", {
                name: "Add Samir Ahmed"
            }).click();
    }

    await expect(page.locator("#supervisorId")).toHaveValue("2002");

    let startTime;

    page.once("dialog", async dialog => {
        startTime = performance.now();
        await dialog.accept();
    });

    await page.getByRole("button", {
        name: "Create Group",
        exact: true
    }).click();

    await expect(page.getByText(
        `Group '${groupName}' was created.`,
        { exact: true }
    )).toBeVisible();

    const responseTime = performance.now() - startTime;

    console.log(`Group creation confirmation: ${responseTime.toFixed(2)} ms`);

    expect(responseTime).toBeLessThanOrEqual(2000);

    await expect(page.getByRole("cell", {
        name: groupName,
        exact: true
    })).toBeVisible();

    for (const student of selectedStudents) {

        await login(page, "Student", student.id);

        await expect(page.locator("#dashboardTitle"))
            .toContainText(student.name);

        await expect(page.locator(".dashboard-group-title"))
            .toHaveText(groupName);

        await expect(page.locator("#projectHeading"))
            .toHaveText(projectName);

        await expect(page.locator(".dashboard-project"))
            .toContainText(projectSummary);

        await expect(page.locator(".dashboard-project"))
            .toContainText("Samir Ahmed");
    }
});

test("T-S14-03: Supervisor removes a group member", async ({ page }) => {

    await login(page, "Supervisor", "2002");

    await page.goto("/Supervisor/Index");

    const testGroup = page.getByRole("row").filter({
        has: page.getByRole("cell", {
            name: /^Test Group \d+$/
        })
    }).first();

    await expect(testGroup).toBeVisible();

    await testGroup.getByRole("link", {
        name: "View Details",
        exact: true
    }).click();

    const members = page.locator(
        '[aria-labelledby="groupMembersHeading"] .dashboard-members li'
    );

    const originalCount = await members.count();

    expect(originalCount).toBeGreaterThanOrEqual(2);

    await page.getByRole("link", {
        name: "Edit Group Details"
    }).click();

    const member = page.locator("#editMembers li").last();

    const removedName = await member.locator("strong").innerText();

    const removedEmail = await member
        .locator('[data-field="Email"]')
        .inputValue();

    await member.locator("[data-remove]").click();

    await expect(page.locator("#editMembers li"))
        .toHaveCount(originalCount - 1);

    await page.getByRole("button", {
        name: "Save Changes",
        exact: true
    }).click();

    await expect(page).toHaveURL(/\/Groups\/Details\/\d+/);

    await expect(members).toHaveCount(originalCount - 1);

    await expect(members.filter({
        hasText: removedEmail
    })).toHaveCount(0);

    await page.reload();

    await expect(members).toHaveCount(originalCount - 1);

    await expect(members.filter({
        hasText: removedEmail
    })).toHaveCount(0);

    console.log(`Successfully removed ${removedName} from the group.`);
});

test("T-S14-01, T-S14-02: Module leader changes assigned supervisor", async ({ page }) => {

    await login(page, "ModuleLeader", "3001");

    await expect(page.getByRole("heading", {
        name: "Module Leader Dashboard"
    })).toBeVisible();

    await page.goto("/Groups/Details/4001");

    await expect(page.locator("#dashboardTitle"))
        .toHaveText("Green Energy Team");

    const supervisorSection = page.locator(
        '[aria-labelledby="supervisorHeading"]'
    );

    await expect(supervisorSection)
        .toContainText("Hannah Reed");

    await page.getByRole("link", {
        name: "Edit Group Details"
    }).click();

    await page.locator("#removeEditSupervisor").click();

    await page.locator("#editSupervisorSearch").fill("Samir");

    await page.locator("#editSupervisorResults")
        .getByRole("button", {
            name: "Add Samir Ahmed",
            exact: true
        }).click();

    await expect(page.locator("#editSupervisorName"))
        .toHaveText("Samir Ahmed");

    await page.getByRole("button", {
        name: "Save Changes",
        exact: true
    }).click();

    await expect(page).toHaveURL(/\/Groups\/Details\/4001/);

    await expect(supervisorSection)
        .toContainText("Samir Ahmed");

    await page.reload();

    await expect(supervisorSection)
        .toContainText("Samir Ahmed");

    await expect(supervisorSection)
        .not.toContainText("Hannah Reed");

    await login(page, "Supervisor", "2002");

    await page.goto("/Groups/Details/4001");

    await expect(page.locator("#dashboardTitle"))
        .toHaveText("Green Energy Team");

    await expect(supervisorSection)
        .toContainText("Samir Ahmed");
});