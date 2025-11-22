using System.Windows;
using System.Windows.Controls;
using GastroMapWpf.Views;

namespace GastroMapWpf
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            MainFrame.Navigate(new LoginPage(this));
        }

        public void Navigate(Page page) => MainFrame.Navigate(page);
    }
}
