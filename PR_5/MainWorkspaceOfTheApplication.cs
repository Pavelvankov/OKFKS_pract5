using System;
using System.Threading;
using Xunit;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace PR_5
{
    public class MainWorkspaceOfTheApplication : IDisposable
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
        public void Test1_MainInterfaceAfterLogin()
        {
            Login();

            IWebElement NotesSection = _webDriver.FindElement(By.XPath("//*[@id=\"notesSection\"]"));
            IWebElement UserPanel = _webDriver.FindElement(By.XPath("//*[@id=\"userPanel\"]"));
            IWebElement WelcomeText = _webDriver.FindElement(By.XPath("//*[@id=\"welcomeText\"]"));

            Assert.True(NotesSection.Displayed);
            Assert.True(UserPanel.Displayed);
            Assert.True(WelcomeText.Displayed);
        }

        [Fact]
        public void Test2_BasicControl()
        {
            Login();

            IWebElement LogoutBtn = _webDriver.FindElement(By.XPath("//*[@id=\"logoutBtn\"]"));
            IWebElement NewNoteBtn = _webDriver.FindElement(By.XPath("//*[@id=\"newNoteBtn\"]"));
            IWebElement SearchInput = _webDriver.FindElement(By.XPath("//*[@id=\"searchInput\"]"));
            IWebElement NoteScopeFilter = _webDriver.FindElement(By.XPath("//*[@id=\"noteScopeFilter\"]"));
            IWebElement NotesList = _webDriver.FindElement(By.XPath("//*[@id=\"notesList\"]"));

            Assert.True(LogoutBtn.Displayed);
            Assert.True(NewNoteBtn.Displayed);
            Assert.True(SearchInput.Displayed);
            Assert.True(NoteScopeFilter.Displayed);
            Assert.True(NotesList.Displayed);
        }

        [Fact]
        public void Test3_NewNoteButtonOpen()
        {
            Login();

            IWebElement NewNoteBtn = _webDriver.FindElement(By.XPath("//*[@id=\"newNoteBtn\"]"));
            NewNoteBtn.Click();
            Thread.Sleep(500);

            IWebElement NoteForm = _webDriver.FindElement(By.XPath("//*[@id=\"noteForm\"]"));
            IWebElement NoteTitle = _webDriver.FindElement(By.XPath("//*[@id=\"noteTitle\"]"));
            IWebElement NoteContent = _webDriver.FindElement(By.XPath("//*[@id=\"noteContent\"]"));
            IWebElement EditorTitle = _webDriver.FindElement(By.XPath("//*[@id=\"editorTitle\"]"));
            const string ExpectedText = "Новая заметка";

            Assert.True(NoteForm.Displayed);
            Assert.True(NoteTitle.Displayed);
            Assert.True(NoteContent.Displayed);
            Assert.Equal(ExpectedText, EditorTitle.Text);
        }

        [Fact]
        public void Test4_SelectNoteOpenInEditor()
        {
            Login();
            Thread.Sleep(1000);

            IWebElement NotesList = _webDriver.FindElement(By.XPath("//*[@id=\"notesList\"]"));
            IWebElement FirstNote = NotesList.FindElement(By.TagName("li"));
            FirstNote.Click();
            Thread.Sleep(500);

            IWebElement NoteTitle = _webDriver.FindElement(By.XPath("//*[@id=\"noteTitle\"]"));
            IWebElement EditorTitle = _webDriver.FindElement(By.XPath("//*[@id=\"editorTitle\"]"));
            string ExpectedText = "Редактирование заметки";

            Assert.True(NoteTitle.Displayed);
            Assert.Contains(ExpectedText, EditorTitle.Text);
        }

        [Fact]
        public void Test5_CreateNoteChange()
        {
            Login();

            IWebElement NewNoteBtn = _webDriver.FindElement(By.XPath("//*[@id=\"newNoteBtn\"]"));
            NewNoteBtn.Click();
            Thread.Sleep(500);

            IWebElement NoteTitle = _webDriver.FindElement(By.XPath("//*[@id=\"noteTitle\"]"));
            IWebElement NoteContent = _webDriver.FindElement(By.XPath("//*[@id=\"noteContent\"]"));
            IWebElement SaveBtn = _webDriver.FindElement(By.XPath("//*[@id=\"noteForm\"]//*[@type='submit']"));

            NoteTitle.SendKeys("Тест заметки");
            NoteContent.SendKeys("Тест");
            SaveBtn.Click();
            Thread.Sleep(2000);

            IWebElement Message = _webDriver.FindElement(By.XPath("//*[@id=\"message\"]"));
            const string ExpectedText = "Заметка создана";

            Assert.Contains(ExpectedText, Message.Text);
        }

        [Fact]
        public void Test6_CreatedNoteInList()
        {
            Login();

            const string uniqueTitle = "Тест wqewq";

            IWebElement NewNoteBtn = _webDriver.FindElement(By.XPath("//*[@id=\"newNoteBtn\"]"));
            NewNoteBtn.Click();
            Thread.Sleep(500);

            IWebElement NoteTitle = _webDriver.FindElement(By.XPath("//*[@id=\"noteTitle\"]"));
            IWebElement NoteContent = _webDriver.FindElement(By.XPath("//*[@id=\"noteContent\"]"));
            IWebElement SaveBtn = _webDriver.FindElement(By.XPath("//*[@id=\"noteForm\"]//*[@type='submit']"));

            NoteTitle.SendKeys(uniqueTitle);
            NoteContent.SendKeys("Тест");
            SaveBtn.Click();
            Thread.Sleep(2000);

            bool noteFound = _webDriver.PageSource.Contains(uniqueTitle);
            Assert.True(noteFound);
        }

        [Fact]
        public void Test7_ShareBlockOwnNote()
        {
            Login();
            Thread.Sleep(1000);

            IWebElement NotesList = _webDriver.FindElement(By.XPath("//*[@id=\"notesList\"]"));
            IWebElement FirstNote = NotesList.FindElement(By.TagName("li"));
            FirstNote.Click();
            Thread.Sleep(500);

            IWebElement ShareBlock = _webDriver.FindElement(By.XPath("//*[@id=\"shareBlock\"]"));
            IWebElement ShareUsername = _webDriver.FindElement(By.XPath("//*[@id=\"shareUsername\"]"));
            IWebElement ShareBtn = _webDriver.FindElement(By.XPath("//*[@id=\"shareBtn\"]"));
            IWebElement SharedUsersList = _webDriver.FindElement(By.XPath("//*[@id=\"sharedUsersList\"]"));

            Assert.True(ShareBlock.Displayed);
            Assert.True(ShareUsername.Displayed);
            Assert.True(ShareBtn.Displayed);
            Assert.True(SharedUsersList.Displayed);
        }

        [Fact]
        public void Test8_ShareBlockHasCorrectText()
        {
            Login();
            Thread.Sleep(1000);

            IWebElement NotesList = _webDriver.FindElement(By.XPath("//*[@id=\"notesList\"]"));
            IWebElement FirstNote = NotesList.FindElement(By.TagName("li"));
            FirstNote.Click();
            Thread.Sleep(500);

            IWebElement ShareBlock = _webDriver.FindElement(By.XPath("//*[@id=\"shareBlock\"]"));
            string shareText = ShareBlock.Text;

            Assert.Contains("Совместный доступ", shareText);
            Assert.Contains("Введите логин пользователя", shareText);
            Assert.Contains("Пользователи с доступом", shareText);
        }

        [Fact]
        public void Test9_ShareControl()
        {
            Login();
            Thread.Sleep(1000);

            IWebElement NotesList = _webDriver.FindElement(By.XPath("//*[@id=\"notesList\"]"));
            IWebElement FirstNote = NotesList.FindElement(By.TagName("li"));
            FirstNote.Click();
            Thread.Sleep(500);

            IWebElement ShareUsername = _webDriver.FindElement(By.XPath("//*[@id=\"shareUsername\"]"));
            IWebElement ShareBtn = _webDriver.FindElement(By.XPath("//*[@id=\"shareBtn\"]"));

            Assert.True(ShareUsername.Displayed);
            Assert.True(ShareBtn.Displayed);
        }

        [Fact]
        public void Test10_ShareNoteShowsSuccessMessage()
        {
            Login();
            Thread.Sleep(1000);

            IWebElement NotesList = _webDriver.FindElement(By.XPath("//*[@id=\"notesList\"]"));
            IWebElement FirstNote = NotesList.FindElement(By.TagName("li"));
            FirstNote.Click();
            Thread.Sleep(500);

            IWebElement ShareUsername = _webDriver.FindElement(By.XPath("//*[@id=\"shareUsername\"]"));
            IWebElement ShareBtn = _webDriver.FindElement(By.XPath("//*[@id=\"shareBtn\"]"));

            ShareUsername.SendKeys("pavel");
            ShareBtn.Click();
            Thread.Sleep(1000);

            IWebElement Message = _webDriver.FindElement(By.XPath("//*[@id=\"message\"]"));
            const string ExpectedText = "Доступ успешно выдан";

            Assert.Contains(ExpectedText, Message.Text);
        }

        [Fact]
        public void Test11_ShareNoteShowsFailMessage()
        {
            Login();
            Thread.Sleep(1000);

            IWebElement NotesList = _webDriver.FindElement(By.XPath("//*[@id=\"notesList\"]"));
            IWebElement FirstNote = NotesList.FindElement(By.TagName("li"));
            FirstNote.Click();
            Thread.Sleep(500);

            IWebElement ShareUsername = _webDriver.FindElement(By.XPath("//*[@id=\"shareUsername\"]"));
            IWebElement ShareBtn = _webDriver.FindElement(By.XPath("//*[@id=\"shareBtn\"]"));

            ShareUsername.SendKeys("sdawdeawe");
            ShareBtn.Click();
            Thread.Sleep(1000);

            IWebElement Message = _webDriver.FindElement(By.XPath("//*[@id=\"message\"]"));
            const string ExpectedText = "Пользователь не найден.";

            Assert.Contains(ExpectedText, Message.Text);
        }

        [Fact]
        public void Test12_RevokeShareShowsSuccessMessage()
        {
            Login();
            Thread.Sleep(1000);

            IWebElement NotesList = _webDriver.FindElement(By.XPath("//*[@id=\"notesList\"]"));
            IWebElement FirstNote = NotesList.FindElement(By.TagName("li"));
            FirstNote.Click();
            Thread.Sleep(500);

            IWebElement ShareUsername = _webDriver.FindElement(By.XPath("//*[@id=\"shareUsername\"]"));
            IWebElement ShareBtn = _webDriver.FindElement(By.XPath("//*[@id=\"shareBtn\"]"));
            ShareUsername.SendKeys("pavel");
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
        public void Test13_ShareWithEmptyFieldShowsError()
        {
            Login();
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
