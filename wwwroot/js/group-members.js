function canAddGroupMember(selectedStudents, studentId) {
    return selectedStudents.size < 5 && !selectedStudents.has(studentId);
}

if (typeof module !== "undefined" && module.exports) {
    module.exports = { canAddGroupMember };
}