using System.Globalization;

namespace Recipe_Writer
{
    internal static class Program
    {
        public static ApplicationContext appContext;
        public static DBConnection DbConn;

        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            ApplyLocalization();

            // Global DB connection
            DbConn = new DBConnection();

            // Ensures DB exists and is valid before any UI
            InitializeDatabase();

            // Launches the main form through an ApplicationContext
            appContext = new ApplicationContext(new frmMain());
            Application.Run(appContext);
        }

        private static void ApplyLocalization()
        {
            // Reads the saved application language code
            string appLanguageCode = Settings.Default.AppLanguageCode;

            // If empty, default to English
            if (string.IsNullOrWhiteSpace(appLanguageCode))
            {
                appLanguageCode = "en";
                Settings.Default.AppLanguageCode = appLanguageCode;
                Settings.Default.Save();
            }

            // Applies the culture before any form is created
            CultureInfo culture = new CultureInfo(appLanguageCode);
            Thread.CurrentThread.CurrentCulture = culture;
            Thread.CurrentThread.CurrentUICulture = culture;
        }

        private static void InitializeDatabase()
        {
            string dbPath = Path.Combine(Application.StartupPath, "recipe-album.db");

            if (!File.Exists(dbPath))
            {
                MessageBox.Show(strings.DBfileNotFound + "\n" + strings.DBWillBeBuiltWithInitialData,
                    strings.Information, MessageBoxButtons.OK, MessageBoxIcon.Information);

                DbConn.CreateFile();
                DbConn.Open();
                DbConn.CreateTables();
                DbConn.InsertInitialData();
                return;
            }

            DbConn.Open();

            bool isDBValid = DbConn.CheckDBIntegrity();
            if (!isDBValid)
            {
                MessageBox.Show(strings.ErrorDatabaseCorrupted + "\n" + strings.DBWillBeBuiltWithInitialData,
                    strings.Information, MessageBoxButtons.OK, MessageBoxIcon.Information);

                DbConn.CreateTables();
                DbConn.InsertInitialData();
            }
        }

        public static void SwitchMainForm(Form newForm)
        {
            Form oldForm = appContext.MainForm;
            appContext.MainForm = newForm;

            newForm.Show();
            oldForm.Close();
        }
    }
}