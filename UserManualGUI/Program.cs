#nullable disable
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace UserManualGUI
{
    // ==========================================
    // БІЗНЕС-ЛОГІКА (COMPOSITE, MEMENTO)
    // ==========================================

    public class User
    {
        public string Username { get; set; }
        public string Role { get; set; }
        public User(string username, string role) { Username = username; Role = role; }
    }

    public class ArticleVersion
    {
        public DateTime ModifiedDate { get; private set; }
        public string ContentSnapshot { get; private set; }
        public User Author { get; private set; }

        public ArticleVersion(string content, User author)
        {
            ModifiedDate = DateTime.Now;
            ContentSnapshot = content;
            Author = author;
        }
    }

    public interface IDocumentComponent
    {
        string GetTitle();
        void Search(string keyword, List<Article> results);
    }

    public class Article : IDocumentComponent
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Content { get; private set; }
        public List<string> Tags { get; set; }
        public List<ArticleVersion> History { get; private set; }

        public Article(int id, string title, string content, List<string> tags = null)
        {
            Id = id; Title = title; Content = content;
            Tags = tags ?? new List<string>();
            History = new List<ArticleVersion>();
        }

        public void UpdateContent(string newContent, User author)
        {
            History.Add(new ArticleVersion(Content, author));
            Content = newContent;
        }

        public string GetTitle() => Title;

        public void Search(string keyword, List<Article> results)
        {
            if (Title.ToLower().Contains(keyword) || Content.ToLower().Contains(keyword) || Tags.Any(t => t.ToLower().Contains(keyword)))
                results.Add(this);
        }
    }

    public class Section : IDocumentComponent
    {
        public string Title { get; set; }
        public List<IDocumentComponent> Components { get; private set; } = new List<IDocumentComponent>();

        public Section(string title) { Title = title; }
        public void AddComponent(IDocumentComponent component) => Components.Add(component);
        public string GetTitle() => Title;

        public void Search(string keyword, List<Article> results)
        {
            foreach (var component in Components) component.Search(keyword, results);
        }
    }

    public class SearchEngine
    {
        public List<Article> ExecuteSearch(IDocumentComponent root, string keyword)
        {
            var results = new List<Article>();
            if (!string.IsNullOrWhiteSpace(keyword)) root.Search(keyword.ToLower(), results);
            return results;
        }
    }

    // ==========================================
    // ГРАФІЧНИЙ ІНТЕРФЕЙС (GUI) - УКРАЇНСЬКА МОВА
    // ==========================================

    public class MainForm : Form
    {
        private TreeView treeView;
        private RichTextBox txtContent;
        private TextBox txtSearch;
        private Button btnSearch;
        private Button btnSave;
        private Button btnHistory;
        private Label lblArticleTitle;

        private Section rootManual;
        private Article currentArticle;
        private User currentUser;
        private SearchEngine searchEngine;

        public MainForm()
        {
            this.Text = "Система 'Інструкція користувача' — Курсовий проєкт";
            this.Size = new Size(950, 680);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Font = new Font("Segoe UI", 10);

            searchEngine = new SearchEngine();
            currentUser = new User("Станіслав_Адмін", "Адміністратор");

            InitializeUI();
            InitializeData();
            PopulateTreeView();
        }

        private void InitializeUI()
        {
            // Верхня панель пошуку
            Panel topPanel = new Panel { Dock = DockStyle.Top, Height = 70, BackColor = Color.FromArgb(240, 240, 240), Padding = new Padding(15) };
            Label lblSearch = new Label { Text = "Пошук:", Location = new Point(20, 22), AutoSize = true };
            txtSearch = new TextBox { Width = 350, Location = new Point(80, 20) };
            btnSearch = new Button { Text = "Знайти", Location = new Point(440, 18), Width = 110, Height = 32, BackColor = Color.LightSteelBlue };
            btnSearch.Click += BtnSearch_Click;
            topPanel.Controls.AddRange(new Control[] { lblSearch, txtSearch, btnSearch });

            // Навігаційне дерево (зліва)
            treeView = new TreeView { Dock = DockStyle.Left, Width = 300, Font = new Font("Segoe UI", 10) };
            treeView.AfterSelect += TreeView_AfterSelect;

            // Основна область контенту (справа)
            Panel rightPanel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(20), BackColor = Color.White };
            lblArticleTitle = new Label { Text = "Оберіть статтю в меню зліва", Font = new Font("Segoe UI", 16, FontStyle.Bold), Dock = DockStyle.Top, Height = 60 };
            
            txtContent = new RichTextBox { 
                Dock = DockStyle.Fill, 
                BackColor = Color.White, 
                Font = new Font("Segoe UI", 12),
                BorderStyle = BorderStyle.FixedSingle
            };
            
            // Нижня панель кнопок
            Panel bottomPanel = new Panel { Dock = DockStyle.Bottom, Height = 70 };
            btnSave = new Button { Text = "Зберегти зміни", Location = new Point(0, 20), Width = 160, Height = 38, Enabled = false, BackColor = Color.FromArgb(200, 255, 200) };
            btnHistory = new Button { Text = "Історія версій", Location = new Point(180, 20), Width = 160, Height = 38, Enabled = false };
            
            btnSave.Click += BtnSave_Click;
            btnHistory.Click += BtnHistory_Click;
            
            bottomPanel.Controls.AddRange(new Control[] { btnSave, btnHistory });
            rightPanel.Controls.AddRange(new Control[] { txtContent, bottomPanel, lblArticleTitle });

            this.Controls.AddRange(new Control[] { rightPanel, treeView, topPanel });
        }

        private void InitializeData()
        {
            rootManual = new Section("Документація системи");
            
            Section setup = new Section("1. Налаштування системи");
            setup.AddComponent(new Article(1, "Встановлення", "Для встановлення системи запустіть файл setup.exe та дотримуйтесь інструкцій майстра."));
            setup.AddComponent(new Article(2, "Конфігурація", "Відкрийте файл settings.json для налаштування підключення до бази даних."));
            
            Section usage = new Section("2. Робота з програмою");
            usage.AddComponent(new Article(3, "Створення звітів", "Перейдіть у меню 'Файл' -> 'Новий звіт', щоб почати формування документа."));
            usage.AddComponent(new Article(4, "Експорт даних", "Ви можете експортувати результати у форматі PDF або Excel через панель інструментів."));

            rootManual.AddComponent(setup);
            rootManual.AddComponent(usage);
        }

        private void PopulateTreeView()
        {
            treeView.Nodes.Clear();
            TreeNode rootNode = new TreeNode(rootManual.Title) { Tag = rootManual };
            BuildTree(rootNode, rootManual);
            treeView.Nodes.Add(rootNode);
            treeView.ExpandAll();
        }

        private void BuildTree(TreeNode parentNode, Section section)
        {
            foreach (var comp in section.Components)
            {
                TreeNode childNode = new TreeNode(comp.GetTitle()) { Tag = comp };
                if (comp is Section childSection) BuildTree(childNode, childSection);
                parentNode.Nodes.Add(childNode);
            }
        }

        private void TreeView_AfterSelect(object sender, TreeViewEventArgs e)
        {
            if (e.Node.Tag is Article article)
            {
                currentArticle = article;
                lblArticleTitle.Text = article.Title;
                txtContent.Text = article.Content;
                txtContent.ReadOnly = false;
                btnSave.Enabled = true;
                btnHistory.Enabled = true;
            }
            else
            {
                currentArticle = null;
                lblArticleTitle.Text = "Розділ інструкції";
                txtContent.Text = "Будь ласка, оберіть конкретну статтю для перегляду або редагування тексту.";
                txtContent.ReadOnly = true;
                btnSave.Enabled = false;
                btnHistory.Enabled = false;
            }
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (currentArticle != null)
            {
                currentArticle.UpdateContent(txtContent.Text, currentUser);
                MessageBox.Show("Зміни збережено! Попередня версія додана до архіву (Memento).", "Успіх", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void BtnHistory_Click(object sender, EventArgs e)
        {
            if (currentArticle != null && currentArticle.History.Count > 0)
            {
                var last = currentArticle.History.Last();
                MessageBox.Show($"Всього версій: {currentArticle.History.Count}\nОстання зміна: {last.ModifiedDate}\nАвтор: {last.Author.Username}\n\nПопередній вміст:\n{last.ContentSnapshot}", "Історія змін");
            }
            else MessageBox.Show("Історія версій для цієї статті порожня.");
        }

        private void BtnSearch_Click(object sender, EventArgs e)
        {
            var results = searchEngine.ExecuteSearch(rootManual, txtSearch.Text);
            if (results.Count > 0) 
                MessageBox.Show("Знайдено статей: " + string.Join(", ", results.Select(r => r.Title)), "Результати");
            else 
                MessageBox.Show("За вашим запитом нічого не знайдено.", "Пошук");
        }
    }

    static class Program
    {
        [STAThread]
        static void Main()
        {
            // Налаштування для коректного відображення на сучасних моніторах
            Application.SetHighDpiMode(HighDpiMode.SystemAware);
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());
        }
    }
}