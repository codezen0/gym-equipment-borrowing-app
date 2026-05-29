using SQLite;
namespace GymEquipmentBorrowingApp
{
    public partial class App : Application
    {
        public static string DatabasePath { get; private set; }

        public App(string databasePath)
        {
            InitializeComponent();
            DatabasePath = databasePath;
            MainPage = new NavigationPage(new LoginPage());
        }

        public App()
        {
            InitializeComponent();
             

            // Set a default database path if not provided
            DatabasePath = Path.Combine(FileSystem.AppDataDirectory, "GymApp.db");
            MainPage = new NavigationPage(new LoginPage());
        }


        public static class DatabaseHelper
        {
            static SQLiteConnection db;

            public static void Init()
            {
                if (db != null) return;

                if (string.IsNullOrEmpty(App.DatabasePath))
                    throw new InvalidOperationException("DatabasePath must be specified");

                db = new SQLiteConnection(App.DatabasePath);
                db.CreateTable<User>();
            }

            public static bool RegisterUser(string username, string password)
            {
                var existing = db.Table<User>().FirstOrDefault(u => u.Username == username);
                if (existing != null)
                    return false;

                var user = new User { Username = username, Password = password };
                db.Insert(user);
                return true;
            }
        }
    }
}