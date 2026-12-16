const { test, expect } = require('@playwright/test'); 
//Supervisor searches and views a group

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



test("Supervisor searches and views a group", async ({ page }) => {
    const groupName = "Supervisor Group";
    const projectName = "Supervisor Project";
    const projectSummary = "Supervisor group end-to-end testing.";

    await login(page, "Supervisor", "2002");

    await page.getByRole("link", {
        name: "Search Groups"
    }).click();

    await page.locator("#searchTerm").fill(groupName);
    await page.getByRole("button", {
        name: "Search"
    }).click();

    await page.getByRole("link", {
        name: groupName
    }).click();

    await expect(page.locator("h1")).toContainText(groupName);
    await expect(page.locator("h2")).toContainText(projectName);
}
});



test("Module Leader reviews dashboard", async ({ page }) => { 

    await login(page, "ModuleLeader", "2003");

    await page.getByRole("link", {
        name: "Dashboard"
    }).click();

    await expect(page.locator("body")).toContainText("Groups");
    await expect(page.locator("table")).toBeVisible();
});



test("Student updates profile skills", async ({ page }) => {
    await login(page, "Student", "1004");
    await page.goto("/Student/Index");
    await page.fill("#Skills", "C#, ASP.NET, SQL");
    await page.click("button[type=\"submit\"]");
    await page.reload();
    const skillsText = await page.inputValue("#Skills");
    expect(skillsText).toContain("C#, ASP.NET, SQL");
});



test("Security test: Data Access Control - Ensure that a student cannot access another student's profile", async ({ page }) => {
    await login(page, "Student", "1004");
    await page.goto("/Student/Profile/2"); // Assuming student with ID 2 is not the logged-in student
    await expect(page).toHaveURL("/AccessDenied");
});
