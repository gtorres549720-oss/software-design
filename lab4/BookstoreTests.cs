using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace BookstoreTests
{
    [TestClass]
    public class PolymorphismTests
    {
        // Base class
        public class Book
        {
            public string? Title { get; set; }
            public string? Author { get; set; }

            // Default behavior: uses Title and Author
            // Validate Title to catch empty-title edge case.
            public virtual string GetInfo()
            {
                if (string.IsNullOrWhiteSpace(Title))
                {
                    throw new ArgumentException("Title cannot be empty.", nameof(Title));
                }

                return $"{Title} by {Author}";
            }
        }

        // Derived class: formats as "Title - Issue X"
        public class Magazine : Book
        {
            public int IssueNumber { get; set; }

            public override string GetInfo()
            {
                if (IssueNumber <= 0)
                {
                    throw new ArgumentException("IssueNumber must be greater than zero.", nameof(IssueNumber));
                }

                return $"{Title} - Issue {IssueNumber}";
            }
        }

        // Derived class: formats as "Title (Ebook, Size)"
        public class EBook : Book
        {
            public string? FileSize { get; set; }

            public override string GetInfo()
            {
                return $"{Title} (Ebook, {FileSize})";
            }
        }

        // New: Textbook with Subject validation
        public class Textbook : Book
        {
            public string? Subject { get; set; }

            public override string GetInfo()
            {
                if (string.IsNullOrWhiteSpace(Subject))
                {
                    throw new ArgumentException("Subject cannot be empty for a textbook.", nameof(Subject));
                }

                return $"{Title} by {Author} (Subject: {Subject})";
            }
        }

        [TestMethod]
        public void TestPolymorphism_GetInfo_Method()
        {
            // Arrange
            Book[] books = new Book[]
            {
                new Book { Title = "Generic Book", Author = "John Smith" },
                new Magazine { Title = "Tech Weekly", IssueNumber = 12 },
                new EBook { Title = "Learn C#", FileSize = "5MB" }
            };

           
            Assert.AreEqual("Generic Book by John Smith", books[0].GetInfo());
            Assert.AreEqual("Tech Weekly - Issue 12", books[1].GetInfo());
            Assert.AreEqual("Learn C# (Ebook, 5MB)", books[2].GetInfo());
        }


       
    }
}
