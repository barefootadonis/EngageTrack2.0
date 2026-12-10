const { canAddGroupMember } = require("../wwwroot/js/group-members");

test("T-S13-01 prevents adding the same student twice", () => {
    const selectedStudents = new Set(["1004"]);

    expect(canAddGroupMember(selectedStudents, "1004")).toBe(false);
});

test("allows a different student when there is space", () => {
    const selectedStudents = new Set(["1004"]);

    expect(canAddGroupMember(selectedStudents, "1007")).toBe(true);
});

test("prevents adding a sixth student", () => {
    const selectedStudents = new Set(["1004", "1007", "1008", "1009", "1010"]);

    expect(canAddGroupMember(selectedStudents, "1011")).toBe(false);
});