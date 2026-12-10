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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace WpfPasswordManager.View.UserControls
{
    /// <summary>
    /// Interaction logic for ToggleablePasswordBox.xaml
    /// </summary>
    public partial class ToggleablePasswordBox : UserControl
    {
        bool passHidden = true;
        private bool _suspendChangeHandlers;
        public ToggleablePasswordBox()
        {
            InitializeComponent();
        }

        public static readonly DependencyProperty PasswordProperty =
            DependencyProperty.Register(
                nameof(Password),
                typeof(string),
                typeof(ToggleablePasswordBox),
                new FrameworkPropertyMetadata(string.Empty, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, OnPasswordPropertyChanged));

        public string Password
        {
            get => (string)GetValue(PasswordProperty);
            set => SetValue(PasswordProperty, value);
        }

        private static void OnPasswordPropertyChanged(DependencyObject obj, DependencyPropertyChangedEventArgs e)
        {
            var control = (ToggleablePasswordBox)obj;

            if (control._suspendChangeHandlers)
            {
                return;
            }

            control._suspendChangeHandlers = true;

            try
            {
                string password = e.NewValue as string ?? string.Empty;

                if (control.passwordRevealed.Text != password)
                {
                    control.passwordRevealed.Text = password;
                }

                if (control.passwordHidden.Password != password)
                {
                    control.passwordHidden.Password = password;
                }
            }
            finally
            {
                control._suspendChangeHandlers = false;
            }
        }

        private void passwordHidden_PasswordChanged(object sender, RoutedEventArgs e)
        {
            if (_suspendChangeHandlers)
            {
                return;
            }

            _suspendChangeHandlers = true;

            try
            {
                string password = passwordHidden.Password;

                SetCurrentValue(PasswordProperty, password);

                if (passwordRevealed.Text != password)
                {
                    passwordRevealed.Text = password;
                }
            }
            finally
            {
                _suspendChangeHandlers = false;
            }
            if (string.IsNullOrEmpty(passwordHidden.Password))
            {
                tbPlaceholder.Visibility = Visibility.Visible;
            }
            else
            {
                tbPlaceholder.Visibility = Visibility.Hidden;
            }
        }

        private void passwordRevealed_PasswordChanged(object sender, TextChangedEventArgs e)
        {
            if (_suspendChangeHandlers)
            {
                return;
            }

            _suspendChangeHandlers = true;

            try
            {
                string password = passwordRevealed.Text;

                SetCurrentValue(PasswordProperty, password);

                if (passwordHidden.Password != password)
                {
                    passwordHidden.Password = password;
                }
            }
            finally
            {
                _suspendChangeHandlers = false;
            }
            if (string.IsNullOrEmpty(passwordRevealed.Text))
            {
                tbPlaceholder.Visibility = Visibility.Visible;
            }
            else
            {
                tbPlaceholder.Visibility = Visibility.Hidden;
            }
        }

        private void btnToggle_Click(object sender, RoutedEventArgs e)
        {
            if (passHidden)
            {
                passwordRevealed.Visibility = Visibility.Visible;
                passwordHidden.Visibility = Visibility.Hidden;
                btnShow.Content = "o";
            }
            else
            {
                passwordRevealed.Visibility = Visibility.Hidden;
                passwordHidden.Visibility = Visibility.Visible;
                btnShow.Content = "●";
            }
            passHidden = !passHidden;
        }


    }
}
