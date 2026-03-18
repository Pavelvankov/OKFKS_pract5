using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using Xunit;

namespace PR_5
{
    public class InitialAccessToTheApplication : IDisposable
    {

        IWebDriver _webDriver = new ChromeDriver();

        [Fact]
        public void Test1()
        {
            _webDriver.Url = "https://test.webmx.ru/";
            const string Title = "Сервис заметок";
            Assert.Equal(Title, _webDriver.Title);
            _webDriver.Close();
        }

        [Fact]
        public void Test2_CheckUsername()
        {
            _webDriver.Url = "https://test.webmx.ru/";
            const string findXPath = "//*[@id=\"authUsername\"]";
            IWebElement username = _webDriver.FindElement(By.XPath(findXPath));
            Assert.True(username.Displayed);
            Assert.True(username.Enabled);
            _webDriver.Close();
        }

        [Fact]
        public void Test3_CheckPassword()
        {
            _webDriver.Url = "https://test.webmx.ru/";
            const string findXPath = "//*[@id=\"authPassword\"]";
            IWebElement password = _webDriver.FindElement(By.XPath(findXPath));
            Assert.True(password.Displayed);
            Assert.True(password.Enabled);
            _webDriver.Close();
        }

        [Fact]
        public void Test4_CheckButtonauthSubmit()
        {
            _webDriver.Url = "https://test.webmx.ru/";
            const string findXPath = "//*[@id=\"authSubmit\"]";
            IWebElement Button = _webDriver.FindElement(By.XPath(findXPath));
            Assert.True(Button.Displayed);
            Assert.True(Button.Enabled);
            _webDriver.Close();
        }


        [Fact]
        public void Test4_CheckButtonloginTab()
        {
            _webDriver.Url = "https://test.webmx.ru/";
            const string findXPath = "//*[@id=\"loginTab\"]";
            IWebElement Button = _webDriver.FindElement(By.XPath(findXPath));
            Assert.True(Button.Displayed);
            Assert.True(Button.Enabled);
            _webDriver.Close();
        }

        [Fact]
        public void Test4_CheckButtonregisterTab()
        {
            _webDriver.Url = "https://test.webmx.ru/";
            const string findXPath = "//*[@id=\"registerTab\"]";
            IWebElement Button = _webDriver.FindElement(By.XPath(findXPath));
            Assert.True(Button.Displayed);
            Assert.True(Button.Enabled);
            _webDriver.Close();
        }




        [Fact]
        public void Test5_CheckLoginTabAndButton()
        {
            _webDriver.Url = "https://test.webmx.ru/";

            IWebElement loginTab = _webDriver.FindElement(By.XPath("//*[@id=\"loginTab\"]"));
            loginTab.Click();
            IWebElement submitButton = _webDriver.FindElement(By.XPath("//*[@id=\"authSubmit\"]"));
            string TextBtn = submitButton.Text;
            string Textmb = "Войти";
            Assert.Equal(Textmb, TextBtn);
        }

        [Fact]
        public void Test6_CheckRegisterTabAndButton()
        {
            _webDriver.Url = "https://test.webmx.ru/";
            IWebElement registerTab = _webDriver.FindElement(By.XPath("//*[@id=\"registerTab\"]"));
            registerTab.Click();
            IWebElement submitButton = _webDriver.FindElement(By.XPath("//*[@id=\"authSubmit\"]"));
            string TextBtn = submitButton.Text;
            string Textmb = "Зарегистрироваться";
            Assert.Equal(Textmb, TextBtn);
        }

        public void Dispose()
        {
            _webDriver.Quit();
        }
    }
}