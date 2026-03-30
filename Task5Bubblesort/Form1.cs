namespace Task5Bubblesort
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        void BubbleSort(int[] arr)
        {
            int n = arr.Length;
            for (int i = 0; i < n - 1; i++)
            {
                for (int j = 0; j < n - i - 1; j++)
                {
                    if (arr[j] > arr[j + 1])
                    {
                        // swap
                        int temp = arr[j];
                        arr[j] = arr[j + 1];
                        arr[j + 1] = temp;
                    }
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                int[] numbers = textBox1.Text
                    .Split(',')
                    .Select(int.Parse)
                    .ToArray();

                BubbleSort(numbers);

                label1.Text = "Sorted: " + string.Join(", ", numbers);
            }
            catch
            {
                MessageBox.Show("Enter valid numbers separated by commas.");
            }
        }
    }
}
