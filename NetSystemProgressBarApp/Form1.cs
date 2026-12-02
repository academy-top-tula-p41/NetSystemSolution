namespace NetSystemProgressBarApp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void buttonStart_Click(object sender, EventArgs e)
        {
            Task.Run(async () =>
            {
                for (int i = progressBar.Minimum; i <= progressBar.Maximum; i++)
                {
                    //progressBar.Value = i;
                    progressBar.PerformStep();
                    Thread.Sleep(100);
                }
            });
            
        }

        private void buttonReset_Click(object sender, EventArgs e)
        {
            progressBar.Value = progressBar.Minimum;
        }
    }
}
