using System;
using System.Threading;
using Xunit;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace PR_5
{
    public class UserAccountManagement : IDisposable
    {
        IWebDriver _webDriver = new ChromeDriver();

        [Fact]
        public void Test1_LoginWithEmptyFields()
        {
            _webDriver.Url = "https://test.webmx.ru/";
            string currentUrl = _webDriver.Url;

            const string findXPath = "//*[@id=\"authSubmit\"]";
            IWebElement AutSub = _webDriver.FindElement(By.XPath(findXPath));
            AutSub.Click();

            Thread.Sleep(1000);
            Assert.Equal(currentUrl, _webDriver.Url);
        }

        [Fact]
        public void Test2_SuccessfulLogin()
        {
            _webDriver.Url = "https://test.webmx.ru/";

            IWebElement AutLogin = _webDriver.FindElement(By.XPath("//*[@id=\"authUsername\"]"));
            IWebElement AutPassword = _webDriver.FindElement(By.XPath("//*[@id=\"authPassword\"]"));
            IWebElement AutSub = _webDriver.FindElement(By.XPath("//*[@id=\"authSubmit\"]"));

            AutLogin.SendKeys("Pavelvankov");
            AutPassword.SendKeys("-bz2!_W@zi");
            AutSub.Click();

            Thread.Sleep(3000);

            IWebElement LogoutBtn = _webDriver.FindElement(By.XPath("//*[@id=\"logoutBtn\"]"));
            const string ExpectedText = "Выйти";

            Assert.True(LogoutBtn.Displayed);
            Assert.Equal(ExpectedText, LogoutBtn.Text);
        }

        [Fact]
        public void Test3_LoginWithWrongData()
        {
            _webDriver.Url = "https://test.webmx.ru/";

            IWebElement AutLogin = _webDriver.FindElement(By.XPath("//*[@id=\"authUsername\"]"));
            IWebElement AutPassword = _webDriver.FindElement(By.XPath("//*[@id=\"authPassword\"]"));
            IWebElement AutSub = _webDriver.FindElement(By.XPath("//*[@id=\"authSubmit\"]"));

            AutLogin.SendKeys("sddsdsfdsf");
            AutPassword.SendKeys("sddsdsfdsf");
            AutSub.Click();

            Thread.Sleep(1000);

            IWebElement ErrorMsg = _webDriver.FindElement(By.XPath("//*[@id=\"message\"]"));
            IWebElement ErrorSpan = ErrorMsg.FindElement(By.TagName("span"));
            const string ExpectedText = "Неверный логин или пароль.";

            Assert.True(ErrorMsg.Displayed);
            Assert.Equal(ExpectedText, ErrorSpan.Text);
        }

        [Fact]
        public void Test4_CloseErrorMessage()
        {
            _webDriver.Url = "https://test.webmx.ru/";

            IWebElement AutLogin = _webDriver.FindElement(By.XPath("//*[@id=\"authUsername\"]"));
            IWebElement AutPassword = _webDriver.FindElement(By.XPath("//*[@id=\"authPassword\"]"));
            IWebElement AutSub = _webDriver.FindElement(By.XPath("//*[@id=\"authSubmit\"]"));

            AutLogin.SendKeys("bvcbvcb");
            AutPassword.SendKeys("6456r5yrt");
            AutSub.Click();

            Thread.Sleep(1500);

            IWebElement ErrorMsg = _webDriver.FindElement(By.XPath("//*[@id=\"message\"]"));
            Assert.False(ErrorMsg.GetAttribute("class").Contains("hidden"));

            IWebElement CloseBtn = ErrorMsg.FindElement(By.XPath(".//*[contains(@class,'message-close')]"));
            CloseBtn.Click();

            Thread.Sleep(500);
            string ErrorMsgClass = ErrorMsg.GetAttribute("class");
            Assert.True(ErrorMsgClass.Contains("hidden"));
        }

        [Fact]
        public void Test5_LogoutTest()
        {
            _webDriver.Url = "https://test.webmx.ru/";

            IWebElement AutLogin = _webDriver.FindElement(By.XPath("//*[@id=\"authUsername\"]"));
            IWebElement AutPassword = _webDriver.FindElement(By.XPath("//*[@id=\"authPassword\"]"));
            IWebElement AutSub = _webDriver.FindElement(By.XPath("//*[@id=\"authSubmit\"]"));

            AutLogin.SendKeys("Pavelvankov");
            AutPassword.SendKeys("-bz2!_W@zi");
            AutSub.Click();

            Thread.Sleep(2000);

            IWebElement LogoutBtn = _webDriver.FindElement(By.XPath("//*[@id=\"logoutBtn\"]"));
            LogoutBtn.Click();

            Thread.Sleep(1000);

            IWebElement LoginField = _webDriver.FindElement(By.XPath("//*[@id=\"authUsername\"]"));
            IWebElement PassField = _webDriver.FindElement(By.XPath("//*[@id=\"authPassword\"]"));
            IWebElement LoginTab = _webDriver.FindElement(By.XPath("//*[@id=\"loginTab\"]"));

            Assert.True(LoginTab.Displayed);
            Assert.True(LoginField.Displayed);
            Assert.True(PassField.Displayed);
        }

        [Fact]
        public void Test6_NotesAppearAfterLogin()
        {
            _webDriver.Url = "https://test.webmx.ru/";

            IWebElement AutLogin = _webDriver.FindElement(By.XPath("//*[@id=\"authUsername\"]"));
            IWebElement AutPassword = _webDriver.FindElement(By.XPath("//*[@id=\"authPassword\"]"));
            IWebElement AutSub = _webDriver.FindElement(By.XPath("//*[@id=\"authSubmit\"]"));

            AutLogin.SendKeys("Pavelvankov");
            AutPassword.SendKeys("-bz2!_W@zi");
            AutSub.Click();

            Thread.Sleep(2000);

            IWebElement LogoutBtn = _webDriver.FindElement(By.XPath("//*[@id=\"logoutBtn\"]"));
            IWebElement NewNoteBtn = _webDriver.FindElement(By.XPath("//*[@id=\"newNoteBtn\"]"));

            Assert.True(LogoutBtn.Displayed);
            Assert.True(NewNoteBtn.Displayed);
        }

        public void Dispose()
        {
            _webDriver.Quit();
        }
    }
}
