using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace Lab5_Selenium_Variant4
{
    public class BaseTest
    {
        protected IWebDriver driver;
        protected const string BaseUrl = "https://the-internet.herokuapp.com";

        [SetUp]
        public void SetUp()
        {
            var options = new ChromeOptions();

            // Логи JavaScript-помилок
            options.SetLoggingPreference(LogType.Browser, LogLevel.All);

            // За замовчуванням – дозволити геолокацію
            options.AddUserProfilePreference("profile.default_content_setting_values.geolocation", 1);

            driver = new ChromeDriver(options);
            driver.Manage().Window.Maximize();
            driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(5);
        }
        [TearDown]
        public void TearDown()
        {
            driver.Quit();
        }
    }
}