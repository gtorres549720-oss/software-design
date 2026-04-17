using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using lab4.Models;

namespace BookstoreTests
{
    [TestClass]
    public class PolymorphismTests
    {
        [TestMethod]
        public void TestPolymorphism_GetInfo_Method()
        {
            // Arrange
            Book[] books = new Book[]
            {
                new Book { Title = "Generic Book", Author = "John Smith" },
                new Magazine { Title = "Tech Weekly", IssueNumber = 12 },
                new EBook { Title = "Learn C#", FileSize = "5MB" },
                new Textbook { Title = "Algorithms", Author = "A. Author", Subject = "Computer Science" }
            };

            // Act & Assert - polymorphic dispatch
            Assert.AreEqual("Generic Book by John Smith", books[0].GetInfo());
            Assert.AreEqual("Tech Weekly - Issue 12", books[1].GetInfo());
            Assert.AreEqual("Learn C# (Ebook, 5MB)", books[2].GetInfo());
            Assert.AreEqual("Algorithms by A. Author (Subject: Computer Science)", books[3].GetInfo());
        }

        // Edge case: Book with empty title
        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void TestBookEmptyTitle_ThrowsArgumentException()
        {
            var book = new Book { Title = "", Author = "Author" };
            _ = book.GetInfo();
        }

        // Edge case: Magazine with negative issue number
        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void TestMagazineNegativeIssue_ThrowsArgumentException()
        {
            var magazine = new Magazine { Title = "Tech Weekly", IssueNumber = -5 };
            _ = magazine.GetInfo();
        }

        // Edge case: Magazine with zero issue number
        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void TestMagazineZeroIssue_ThrowsArgumentException()
        {
            var magazine = new Magazine { Title = "Tech Weekly", IssueNumber = 0 };
            _ = magazine.GetInfo();
        }
            
        // Validation: Textbook must have non-empty Subject
        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void TestTextbookEmptySubject_ThrowsArgumentException()
        {
            var textbook = new Textbook { Title = "Algorithms", Author = "A. Author", Subject = "" };
            _ = textbook.GetInfo();
        }
    }
}