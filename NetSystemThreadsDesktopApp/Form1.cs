namespace NetSystemThreadsDesktopApp
{
    public partial class Form1 : Form
    {
        record class ThreadColorBox
        {
            public ThreadColorBox(Brush brush, bool isRanning)
            {
                Brush = brush;
                IsRanning = isRanning;
            }

            public Brush Brush { set; get; }
            public bool IsRanning { set; get; }
        }

        Random random = new Random();
        int boxSize = 10;
        bool isRunningBlue = false;
        bool isRunningRed = false;

        ThreadColorBox blueBox = new(Brushes.DodgerBlue, false);
        ThreadColorBox redBox = new(Brushes.Crimson, false);

        CancellationTokenSource blueTokenSource = new();
        CancellationTokenSource redTokenSource = new();

        public Form1()
        {
            InitializeComponent();

        }

        private void DrawRandomBox(object obj, CancellationToken token)
        {
            if (obj is ThreadColorBox colorBox)
            {
                //while (colorBox.IsRanning)
                while(true)
                {
                    if (token.IsCancellationRequested)
                        break;

                    int x = random.Next(boxSize, this.Width - 2 * boxSize);
                    int y = random.Next(buttonBlueStart.Height + boxSize, this.Height - 2 * boxSize);

                    this.CreateGraphics()
                        .DrawRectangle(new(colorBox.Brush, 2),
                                       new Rectangle(x, y, boxSize, boxSize));
                    Thread.Sleep(200);
                }
            }
        }

        private void buttonBlueStart_Click(object sender, EventArgs e)
        {
            blueBox.IsRanning = true;
            buttonBlueStop.Enabled = true;
            buttonBlueStart.Enabled = false;

            //Thread thread = new Thread(DrawRandomBox);
            //thread.IsBackground = true;
            //thread.Start(blueBox);

            var token = blueTokenSource.Token;


            Task task = new Task(() => DrawRandomBox(blueBox, token), token);
            task.Start();
        }
        private void buttonBlueStop_Click(object sender, EventArgs e)
        {
            blueBox.IsRanning = false;
            buttonBlueStop.Enabled = false;
            buttonBlueStart.Enabled = true;
        }
        private void buttonBlueCancel_Click(object sender, EventArgs e)
        {
            blueTokenSource.Cancel();
            buttonBlueStop.Enabled = false;
            buttonBlueStart.Enabled = false;
        }

        private void buttonRedStart_Click(object sender, EventArgs e)
        {
            redBox.IsRanning = true;
            buttonRedStop.Enabled = true;
            buttonRedStart.Enabled = false;

            //Thread thread = new Thread(DrawRandomBox);
            //thread.IsBackground = true;
            //thread.Start(redBox);

            var token = redTokenSource.Token;

            Task task = new Task(() => DrawRandomBox(redBox, token), token);
            task.Start();
        }
        private void buttonRedStop_Click(object sender, EventArgs e)
        {
            redBox.IsRanning = false;
            buttonRedStop.Enabled = false;
            buttonRedStart.Enabled = true;
        }
        private void buttonRedCancel_Click(object sender, EventArgs e)
        {
            redTokenSource.Cancel();
            buttonRedStop.Enabled = false;
            buttonRedStart.Enabled = false;
        }
    }
}

