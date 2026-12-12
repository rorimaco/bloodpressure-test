const baseURL = process.env.BASE_URL || 'http://localhost:8080';
const { test, expect } = require('@playwright/test');

const readings = [
    { systolic: 80, diastolic: 50, category: "Low Blood Pressure" },
    { systolic: 100, diastolic: 60, category: "Ideal Blood Pressure" },
    { systolic: 125, diastolic: 85, category: "Pre-High Blood Pressure" },
    { systolic: 135, diastolic: 90, category: "High Blood Pressure" }
];

for (const reading of readings) {
    test(`should display correct category for ${reading.systolic}/${reading.diastolic}`, async ({ page }) => {
        await page.goto(baseURL);
        await page.locator('#BP_Systolic').fill(reading.systolic.toString());
        await page.locator('#BP_Diastolic').fill(reading.diastolic.toString());
        await page.getByRole('button', { name: 'Submit' }).click();
        await expect(page.getByText(`This is a sign of: ${reading.category}`, { exact: true })).toBeVisible();
        await expect(page.locator('#systolicMarker')).toBeVisible();
        await expect(page.locator('#diastolicMarker')).toBeVisible();
    });
}

test('should display error message for invalid input', async ({ page }) => {
    await page.goto(baseURL);
    await page.locator('#BP_Systolic').fill('90');
    await page.locator('#BP_Diastolic').fill('90');
    await page.getByRole('button', { name: 'Submit' }).click();
    await expect(page.getByText('Systolic must be greater than Diastolic', { exact: true })).toBeVisible();
    await expect(page.locator('#systolicMarker')).toHaveCount(0);
    await expect(page.locator('#diastolicMarker')).toHaveCount(0);
});