using System;
using System.Windows;

namespace CtCopyTool
{
    /// <summary>
    /// UpdateTypeWindow.xaml の相互作用ロジック
    /// </summary>
    public partial class UpdateTypeWindow : Window
    {
        public int nUpdateType { get; private set; }

        public UpdateTypeWindow()
        {
            InitializeComponent();

            this.Title = this.Title.Replace(App.KEY_REPLACE_CTYEAR, App.SearchYearEnd.ToString(@"D2"));

            nUpdateType = 0;
        }

        private void Window_Closed(object sender, EventArgs e)
        {
            return;
        }

        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            nUpdateType = 1;
            this.Close();
        }

        private void btnNew_Click(object sender, RoutedEventArgs e)
        {
            nUpdateType = 2;
            this.Close();
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            nUpdateType = 0;
            this.Close();
        }
    }
}
