using System;
using System.Threading;
using Xunit;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace PR_5
{
    public class DataSearchSelectionAndDisplay : IDisposable
    {
        IWebDriver _webDriver = new ChromeDriver();

        private void Login()
        {
            _webDriver.Url = "https://test.webmx.ru/";
            IWebElement AutLogin = _webDriver.FindElement(By.XPath("//*[@id=\"authUsername\"]"));
            IWebElement AutPassword = _webDriver.FindElement(By.XPath("//*[@id=\"authPassword\"]"));
            IWebElement AutSub = _webDriver.FindElement(By.XPath("//*[@id=\"authSubmit\"]"));

            AutLogin.SendKeys("Pavelvankov");
            AutPassword.SendKeys("-bz2!_W@zi");
            AutSub.Click();
            Thread.Sleep(2000);
        }

        [Fact]
        public void Test1_CheckSearchInput()
        {
            Login();

            const string findXPath = "//*[@id=\"searchInput\"]";
            IWebElement SearchInput = _webDriver.FindElement(By.XPath(findXPath));

            Assert.True(SearchInput.Displayed);
        }

        [Fact]
        public void Test2_CheckNoteScopeFilter()
        {
            Login();

            const string findXPath = "//*[@id=\"noteScopeFilter\"]";
            IWebElement NoteScopeFilter = _webDriver.FindElement(By.XPath(findXPath));

            Assert.True(NoteScopeFilter.Displayed);
        }

        [Fact]
        public void Test3_FilterHasThreeOptions()
        {
            Login();

            IWebElement NoteScopeFilter = _webDriver.FindElement(By.XPath("//*[@id=\"noteScopeFilter\"]"));
            var options = NoteScopeFilter.FindElements(By.TagName("option"));

            Assert.Equal(3, options.Count);
            Assert.Equal("all", options[0].GetAttribute("value"));
            Assert.Equal("mine", options[1].GetAttribute("value"));
            Assert.Equal("shared", options[2].GetAttribute("value"));
        }

        [Fact]
        public void Test4_SearchFindsNotes()
        {
            Login();
            Thread.Sleep(1000);

            IWebElement NotesList = _webDriver.FindElement(By.XPath("//*[@id=\"notesList\"]"));
            string notesBefore = NotesList.Text;

            IWebElement SearchInput = _webDriver.FindElement(By.XPath("//*[@id=\"searchInput\"]"));
            SearchInput.SendKeys("Тест");
            Thread.Sleep(1000);

            string notesAfter = _webDriver.FindElement(By.XPath("//*[@id=\"notesList\"]")).Text;
            Assert.NotEqual(notesBefore, notesAfter);
        }

        [Fact]
        public void Test5_SearchWithNoResults()
        {
            Login();
            Thread.Sleep(1000);

            IWebElement SearchInput = _webDriver.FindElement(By.XPath("//*[@id=\"searchInput\"]"));
            SearchInput.SendKeys("sretetetretetrwrwerwrw");
            Thread.Sleep(1000);

            IWebElement NotesList = _webDriver.FindElement(By.XPath("//*[@id=\"notesList\"]"));
            const string ExpectedText = "Нет заметок";

            Assert.Contains(ExpectedText, NotesList.Text);
        }

        [Fact]
        public void Test6_FilterSharedShowsSharedNotes()
        {
            Login();
            Thread.Sleep(1000);

            IWebElement NotesList = _webDriver.FindElement(By.XPath("//*[@id=\"notesList\"]"));
            string allNotes = NotesList.Text;

            IWebElement NoteScopeFilter = _webDriver.FindElement(By.XPath("//*[@id=\"noteScopeFilter\"]"));
            NoteScopeFilter.Click();
            NoteScopeFilter.FindElements(By.TagName("option"))[2].Click();
            Thread.Sleep(1000);

            string sharedNotes = _webDriver.FindElement(By.XPath("//*[@id=\"notesList\"]")).Text;
            Assert.NotEqual(allNotes, sharedNotes);
        }

        [Fact]
        public void Test7_FilterBackToAllShowsAllNotes()
        {
            Login();
            Thread.Sleep(1000);

            IWebElement NotesList = _webDriver.FindElement(By.XPath("//*[@id=\"notesList\"]"));
            string allNotes = NotesList.Text;

            IWebElement NoteScopeFilter = _webDriver.FindElement(By.XPath("//*[@id=\"noteScopeFilter\"]"));
            NoteScopeFilter.Click();
            NoteScopeFilter.FindElements(By.TagName("option"))[1].Click();
            Thread.Sleep(1000);

            NoteScopeFilter.Click();
            NoteScopeFilter.FindElements(By.TagName("option"))[0].Click();
            Thread.Sleep(1000);

            string notesAfter = _webDriver.FindElement(By.XPath("//*[@id=\"notesList\"]")).Text;
            Assert.Equal(allNotes, notesAfter);
        }

        public void Dispose()
        {
            _webDriver.Quit();
        }
    }
}
