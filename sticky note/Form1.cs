namespace sticky_note
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog
            {
                Filter = "Rich Text Format (*.rtf)|*.rtf",
                Title = "Open a saved note"
            };

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    richTextBox1.SaveFile(saveFileDialog.FileName);
                    MessageBox.Show("Notes saved successfully", "successs");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error saving File:" + ex.Message.ToString());
                }
            }

        }

        private void button3_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog
            {
                Filter = "Rich Text Format (*.rtf)|*.rtf",
                Title = "Open a saved note"
            };

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    richTextBox1.LoadFile(openFileDialog.FileName);
                    MessageBox.Show("Notes loaded successfully", "successs");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading File:" + ex.Message.ToString());
                }
            }

        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure to clear all note ??", "Conform"
             , MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                richTextBox1.Clear();
            }

        }

        private void button4_Click(object sender, EventArgs e)
        {

        }
    }
}
