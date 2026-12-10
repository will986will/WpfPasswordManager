using System.Configuration;
using System.Data;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Shapes;
using WpfPasswordManager.Services;

namespace WpfPasswordManager
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        public DatabaseService Database { get; private set; } = null!;
        public VaultService Vault { get; private set; } = null!;

        protected override async void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            try
            {
                string workingDirectory = Environment.CurrentDirectory;
                string projectDirectory = Directory.GetParent(workingDirectory).Parent.FullName;
                string dbPath = System.IO.Path.Combine(projectDirectory + "\\DB\\vault.db");

                if (!File.Exists(dbPath))
                {
                    MessageBoxResult result = MessageBox.Show("Database not found, would you like to create a new one?", "DB not found!", MessageBoxButton.YesNo, MessageBoxImage.Exclamation);
                    if (result == MessageBoxResult.No)
                    {
                        Application.Current.Shutdown();
                    }
                    Database = new DatabaseService(dbPath);

                    // Create the database tables if they don't exist.
                    await Database.InitialiseAsync();
                    Vault = new VaultService(Database);
                    var createMasterPasswordWindow = new View.UserControls.CreateMasterPasswordBox();

                    if (createMasterPasswordWindow.ShowDialog() == true)
                    {
                        var mainWindow = new MainWindow();
                        MainWindow = mainWindow;
                        mainWindow.Show();
                    }
                }
                else
                {
                    Database = new DatabaseService(dbPath);

                    // Create the database tables if they don't exist.
                    await Database.InitialiseAsync();
                    // Create the vault service
                    Vault = new VaultService(Database);

                    // Open the main window once initialisation succeeds.
                    var mainWindow = new MainWindow();
                    MainWindow = mainWindow;
                    mainWindow.Show();
                } 
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "The password manager could not initialise its database.\n\n"
                    + ex.Message,
                    "Startup Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);

                Application.Current.Shutdown();
            }
        }
    }
}
