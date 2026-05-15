namespace lab5
{
	partial class Form1
	{
		/// <summary>
		///  Required designer variable.
		/// </summary>
		private System.ComponentModel.IContainer components = null;

		/// <summary>
		///  Clean up any resources being used.
		/// </summary>
		/// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
		protected override void Dispose(bool disposing)
		{
			if (disposing && (components != null))
			{
				components.Dispose();
			}
			base.Dispose(disposing);
		}

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnAddBook = new Button();
            btnShowBooks = new Button();
            txtBookTitle = new TextBox();
            listBoxBooks = new ListBox();
            txtAuthorName = new TextBox();
            label1 = new Label();
            label2 = new Label();
            btnUpdateBook = new Button();
            txtBookID = new TextBox();
            label3 = new Label();
            btnDeleteBook = new Button();
            btnSearchBook = new Button();
            SuspendLayout();
            // 
            // btnAddBook
            // 
            btnAddBook.Location = new Point(38, 146);
            btnAddBook.Name = "btnAddBook";
            btnAddBook.Size = new Size(75, 23);
            btnAddBook.TabIndex = 0;
            btnAddBook.Text = "ADD";
            btnAddBook.UseVisualStyleBackColor = true;
            btnAddBook.Click += btnAddBook_Click;
            // 
            // btnShowBooks
            // 
            btnShowBooks.Location = new Point(119, 146);
            btnShowBooks.Name = "btnShowBooks";
            btnShowBooks.Size = new Size(75, 23);
            btnShowBooks.TabIndex = 1;
            btnShowBooks.Text = "Show";
            btnShowBooks.UseVisualStyleBackColor = true;
            btnShowBooks.Click += btnShowBooks_Click;
            // 
            // txtBookTitle
            // 
            txtBookTitle.Location = new Point(38, 117);
            txtBookTitle.Name = "txtBookTitle";
            txtBookTitle.Size = new Size(103, 23);
            txtBookTitle.TabIndex = 3;
            // 
            // listBoxBooks
            // 
            listBoxBooks.FormattingEnabled = true;
            listBoxBooks.ItemHeight = 15;
            listBoxBooks.Location = new Point(396, 12);
            listBoxBooks.Name = "listBoxBooks";
            listBoxBooks.Size = new Size(438, 349);
            listBoxBooks.TabIndex = 4;
            // 
            // txtAuthorName
            // 
            txtAuthorName.Location = new Point(41, 60);
            txtAuthorName.Name = "txtAuthorName";
            txtAuthorName.Size = new Size(100, 23);
            txtAuthorName.TabIndex = 5;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(38, 42);
            label1.Name = "label1";
            label1.Size = new Size(44, 15);
            label1.TabIndex = 6;
            label1.Text = "Author";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(38, 99);
            label2.Name = "label2";
            label2.Size = new Size(59, 15);
            label2.TabIndex = 7;
            label2.Text = "Book Title";
            // 
            // btnUpdateBook
            // 
            btnUpdateBook.Location = new Point(200, 146);
            btnUpdateBook.Name = "btnUpdateBook";
            btnUpdateBook.Size = new Size(75, 23);
            btnUpdateBook.TabIndex = 8;
            btnUpdateBook.Text = "Update";
            btnUpdateBook.UseVisualStyleBackColor = true;
            btnUpdateBook.Click += btnUpdateBook_Click;
            // 
            // txtBookID
            // 
            txtBookID.Location = new Point(215, 60);
            txtBookID.Name = "txtBookID";
            txtBookID.Size = new Size(100, 23);
            txtBookID.TabIndex = 9;
            txtBookID.TextChanged += txtBookID_TextChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(215, 42);
            label3.Name = "label3";
            label3.Size = new Size(18, 15);
            label3.TabIndex = 10;
            label3.Text = "ID";
            // 
            // btnDeleteBook
            // 
            btnDeleteBook.Location = new Point(38, 175);
            btnDeleteBook.Name = "btnDeleteBook";
            btnDeleteBook.Size = new Size(75, 23);
            btnDeleteBook.TabIndex = 11;
            btnDeleteBook.Text = "Delete";
            btnDeleteBook.UseVisualStyleBackColor = true;
            btnDeleteBook.Click += btnDeleteBook_Click;
            // 
            // btnSearchBook
            // 
            btnSearchBook.Location = new Point(38, 12);
            btnSearchBook.Name = "btnSearchBook";
            btnSearchBook.Size = new Size(156, 23);
            btnSearchBook.TabIndex = 12;
            btnSearchBook.Text = "Search";
            btnSearchBook.UseVisualStyleBackColor = true;
            btnSearchBook.Click += btnSearchBook_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(846, 450);
            Controls.Add(btnSearchBook);
            Controls.Add(btnDeleteBook);
            Controls.Add(label3);
            Controls.Add(txtBookID);
            Controls.Add(btnUpdateBook);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtAuthorName);
            Controls.Add(listBoxBooks);
            Controls.Add(txtBookTitle);
            Controls.Add(btnShowBooks);
            Controls.Add(btnAddBook);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button btnShowBooks;
        private Button btnAddBook;
        private ListBox listBoxBooks;
        private TextBox txtBookTitle;
        private TextBox txtAuthorName;
        private Label label1;
        private Label label2;
        private Button btnUpdateBook;
        private TextBox txtBookID;
        private Label label3;
        private Button btnDeleteBook;
        private Button btnSearchBook;
    }
}
