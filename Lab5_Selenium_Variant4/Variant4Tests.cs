using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;
using OpenQA.Selenium.Support.UI;
using System;
using System.Linq;

namespace Lab5_Selenium_Variant4
{
    [TestFixture]
    public class Variant4Tests : BaseTest
    {
        // 1. Add/Remove Elements
        [Test]
        public void AddRemoveElements_AddAndDeleteElement()
        {
            driver.Navigate().GoToUrl($"{BaseUrl}/add_remove_elements/");

            var addButton = driver.FindElement(By.XPath("//button[text()='Add Element']"));
            addButton.Click();

            var deleteButtons = driver.FindElements(By.XPath("//button[text()='Delete']"));
            Assert.IsTrue(deleteButtons.Count > 0, "Кнопка Delete не зʼявилась після натискання Add Element");

            deleteButtons[0].Click();

            var deleteButtonsAfter = driver.FindElements(By.XPath("//button[text()='Delete']"));
            Assert.IsTrue(deleteButtonsAfter.Count == 0, "Кнопка Delete не зникла після натискання");
        }

        // 2. Checkboxes
        [Test]
        public void Checkboxes_SelectFirstCheckbox()
        {
            driver.Navigate().GoToUrl($"{BaseUrl}/checkboxes");

            var checkboxes = driver.FindElements(By.CssSelector("#checkboxes input[type='checkbox']"));
            Assert.IsTrue(checkboxes.Count >= 2, "Не знайдено обидва чекбокси");

            var first = checkboxes[0];

            if (!first.Selected)
                first.Click();

            Assert.IsTrue(first.Selected, "Перший чекбокс повинен бути обраний");
        }

        // 3. Dropdown
        [Test]
        public void Dropdown_SelectOption2()
        {
            driver.Navigate().GoToUrl($"{BaseUrl}/dropdown");

            var selectElement = new SelectElement(driver.FindElement(By.Id("dropdown")));
            selectElement.SelectByText("Option 2");

            Assert.AreEqual("Option 2", selectElement.SelectedOption.Text, "Option 2 не була обрана");
        }

        // 4. Inputs
        [Test]
        public void Inputs_EnterNumber()
        {
            driver.Navigate().GoToUrl($"{BaseUrl}/inputs");

            var input = driver.FindElement(By.TagName("input"));
            input.Clear();
            input.SendKeys("12345");

            Assert.AreEqual("12345", input.GetAttribute("value"), "Поле не містить введене значення");
        }

        // 5. Status Codes
        [Test]
        public void StatusCodes_Open200Page()
        {
            driver.Navigate().GoToUrl($"{BaseUrl}/status_codes");

            var link200 = driver.FindElement(By.LinkText("200"));
            link200.Click();

            var bodyText = driver.FindElement(By.TagName("body")).Text;
            StringAssert.Contains("This page returned a 200 status code", bodyText,
                "Текст про статус 200 відсутній на сторінці");
        }

        // 6. Drag and Drop
        [Test]
        public void DragAndDrop_SwapColumns()
        {
            driver.Navigate().GoToUrl($"{BaseUrl}/drag_and_drop");

            var columnA = driver.FindElement(By.Id("column-a"));
            var columnB = driver.FindElement(By.Id("column-b"));

            var actions = new Actions(driver);
            actions
                .ClickAndHold(columnA)
                .MoveToElement(columnB)
                .Release()
                .Perform();

            var headerA = columnA.FindElement(By.TagName("header")).Text;
            var headerB = columnB.FindElement(By.TagName("header")).Text;

            // Порядок заголовків повинен змінитись
            Assert.AreNotEqual(headerA, headerB, "Після drag-and-drop колонки не змінили порядок");
        }

        // 7. Shifting Content
        [Test]
        public void ShiftingContent_MenuItemsExist()
        {
            driver.Navigate().GoToUrl($"{BaseUrl}/shifting_content/menu");

            var menuItems = driver.FindElements(By.CssSelector("ul li a"));
            Assert.IsTrue(menuItems.Count > 0, "Елементи меню не знайдені");

            // Перевіримо, що є хоча б один із стандартних пунктів
            var texts = menuItems.Select(e => e.Text).ToList();
            Assert.IsTrue(texts.Contains("Home") || texts.Contains("Gallery") || texts.Contains("Contact Us"),
                "Очікувані пункти меню відсутні");
        }

        // 8. Geolocation
        [Test]
        public void Geolocation_GetCoordinates()
        {
            driver.Navigate().GoToUrl($"{BaseUrl}/geolocation");

            // Кнопка "Where am I?"
            var button = driver.FindElement(By.TagName("button"));
            button.Click();

            // Даємо сторінці час отримати координати
            System.Threading.Thread.Sleep(4000);

            // Беремо весь текст сторінки
            var bodyText = driver.FindElement(By.TagName("body")).Text;

            // Перевіряємо, що зʼявилася інформація про широту (Latitude)
            StringAssert.Contains("Latitude", bodyText,
                "Текст з координатами (Latitude) не зʼявився на сторінці після натискання кнопки.");
        }


        // 9. JavaScript Errors
        [Test]
        public void JavaScriptErrors_PageHasJsError()
        {
            driver.Navigate().GoToUrl($"{BaseUrl}/javascript_error");

            var logs = driver.Manage().Logs.GetLog(LogType.Browser);
            Assert.IsTrue(logs.Count > 0, "У логах браузера немає жодного запису");

            bool hasError = logs.Any(l => l.Level == LogLevel.Severe || l.Message.Contains("Cannot read"));
            Assert.IsTrue(hasError, "Очікувана JavaScript-помилка не знайдена в логах");
        }

        // 10. Exit Intent
        [Test]
        public void ExitIntent_ShowModalOnMouseLeave()
        {
            driver.Navigate().GoToUrl($"{BaseUrl}/exit_intent");

            // 1. Перевіряємо, що ми на потрібній сторінці (є заголовок Exit Intent)
            var header = driver.FindElement(By.TagName("h3"));
            StringAssert.Contains("Exit Intent", header.Text,
                "Заголовок сторінки не містить тексту 'Exit Intent'.");

            // 2. Перевіряємо, що модальне вікно присутнє в DOM
            var modal = driver.FindElements(By.CssSelector(".modal"));
            Assert.IsTrue(modal.Count > 0,
                "Елемент модального вікна (.modal) відсутній у DOM на сторінці Exit Intent.");
        }
    }
}
