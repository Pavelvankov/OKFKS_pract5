using System;
using System.Threading;
using Xunit;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace PR_5
{
    public class UserRestrictionsAndAccessRights : IDisposable
    {
        IWebDriver _webDriver = new ChromeDriver();

        private void Login(string username, string password)
        {
            _webDriver.Url = "https://test.webmx.ru/";
            IWebElement AutLogin = _webDriver.FindElement(By.XPath("//*[@id=\"authUsername\"]"));
            IWebElement AutPassword = _webDriver.FindElement(By.XPath("//*[@id=\"authPassword\"]"));
            IWebElement AutSub = _webDriver.FindElement(By.XPath("//*[@id=\"authSubmit\"]"));

            AutLogin.SendKeys(username);
            AutPassword.SendKeys(password);
            AutSub.Click();
            Thread.Sleep(2000);
        }

        [Fact]
        public void Test1_OwnerHasDeleteButtonOnOwnNote()
        {
            Login("Pavelvankov", "-bz2!_W@zi");
            Thread.Sleep(1000);

            IWebElement NotesList = _webDriver.FindElement(By.XPath("//*[@id=\"notesList\"]"));
            IWebElement FirstNote = NotesList.FindElement(By.TagName("li"));
            FirstNote.Click();
            Thread.Sleep(500);

            IWebElement DeleteBtn = _webDriver.FindElement(By.XPath("//*[@id=\"deleteBtn\"]"));

            Assert.True(DeleteBtn.Displayed);
            Assert.True(DeleteBtn.Enabled);
        }

        [Fact]
        public void Test2_OwnerHasShareBlockOnOwnNote()
        {
            Login("Pavelvankov", "-bz2!_W@zi");
            Thread.Sleep(1000);

            IWebElement NotesList = _webDriver.FindElement(By.XPath("//*[@id=\"notesList\"]"));
            IWebElement FirstNote = NotesList.FindElement(By.TagName("li"));
            FirstNote.Click();
            Thread.Sleep(500);

            IWebElement ShareBlock = _webDriver.FindElement(By.XPath("//*[@id=\"shareBlock\"]"));
            IWebElement ShareUsername = _webDriver.FindElement(By.XPath("//*[@id=\"shareUsername\"]"));
            IWebElement ShareBtn = _webDriver.FindElement(By.XPath("//*[@id=\"shareBtn\"]"));

            Assert.True(ShareBlock.Displayed);
            Assert.True(ShareUsername.Displayed);
            Assert.True(ShareBtn.Displayed);
        }

        [Fact]
        public void Test3_OwnerCanShareNoteWithOtherUser()
        {
            Login("Pavelvankov", "-bz2!_W@zi");
            Thread.Sleep(1000);

            IWebElement NotesList = _webDriver.FindElement(By.XPath("//*[@id=\"notesList\"]"));
            IWebElement FirstNote = NotesList.FindElement(By.TagName("li"));
            FirstNote.Click();
            Thread.Sleep(500);

            IWebElement ShareUsername = _webDriver.FindElement(By.XPath("//*[@id=\"shareUsername\"]"));
            IWebElement ShareBtn = _webDriver.FindElement(By.XPath("//*[@id=\"shareBtn\"]"));

            ShareUsername.SendKeys("rewq123");
            ShareBtn.Click();
            Thread.Sleep(1000);

            IWebElement Message = _webDriver.FindElement(By.XPath("//*[@id=\"message\"]"));
            IWebElement MessageSpan = Message.FindElement(By.TagName("span"));
            const string ExpectedText = "Доступ успешно выдан";

            Assert.Contains(ExpectedText, MessageSpan.Text);
        }


        [Fact]
        public void Test4_OwnerCanRevokeAccessFromOtherUser()
        {
            Login("Pavelvankov", "-bz2!_W@zi");
            Thread.Sleep(1000);

            IWebElement NotesList = _webDriver.FindElement(By.XPath("//*[@id=\"notesList\"]"));
            IWebElement FirstNote = NotesList.FindElement(By.TagName("li"));
            FirstNote.Click();
            Thread.Sleep(500);

            IWebElement ShareUsername = _webDriver.FindElement(By.XPath("//*[@id=\"shareUsername\"]"));
            IWebElement ShareBtn = _webDriver.FindElement(By.XPath("//*[@id=\"shareBtn\"]"));
            ShareUsername.SendKeys("rewq123");
            ShareBtn.Click();
            Thread.Sleep(1000);

            IWebElement SuccessMessage = _webDriver.FindElement(By.XPath("//*[@id=\"message\"]"));
            IWebElement CloseBtn = SuccessMessage.FindElement(By.XPath(".//*[contains(@class,'message-close')]"));
            CloseBtn.Click();
            Thread.Sleep(500);

            IWebElement SharedUsersList = _webDriver.FindElement(By.XPath("//*[@id=\"sharedUsersList\"]"));
            IWebElement RevokeBtn = SharedUsersList.FindElement(By.TagName("button"));
            RevokeBtn.Click();
            Thread.Sleep(500);

            IAlert alert = _webDriver.SwitchTo().Alert();
            alert.Accept();
            Thread.Sleep(1000);

            IWebElement Message = _webDriver.FindElement(By.XPath("//*[@id=\"message\"]"));
            IWebElement MessageSpan = Message.FindElement(By.TagName("span"));
            const string ExpectedText = "Доступ пользователя отозван";

            Assert.Contains(ExpectedText, MessageSpan.Text);
        }

        [Fact]
        public void Test5_OwnerShareWithNonExistentUserShowsError()
        {
            Login("Pavelvankov", "-bz2!_W@zi");
            Thread.Sleep(1000);

            IWebElement NotesList = _webDriver.FindElement(By.XPath("//*[@id=\"notesList\"]"));
            IWebElement FirstNote = NotesList.FindElement(By.TagName("li"));
            FirstNote.Click();
            Thread.Sleep(500);

            IWebElement ShareUsername = _webDriver.FindElement(By.XPath("//*[@id=\"shareUsername\"]"));
            IWebElement ShareBtn = _webDriver.FindElement(By.XPath("//*[@id=\"shareBtn\"]"));

            ShareUsername.SendKeys("qwewqrerdsfdgf");
            ShareBtn.Click();
            Thread.Sleep(1000);

            IWebElement Message = _webDriver.FindElement(By.XPath("//*[@id=\"message\"]"));
            IWebElement MessageSpan = Message.FindElement(By.TagName("span"));
            const string ExpectedText = "Пользователь не найден.";

            Assert.Contains(ExpectedText, MessageSpan.Text);
        }


        [Fact]
        public void Test6_OwnerShareWithEmptyFieldShowsError()
        {
            Login("Pavelvankov", "-bz2!_W@zi");
            Thread.Sleep(1000);

            IWebElement NotesList = _webDriver.FindElement(By.XPath("//*[@id=\"notesList\"]"));
            IWebElement FirstNote = NotesList.FindElement(By.TagName("li"));
            FirstNote.Click();
            Thread.Sleep(500);

            IWebElement ShareBtn = _webDriver.FindElement(By.XPath("//*[@id=\"shareBtn\"]"));
            ShareBtn.Click();
            Thread.Sleep(500);

            IWebElement Message = _webDriver.FindElement(By.XPath("//*[@id=\"message\"]"));
            IWebElement MessageSpan = Message.FindElement(By.TagName("span"));
            const string ExpectedText = "Укажите логин пользователя";

            Assert.Contains(ExpectedText, MessageSpan.Text);
        }



        public void Dispose()
        {
            _webDriver.Quit();
        }
    }
}