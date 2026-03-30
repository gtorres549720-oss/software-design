using System.Globalization;

namespace Task5OOP
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                int[] numbers = textBox1.Text
                    .Split(',')
                    .Select(int.Parse)
                    .ToArray();

                // Create object
                Sorter sorter = new Sorter(numbers);

                sorter.SortDescending();

                label1.Text = "Descending: " +
                    string.Join(", ", sorter.GetSortedData());
            }
            catch
            {
                MessageBox.Show("Enter valid numbers separated by commas.");
            }
        }
    }
}
