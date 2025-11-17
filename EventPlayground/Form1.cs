using static EventPlayground.Events;

namespace EventPlayground
{
    public partial class Form1 : Form
    {
        public event ColorChangedEventHandler ColorChangedEvent;
        public event TextChangedEventHandler TextChangedEvent;

        public Form1()
        {
            InitializeComponent();

            // passing data to multiple subscribers
            ColorChangedEvent += UpdateLabelColor;
            ColorChangedEvent += ShowNotification;

            TextChangedEvent += UpdateLabelText;
        }

        private void UpdateLabelColor(object sender, ColorEventArgs e)
        {
            labelDisplay.ForeColor = e.SelectedColor;
        }

        private void ShowNotification(object sender, ColorEventArgs e)
        {
            MessageBox.Show($"Color changed to: {e.SelectedColor.Name}", "Color Changed", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void UpdateLabelText(object sender, EventArgs e)
        {
            labelDisplay.Text = DateTime.Now.ToString("F");
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnChangeColor_Click(object sender, EventArgs e)
        {
            if (comboColors.SelectedItem == null)
            {
                MessageBox.Show("Please select a color from the dropdown.", "No Color Selected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Color selectedColor = Color.FromName(comboColors.SelectedItem.ToString());

            ColorChangedEvent?.Invoke(this, new ColorEventArgs(selectedColor));
        }

        private void btnChangeText_Click(object sender, EventArgs e)
        {
            TextChangedEvent?.Invoke(this, EventArgs.Empty);
        }
    }
}
