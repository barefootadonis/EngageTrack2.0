/**
 * @jest-environment jsdom
 */

const fs = require("fs");
const path = require("path");
const { canAddGroupMember } = require("../wwwroot/js/group-members.js");

const view = fs.readFileSync(
    path.join(__dirname, "../Views/Groups/Create.cshtml"),
    "utf8"
);

beforeEach(() => {
    document.body.innerHTML = `
        <form id="createGroupForm">
            <input id="memberSearch" />
            <input id="supervisorSearch" />
            <input id="supervisorId" />

            <ul id="memberResults"></ul>
            <ul id="supervisorResults"></ul>

            <div id="selectedMembers"></div>
            <div id="selectedSupervisor"></div>
            <small id="memberCount">0 of 5 members added</small>
        </form>

        <template id="studentOptions">
            <span data-person-id="1007"
                  data-name="Priya Shah"
                  data-email="priya.shah.student@mail.shu.ac.uk">
            </span>
        </template>

        <template id="supervisorOptions"></template>
        <template id="previousMembers"></template>
    `;

    const memberTemplate = view.match(
        /<template id="memberTemplate">[\s\S]*?<\/template>/
    )[0];

    const template = memberTemplate.replace(
        /@foreach\s*\([^)]*\)\s*\{[\s\S]*?\}/,
        '<option value="developer">developer</option>'
    );

    document.body.insertAdjacentHTML("beforeend", template);

    const script = view.match(
        /<script>\s*([\s\S]*?)<\/script>/
    )[1];

    new Function("canAddGroupMember", script)(canAddGroupMember);
});

test("T-S13-04: Selected student appears in pending member list", () => {
    const search = document.getElementById("memberSearch");

    search.value = "Priya";
    search.dispatchEvent(new Event("input"));

    const addButton = document.querySelector("#memberResults button");

    expect(addButton).not.toBeNull();

    addButton.click();

    const selectedMembers = document.getElementById("selectedMembers");

    expect(selectedMembers.children.length).toBe(1);
    expect(selectedMembers.textContent).toContain("Priya Shah");
    expect(selectedMembers.textContent)
        .toContain("priya.shah.student@mail.shu.ac.uk");

    expect(selectedMembers.querySelector("[data-student-id]").value)
        .toBe("1007");

    expect(document.getElementById("memberCount").textContent)
        .toBe("1 of 5 members added");
});
