import { test, expect } from '@playwright/test'

const expenseIslandMessage =
  `Hi Patricia,\n` +
  `Please create an expense claim for the below. Relevant details are marked up as requested...\n\n` +
  `<expense><cost_centre>DEV632</cost_centre><total>35,000</total><payment_method>personal card</payment_method></expense>`

const reservationMessage =
  `Hi Maria,\n\n` +
  `Please create a reservation for 10 at the <vendor>Seaside Steakhouse</vendor> for our ` +
  `<description>development team's project end celebration</description> on <date>27 April 2022</date> at 7.30pm.\n\n` +
  `Regards,\nWilliam`

test('submitting a valid expense message displays the parsed JSON', async ({ page }) => {
  await page.goto('/')
  await page.getByLabel('Paste email / text block').fill(expenseIslandMessage)
  await page.getByRole('button', { name: 'Submit' }).click()

  const result = page.getByRole('status')
  await expect(result).toContainText('"costCentre": "DEV632"')
})

test('submitting a message without a total shows a validation error', async ({ page }) => {
  await page.goto('/')
  await page.getByLabel('Paste email / text block').fill(reservationMessage)
  await page.getByRole('button', { name: 'Submit' }).click()

  const error = page.getByRole('alert')
  await expect(error).toContainText('MISSING_TOTAL')
})

test('clear button empties the textarea', async ({ page }) => {
  await page.goto('/')
  const textarea = page.getByLabel('Paste email / text block')
  await textarea.fill(expenseIslandMessage)
  await page.getByRole('button', { name: 'Clear' }).click()

  await expect(textarea).toHaveValue('')
})
