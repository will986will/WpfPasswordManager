using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using WpfPasswordManager.Data;
using WpfPasswordManager.Model;
using WpfPasswordManager.Services;

namespace WpfPasswordManager.View.UserControls
{
    /// <summary>
    /// Interaction logic for CreateMasterPasswordBox.xaml
    /// </summary>
    public partial class CreateMasterPasswordBox : Window
    {
        public CreateMasterPasswordBox()
        {
            InitializeComponent();
        }

        public string Answer
        {
            get { return confirmPasswordBox.passwordRevealed.Text; }
        }

        private async void setPasswordBtn_Click(object sender, RoutedEventArgs e)
        {
            string password1 = passwordBox.passwordRevealed.Text;
            string confirmPassword = confirmPasswordBox.passwordRevealed.Text;

            if (string.IsNullOrEmpty(password1))
            {
                password1 = passwordBox.passwordHidden.Password;
            }

            if (string.IsNullOrEmpty(confirmPassword))
            {
                confirmPassword = confirmPasswordBox.passwordHidden.Password;
            }

            // Check if password is empty
            if (string.IsNullOrEmpty(password1))
            {
                MessageBox.Show("Please enter a password.");
                return;
            }

            // Check if passwords match
            if (password1 != confirmPassword)
            {
                MessageBox.Show("Passwords do not match.");
                return;
            }

            var database = ((App)Application.Current).Database;

            //await database.InitialiseAsync();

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
            this.DialogResult = true;
        }
    }
}
