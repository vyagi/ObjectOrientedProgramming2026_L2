namespace InvoiceApplication
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void openButton_Click(object sender, EventArgs e)
        {
            var path = pathTextBox.Text;

            if (!File.Exists(path))
            {
                MessageBox.Show("The specified file does not exist");
                return;
            }

            var content = File.ReadAllText(path);

            resultTextBox.Text = content.Replace(";", "\t");
        }

        private void categoryButton_Click(object sender, EventArgs e)
        {
            var path = pathTextBox.Text;

            if (!File.Exists(path))
            {
                MessageBox.Show("The specified file does not exist");
                return;
            }

            var lines = File.ReadAllLines(path);

            var dictionary = new Dictionary<string, decimal>();

            for (int i = 1; i < lines.Length; i++)
            {
                var line = lines[i];
                var fragments = line.Split(";");

                var category = fragments[1];
                var price = decimal.Parse(fragments[3]);

                if (dictionary.ContainsKey(category))
                    dictionary[category] += price;
                else
                    dictionary[category] = price;
            }

            resultTextBox.Text = "Category\tTotal\r\n";

            foreach (var key in dictionary.Keys)
                resultTextBox.Text += $"{key}\t{dictionary[key]}\r\n";
        }
    }
}
