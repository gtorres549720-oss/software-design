using System;
using System.Text;
using System.Windows.Forms;
using System.Security.Cryptography.X509Certificates;

namespace lab4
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
                return $"{Title} by {Author}";
            }
        }
        public class Magazine : Book
        {
            public int IssueNumber { get; set; }
            public override string GetInfo()
            {
                return $"{Title} by {Author}, Issue {IssueNumber}";
            }
        }
        public class EBook : Book
        {
            public string? FileFormat { get; set; }
            public override string GetInfo()
            {
                return $"{Title} by {Author}, Format: {FileFormat}";
            }
        }

        [TestMethod]
        public void TestbookCreation()
        {
            Book book1 = new Book { Title = "C# Programming", Author = "Johnsmith" };
            Assert.AreEqual("C# Programming", book1.Title);
            Assert.AreEqual("Johnsmith", book1.Author);
        }
        [TestMethod]
        public void TestMagazineCreation()
        {
            Magazine magazine1 = new Magazine { Title = "Tech Weekly", Author = "Jane Doe", IssueNumber = 12 };
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Book[] books = new Book[]
            {
                new Book { Title = "C# Programming", Author = "John Smith" },
                new Magazine { Title = "Tech Weekly", Author = "Jane Doe", IssueNumber = 12 },
                new EBook { Title = "Learn C#", Author = "Alice Johnson", FileFormat = "PDF" }
            };

            var sb = new StringBuilder();
            foreach (var b in books)
            {
                sb.AppendLine(b.GetInfo());
            }

            MessageBox.Show(sb.ToString(), "Books info", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
