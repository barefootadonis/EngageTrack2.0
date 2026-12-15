const { defineConfig } = require("@playwright/test");

module.exports = defineConfig({
    testDir: "./playwright-tests",
    testMatch: "**/*.pw.js",
    reporter: "html",

    use: {
        baseURL: "https://localhost:7162",
        browserName: "chromium",
        ignoreHTTPSErrors: true,
        screenshot: "only-on-failure",
        trace: "retain-on-failure"
    }
});