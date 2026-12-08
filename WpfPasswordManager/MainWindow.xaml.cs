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
            var database = ((App)Application.Current).Database;

            await database.InitialiseAsync();

            

            var password = new MasterPassword
            {
                Id = 1,
                Password = passwordBox.passwordRevealed.Text
            };

            // Generate a random salt
            byte[] salt = RandomNumberGenerator.GetBytes(16);

            // Derive the encryption key
            byte[] key = EncryptionService.DeriveKey(
                password.Password,
                salt);

            var repository = new VaultFunctions(database, key);
            long id = await repository.SetMasterPasswordAsync(password);
        }
    }

}