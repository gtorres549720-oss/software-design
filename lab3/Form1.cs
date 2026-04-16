namespace lab3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        public class Book
        {
            public string? Title { get; set; }
            public string? Author { get; set; }
            public virtual string GetInfo()
            {
                return $"Title: {Title}, Author: {Author}";
            }
        }
        public class Ebook : Book
        {
            public double FileSizeMB { get; set; }
            public string Format { get; set; } = "EPUB";
            public override string GetInfo()
            {
                return $"{Title} (Format: {Format}, Size: {FileSizeMB} MB) - Author: {Author}";
            }
        }
        public class Magazine : Book
        {
            public int IssueNumber { get; set; }
            public override string GetInfo()
            {
                return $"{Title} - Issue: {IssueNumber}";
            }
        }

        public class Textbook : Book
        {
            public string? Subject { get; set; }
            public override string GetInfo()
            {
                return $"{Title} - Subject: {Subject} - Author: {Author}";
            }
        }

        public class AudioBook : Book
        {
            public double DurationMinutes { get; set; }
            public string? Narrator { get; set; }
            public override string GetInfo()
            {
                return $"{Title} - Narrator: {Narrator} - Duration: {DurationMinutes} Min - Author: {Author}";
            }
        }

        private void ProcessBooks(Book[] books)
        {
            listBox1.Items.Clear();
            foreach (var book in books)
            {
                string typeName = book.GetType().Name;
                listBox1.Items.Add($"{typeName}: {book.GetInfo()}");
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            var books = new Book[]
            {
                new Book
                {
                    Title = "BOOKKKK",
                    Author = "TOrres"
                },
                new Magazine
                {
                    Title = "Tech Monthly",
                    Author = "John Doe",
                    IssueNumber = 45
                },
                new Ebook
                {
                    Title = "Polymorphic Behavior",
                    Author = "Gilbert Torres",
                    FileSizeMB = 2.5,
                    Format = "PDF"
                },
                new Textbook
                {
                    Title = "Student Challenge",
                    Author = "Torres",
                    Subject = "Software Design"
                },
                new AudioBook
                {
                    Title = "Learn C# by Listening",
                    Author = "C#",
                    Narrator = "Richfield",
                    DurationMinutes = 90
                },
                new AudioBook
                {
                    Title = "Software Design ",
                    Author = "UM",
                    Narrator = "Gilbert Torres",
                    DurationMinutes = 60
                }
            };

            ProcessBooks(books);
        }
    }
}
