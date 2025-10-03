using ApplicationEncryption.ViewModel;
using System.Windows;
using System.Windows.Controls;

namespace ApplicationEncryption
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            DataContext = new MainWindowViewModel();
        }

        private void PasswordBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (DataContext is MainWindowViewModel viewModel)
            {
                viewModel.Password = ((TextBox)sender).Text;
            }
        }


    }
}