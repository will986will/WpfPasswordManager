using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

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

        private void setPasswordBtn_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(confirmPasswordBox.passwordRevealed.Text))
            {
                MessageBox.Show("Please enter a password.");
                return;
            }
            if (confirmPasswordBox.passwordRevealed.Text != passwordBox.passwordRevealed.Text)
            {
                MessageBox.Show("Passwords do not match.");
                return;
            }
            this.DialogResult = true;
        }
    }
}
