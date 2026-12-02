using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

using System.Diagnostics;
using System.Threading;
using System.ComponentModel;

namespace WpfProgressBarApp
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        
        public MainWindow()
        {
            InitializeComponent();
        }


        private async void buttonStart_Click(object sender, RoutedEventArgs e)
        {
            //Progress<int> progress = new Progress<int>((v) => { progressBar.Value = v; });

            await Task.Run(() =>
            {
                for (int i = 0; i <= 100; i++)
                {
                    progressBar.Value = i;
                    Thread.Sleep(100);
                }
            });


            //BackgroundWorker worker = new()
            //{
            //    WorkerReportsProgress = true,
            //    WorkerSupportsCancellation = true
            //};

            //worker.DoWork += (s, e) =>
            //{
            //    for (int i = 0; i <= 100; i++)
            //    {
            //        Thread.Sleep(100);
            //        worker.ReportProgress(i);
            //    }
            //};

            //worker.ProgressChanged += (s, e) =>
            //{
            //    progressBar.Value = e.ProgressPercentage;
            //};

            //worker.RunWorkerAsync();
        }

        private void buttonReset_Click(object sender, RoutedEventArgs e)
        {
            progressBar.Value = progressBar.Minimum;
        }
    }
}