const { test, expect } = require("@playwright/test");

test.describe.configure({ mode: "default" });

const supervisorId = "2002";
const testGroupName = "Playwright Supervisor Group";

async function login(page, role, userId) {
    await page.goto("/MockLogin");
    await page.locator("#role").selectOption(role);
    await page.getByRole("button", { name: "Show accounts" }).click();
    await page.locator("#userId").selectOption(userId);
    await page.getByRole("button", { name: "Continue as this user" }).click();
}

test("T-S13-02, T-S13-03, T-S13-06, T-S13-07, T-S13-08: Supervisor creates a group and students view it", async ({ page }, testInfo) => {
    const projectName = "Playwright Test Project";
    const projectSummary = "Group creation end-to-end testing.";

    await login(page, "Supervisor", supervisorId);
    await expect(page.getByRole("cell", { name: testGroupName, exact: true }),
        "Start with a test database without this previously created group").toHaveCount(0);
    await page.getByRole("link", { name: "Create New Group", exact: true }).click();
    await expect(page.locator("#createGroupForm")).toBeVisible();

    await page.locator("#groupName").fill(testGroupName);
    await page.locator("#projectName").fill(projectName);
    await page.locator("#projectSummary").fill(projectSummary);

    const students = await page.locator("#studentOptions").evaluate(template =>
        Array.from(template.content.children, item => ({
            id: item.dataset.personId,
            name: item.dataset.name,
            email: item.dataset.email
        }))
    );
    const selectedStudents = students.filter(student => ["1008", "1009"].includes(student.id));
    expect(selectedStudents.map(student => student.id).sort(),
        "Students 1008 and 1009 must be available for supervisor creation")
        .toEqual(["1008", "1009"]);

    for (const student of selectedStudents) {
        await page.locator("#memberSearch").fill(student.email);
        await page.locator("#memberResults")
            .getByRole("button", { name: `Add ${student.name}`, exact: true }).click();

        const member = page.locator(".selected-member").filter({ hasText: student.email });
        await expect(member).toBeVisible();
        await member.getByRole("button", { name: "Add role", exact: true }).click();
        const role = await member.locator("select[data-role]").selectOption({ index: 1 });
        expect(role[0]).toBeTruthy();
    }

    await expect(page.locator("#memberCount")).toHaveText("2 of 5 members added");

    if (await page.locator("#supervisorId").inputValue() !== supervisorId) {
        await page.locator("#supervisorSearch").fill("Samir");
        await page.locator("#supervisorResults")
            .getByRole("button", { name: "Add Samir Ahmed", exact: true }).click();
    }
    await expect(page.locator("#supervisorId")).toHaveValue(supervisorId);

    let startedAt;
    page.once("dialog", dialog => {
        if (dialog.type() === "confirm") {
            startedAt = performance.now();
        }
        return dialog.accept();
    });

    await page.getByRole("button", { name: "Create Group", exact: true }).click();
    await expect(page.getByText(`Group '${testGroupName}' was created.`, { exact: true }))
        .toBeVisible();
    const confirmationSeenAt = performance.now();

    await test.step("T-S13-02 and T-S13-07: Confirmation within two seconds", async () => {
        expect.soft(startedAt, "Expected the group creation confirmation dialog").toBeDefined();
        if (startedAt !== undefined) {
            const responseTime = confirmationSeenAt - startedAt;
            const measurement = `Group creation confirmation: ${responseTime.toFixed(2)} ms`;
            console.log(measurement);
            await testInfo.attach("Group creation timing", {
                body: measurement,
                contentType: "text/plain"
            });
            expect.soft(responseTime, measurement).toBeLessThanOrEqual(2000);
        }
    });

    await expect(page.getByRole("cell", { name: testGroupName, exact: true })).toBeVisible();

    for (const student of selectedStudents) {
        await login(page, "Student", student.id);
        await expect(page.locator("#dashboardTitle")).toContainText(student.name);
        await expect(page.locator(".dashboard-group-title")).toHaveText(testGroupName);
        await expect(page.locator("#projectHeading")).toHaveText(projectName);
        await expect(page.locator(".dashboard-project")).toContainText(projectSummary);
        await expect(page.locator(".dashboard-project")).toContainText("Samir Ahmed");
    }
});

test("T-S14-03: Supervisor removes a group member", async ({ page }) => {
    await login(page, "Supervisor", supervisorId);
    await page.goto("/Supervisor/Index");

    const testGroup = page.getByRole("row").filter({
        has: page.getByRole("cell", { name: testGroupName, exact: true })
    });
    await expect(testGroup, "The supervisor creation test must have saved its test group").toBeVisible();
    await testGroup.getByRole("link", { name: "View Details", exact: true }).click();

    const members = page.locator('[aria-labelledby="groupMembersHeading"] .dashboard-members li');
    await expect(members).toHaveCount(2);

    await page.getByRole("link", { name: "Edit Group Details" }).click();
    const editorMembers = page.locator("#editMembers li");
    await expect(editorMembers).toHaveCount(2);

    const member = editorMembers.last();
    const removedEmail = await member.locator('[data-field="Email"]').inputValue();
    expect(removedEmail).toBeTruthy();
    await member.locator("[data-remove]").click();
    await expect(editorMembers).toHaveCount(1);

    await page.getByRole("button", { name: "Save Changes", exact: true }).click();
    await expect(page).toHaveURL(/\/Groups\/Details\/\d+\/?$/i);
    await expect(members).toHaveCount(1);
    await expect(members.filter({ hasText: removedEmail })).toHaveCount(0);

    await page.reload();
    await expect(members).toHaveCount(1);
    await expect(members.filter({ hasText: removedEmail })).toHaveCount(0);
});

test("T-S14-01, T-S14-02: Module leader changes assigned supervisor", async ({ page }) => {
    await login(page, "ModuleLeader", "3001");
    await expect(page.getByRole("heading", { name: "Module Leader Dashboard" })).toBeVisible();
    await page.goto("/Groups/Details/4001");
    await expect(page.locator("#dashboardTitle")).toHaveText("Green Energy Team");

    const supervisorSection = page.locator('[aria-labelledby="supervisorHeading"]');
    await expect(supervisorSection).toContainText("Hannah Reed");

    await page.getByRole("link", { name: "Edit Group Details" }).click();
    await page.locator("#removeEditSupervisor").click();
    await page.locator("#editSupervisorSearch").fill("Samir");
    await page.locator("#editSupervisorResults")
        .getByRole("button", { name: "Add Samir Ahmed", exact: true }).click();
    await expect(page.locator("#editSupervisorName")).toHaveText("Samir Ahmed");

    await page.getByRole("button", { name: "Save Changes", exact: true }).click();
    await expect(page).toHaveURL(/\/Groups\/Details\/4001\/?$/i);
    await expect(supervisorSection).toContainText("Samir Ahmed");

    await page.reload();
    await expect(supervisorSection).toContainText("Samir Ahmed");
    await expect(supervisorSection).not.toContainText("Hannah Reed");

    await login(page, "Supervisor", supervisorId);
    await page.goto("/Groups/Details/4001");
    await expect(page.locator("#dashboardTitle")).toHaveText("Green Energy Team");
    await expect(supervisorSection).toContainText("Samir Ahmed");
});
