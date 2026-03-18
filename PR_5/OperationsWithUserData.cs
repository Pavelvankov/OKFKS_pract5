using System;
using System.Threading;
using Xunit;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace PR_5
{
    public class OperationsWithUserData : IDisposable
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
        public void Test1_CreateNoteSuccess()
        {
            Login();

            IWebElement NewNoteBtn = _webDriver.FindElement(By.XPath("//*[@id=\"newNoteBtn\"]"));
            NewNoteBtn.Click();
            Thread.Sleep(500);

            IWebElement NoteTitle = _webDriver.FindElement(By.XPath("//*[@id=\"noteTitle\"]"));
            IWebElement NoteContent = _webDriver.FindElement(By.XPath("//*[@id=\"noteContent\"]"));
            IWebElement SaveBtn = _webDriver.FindElement(By.XPath("//*[@id=\"saveBtn\"]"));

            NoteTitle.SendKeys("Тестовая заметка");
            NoteContent.SendKeys("Содержание тестовой заметки");
            SaveBtn.Click();
            Thread.Sleep(2000);

            IWebElement Message = _webDriver.FindElement(By.XPath("//*[@id=\"message\"]"));
            IWebElement MessageSpan = Message.FindElement(By.TagName("span"));
            const string ExpectedText = "Заметка создана";

            Assert.Contains(ExpectedText, MessageSpan.Text);
        }

        [Fact]
        public void Test2_CreateNoteEmptyTitleShowsError()
        {
            Login();

            IWebElement NewNoteBtn = _webDriver.FindElement(By.XPath("//*[@id=\"newNoteBtn\"]"));
            NewNoteBtn.Click();
            Thread.Sleep(500);

            IWebElement NoteTitle = _webDriver.FindElement(By.XPath("//*[@id=\"noteTitle\"]"));
            IWebElement NoteContent = _webDriver.FindElement(By.XPath("//*[@id=\"noteContent\"]"));
            IWebElement SaveBtn = _webDriver.FindElement(By.XPath("//*[@id=\"saveBtn\"]"));

            NoteContent.SendKeys("Содержание без заголовка");
            SaveBtn.Click();
            Thread.Sleep(500);

            string validationMessage = NoteTitle.GetAttribute("validationMessage");
            Assert.False(string.IsNullOrEmpty(validationMessage));
        }

        [Fact]
        public void Test3_CreateNoteEmptyContentSuccess()
        {
            Login();

            IWebElement NewNoteBtn = _webDriver.FindElement(By.XPath("//*[@id=\"newNoteBtn\"]"));
            NewNoteBtn.Click();
            Thread.Sleep(500);

            IWebElement NoteTitle = _webDriver.FindElement(By.XPath("//*[@id=\"noteTitle\"]"));
            IWebElement SaveBtn = _webDriver.FindElement(By.XPath("//*[@id=\"saveBtn\"]"));

            NoteTitle.SendKeys("Заметка без содержания");
            SaveBtn.Click();
            Thread.Sleep(2000);

            IWebElement Message = _webDriver.FindElement(By.XPath("//*[@id=\"message\"]"));
            IWebElement MessageSpan = Message.FindElement(By.TagName("span"));
            const string ExpectedText = "Заметка создана";

            Assert.Contains(ExpectedText, MessageSpan.Text);
        }

        [Fact]
        public void Test4_ViewNoteSuccess()
        {
            Login();
            Thread.Sleep(1000);

            IWebElement NotesList = _webDriver.FindElement(By.XPath("//*[@id=\"notesList\"]"));
            IWebElement FirstNote = NotesList.FindElement(By.TagName("li"));
            FirstNote.Click();
            Thread.Sleep(500);

            IWebElement NoteTitle = _webDriver.FindElement(By.XPath("//*[@id=\"noteTitle\"]"));
            IWebElement NoteContent = _webDriver.FindElement(By.XPath("//*[@id=\"noteContent\"]"));

            Assert.True(NoteTitle.Displayed);
            Assert.True(NoteContent.Displayed);
            Assert.NotEmpty(NoteTitle.GetAttribute("value"));
        }

        [Fact]
        public void Test5_EditNoteSuccess()
        {
            Login();
            Thread.Sleep(1000);

            IWebElement NotesList = _webDriver.FindElement(By.XPath("//*[@id=\"notesList\"]"));
            IWebElement FirstNote = NotesList.FindElement(By.TagName("li"));
            FirstNote.Click();
            Thread.Sleep(500);

            IWebElement NoteTitle = _webDriver.FindElement(By.XPath("//*[@id=\"noteTitle\"]"));
            IWebElement NoteContent = _webDriver.FindElement(By.XPath("//*[@id=\"noteContent\"]"));
            IWebElement SaveBtn = _webDriver.FindElement(By.XPath("//*[@id=\"saveBtn\"]"));

            string newTitle = "Обновлено " + DateTime.Now.Ticks;
            NoteTitle.Clear();
            NoteTitle.SendKeys(newTitle);
            NoteContent.Clear();
            NoteContent.SendKeys("Новое содержание");
            SaveBtn.Click();
            Thread.Sleep(2000);

            IWebElement Message = _webDriver.FindElement(By.XPath("//*[@id=\"message\"]"));
            IWebElement MessageSpan = Message.FindElement(By.TagName("span"));
            const string ExpectedText = "Заметка обновлена";

            Assert.Contains(ExpectedText, MessageSpan.Text);
        }

        [Fact]
        public void Test6_DeleteNoteSuccess()
        {
            Login();
            Thread.Sleep(1000);

            IWebElement NewNoteBtn = _webDriver.FindElement(By.XPath("//*[@id=\"newNoteBtn\"]"));
            NewNoteBtn.Click();
            Thread.Sleep(500);

            IWebElement NoteTitle = _webDriver.FindElement(By.XPath("//*[@id=\"noteTitle\"]"));
            IWebElement NoteContent = _webDriver.FindElement(By.XPath("//*[@id=\"noteContent\"]"));
            IWebElement SaveBtn = _webDriver.FindElement(By.XPath("//*[@id=\"saveBtn\"]"));

            string uniqueTitle = "Для удаления " + DateTime.Now.Ticks;
            NoteTitle.SendKeys(uniqueTitle);
            NoteContent.SendKeys("Будет удалена");
            SaveBtn.Click();
            Thread.Sleep(2000);

            IWebElement Message = _webDriver.FindElement(By.XPath("//*[@id=\"message\"]"));
            IWebElement CloseBtn = Message.FindElement(By.XPath(".//*[contains(@class,'message-close')]"));
            CloseBtn.Click();
            Thread.Sleep(500);

            IWebElement NotesList = _webDriver.FindElement(By.XPath("//*[@id=\"notesList\"]"));
            IWebElement CreatedNote = NotesList.FindElements(By.TagName("li"))[0];
            CreatedNote.Click();
            Thread.Sleep(500);

            IWebElement DeleteBtn = _webDriver.FindElement(By.XPath("//*[@id=\"deleteBtn\"]"));
            DeleteBtn.Click();
            Thread.Sleep(500);

            IAlert alert = _webDriver.SwitchTo().Alert();
            alert.Accept();
            Thread.Sleep(1000);

            IWebElement DeleteMessage = _webDriver.FindElement(By.XPath("//*[@id=\"message\"]"));
            IWebElement MessageSpan = DeleteMessage.FindElement(By.TagName("span"));
            const string ExpectedText = "Заметка удалена";

            Assert.Contains(ExpectedText, MessageSpan.Text);
        }

        [Fact]
        public void Test7_CreateTwoNotesInRow()
        {
            Login();

            IWebElement NewNoteBtn = _webDriver.FindElement(By.XPath("//*[@id=\"newNoteBtn\"]"));
            NewNoteBtn.Click();
            Thread.Sleep(500);

            IWebElement NoteTitle = _webDriver.FindElement(By.XPath("//*[@id=\"noteTitle\"]"));
            IWebElement NoteContent = _webDriver.FindElement(By.XPath("//*[@id=\"noteContent\"]"));
            IWebElement SaveBtn = _webDriver.FindElement(By.XPath("//*[@id=\"saveBtn\"]"));

            NoteTitle.SendKeys("Первая заметка");
            NoteContent.SendKeys("Содержание первой");
            SaveBtn.Click();
            Thread.Sleep(2000);

            IWebElement Message = _webDriver.FindElement(By.XPath("//*[@id=\"message\"]"));
            IWebElement CloseBtn = Message.FindElement(By.XPath(".//*[contains(@class,'message-close')]"));
            CloseBtn.Click();
            Thread.Sleep(500);

            NewNoteBtn.Click();
            Thread.Sleep(500);

            NoteTitle = _webDriver.FindElement(By.XPath("//*[@id=\"noteTitle\"]"));
            NoteContent = _webDriver.FindElement(By.XPath("//*[@id=\"noteContent\"]"));
            SaveBtn = _webDriver.FindElement(By.XPath("//*[@id=\"saveBtn\"]"));

            NoteTitle.SendKeys("Вторая заметка");
            NoteContent.SendKeys("Содержание второй");
            SaveBtn.Click();
            Thread.Sleep(2000);

            Message = _webDriver.FindElement(By.XPath("//*[@id=\"message\"]"));
            IWebElement MessageSpan = Message.FindElement(By.TagName("span"));
            const string ExpectedText = "Заметка создана";

            Assert.Contains(ExpectedText, MessageSpan.Text);
        }

        [Fact]
        public void Test8_EditNoteChangesAreSaved()
        {
            Login();
            Thread.Sleep(1000);

            IWebElement NotesList = _webDriver.FindElement(By.XPath("//*[@id=\"notesList\"]"));
            IWebElement FirstNote = NotesList.FindElement(By.TagName("li"));
            FirstNote.Click();
            Thread.Sleep(500);

            IWebElement NoteTitle = _webDriver.FindElement(By.XPath("//*[@id=\"noteTitle\"]"));
            string newTitle = "Изменено " + DateTime.Now.Ticks;

            NoteTitle.Clear();
            NoteTitle.SendKeys(newTitle);

            IWebElement SaveBtn = _webDriver.FindElement(By.XPath("//*[@id=\"saveBtn\"]"));
            SaveBtn.Click();
            Thread.Sleep(2000);

            IWebElement Message = _webDriver.FindElement(By.XPath("//*[@id=\"message\"]"));
            IWebElement CloseBtn = Message.FindElement(By.XPath(".//*[contains(@class,'message-close')]"));
            CloseBtn.Click();
            Thread.Sleep(500);

            NotesList = _webDriver.FindElement(By.XPath("//*[@id=\"notesList\"]"));
            NotesList.FindElements(By.TagName("li"))[1].Click();
            Thread.Sleep(500);

            NotesList.FindElements(By.TagName("li"))[0].Click();
            Thread.Sleep(500);

            NoteTitle = _webDriver.FindElement(By.XPath("//*[@id=\"noteTitle\"]"));
            string savedTitle = NoteTitle.GetAttribute("value");

            Assert.Equal(newTitle, savedTitle);
        }

        public void Dispose()
        {
            _webDriver.Quit();
        }
    }
}
