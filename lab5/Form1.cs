using Microsoft.EntityFrameworkCore;

namespace lab5
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnAddBook_Click(object sender, EventArgs e)
        {
            using (var context = new BookstoreContext())
            {
                Author author = new Author()
                {
                    Name = txtAuthorName.Text
                };

                context.Authors.Add(author);
                context.SaveChanges();

                Book book = new Book()
                {
                    Title = txtBookTitle.Text,
                    AuthorID = author.AuthorID
                };

                context.Books.Add(book);
                context.SaveChanges();

                MessageBox.Show("Book added successfully!");
            }
        }

        private void btnShowBooks_Click(object sender, EventArgs e)
        {
            listBoxBooks.Items.Clear();

            using (var context = new BookstoreContext())
            {
                var books = context.Books
                                   .Include(b => b.Author)
                                   .ToList();

                foreach (var book in books)
                {
                    listBoxBooks.Items.Add(
                        $"{book.BookID} - {book.Title} by {book.Author.Name}"
                    );
                }
            }
        }

        private void btnUpdateBook_Click(object sender, EventArgs e)
        {
            int id = int.Parse(txtBookID.Text);

            using (var context = new BookstoreContext())
            {
                var book = context.Books
                                  .Include(b => b.Author)
                                  .FirstOrDefault(b => b.BookID == id);

                if (book != null)
                {
                    book.Title = txtBookTitle.Text;
                    book.Author.Name = txtAuthorName.Text;

                    context.SaveChanges();

                    MessageBox.Show("Book updated successfully!");
                }
                else
                {
                    MessageBox.Show("Book not found.");
                }
            }
        }

        private void btnDeleteBook_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtBookID.Text, out int id))
            {
                MessageBox.Show("Please enter a valid Book ID.");
                return;
            }

            using (var context = new BookstoreContext())
            {
                var book = context.Books.Find(id);

                if (book != null)
                {
                    context.Books.Remove(book);
                    context.SaveChanges();

                    MessageBox.Show("Book deleted successfully!");
                }
                else
                {
                    MessageBox.Show("Book not found.");
                }
            }
        }

        private void btnSearchBook_Click(object sender, EventArgs e)
        {
            listBoxBooks.Items.Clear();

            using (var context = new BookstoreContext())
            {
                string authorName = txtAuthorName.Text;

                var books = context.Books
                                   .Include(b => b.Author)
                                   .Where(b => b.Author.Name.Contains(authorName))
                                   .ToList();

                foreach (var book in books)
                {
                    listBoxBooks.Items.Add(
                        $"{book.Title} by {book.Author.Name}"
                    );
                }
            }
        }

        private void txtBookID_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
