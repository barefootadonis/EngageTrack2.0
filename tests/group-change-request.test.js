/**
 * @jest-environment jsdom
 */

const fs = require("fs");
const path = require("path");

const view = fs.readFileSync(
    path.join(__dirname, "../Views/GroupChangeRequests/Index.cshtml"),
    "utf8"
);

beforeEach(() => {
    const requestForm = view.match(
        /<form[^>]*asp-action="Submit"[^>]*>[\s\S]*?<\/form>/
    )[0];

    document.body.innerHTML = requestForm;

    document.getElementById("requestReason").value = "";
});

test("T-S15-04: Prevent submission when the reason is empty", () => {
    const form = document.querySelector(".request-form");
    const reason = document.getElementById("requestReason");
    const submitButton = form.querySelector('button[type="submit"]');

    const submitted = jest.fn(event => event.preventDefault());
    const invalid = jest.fn();

    form.addEventListener("submit", submitted);
    reason.addEventListener("invalid", invalid);

    submitButton.click();

    expect(reason.validity.valueMissing).toBe(true);
    expect(reason.validationMessage).not.toBe("");
    expect(invalid).toHaveBeenCalled();
    expect(submitted).not.toHaveBeenCalled();
});

test("Allows submission when a valid reason is entered", () => {
    const form = document.querySelector(".request-form");
    const reason = document.getElementById("requestReason");
    const submitButton = form.querySelector('button[type="submit"]');

    const submitted = jest.fn(event => event.preventDefault());

    form.addEventListener("submit", submitted);

    reason.value = "I would like to transfer to another group.";

    submitButton.click();

    expect(reason.validity.valid).toBe(true);
    expect(submitted).toHaveBeenCalledTimes(1);
});