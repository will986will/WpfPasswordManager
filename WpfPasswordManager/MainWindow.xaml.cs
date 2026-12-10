using Microsoft.Data.Sqlite;
using System.IO;
using System.Net;
using System.Security.Cryptography;
using System.Windows;
using WpfPasswordManager.Data;
using WpfPasswordManager.Model;
using WpfPasswordManager.Services;
using WpfPasswordManager.ViewModel;

namespace WpfPasswordManager
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            MainWindowViewModel vm = new MainWindowViewModel();
            DataContext = vm;
        }
        async void loginBtn_Click(object sender, RoutedEventArgs e)
        {
            if(passwordBox.passwordRevealed.Text == "")
            {
                invalidPasswordText.Text = "Please enter a password.";
                invalidPasswordText.Visibility = Visibility.Visible;
            }
        }
    }

}