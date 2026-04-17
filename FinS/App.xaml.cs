using FinS.Data;

namespace FinS
{
    public partial class App : Application
    {
        private readonly DB _database;

        public App(DB db)
        {
            InitializeComponent();

            MainPage = new AppShell();
            _database = db;
        }

        protected override async void OnStart()
        {
            
            base.OnStart();
            await _database.initializeDatabaseAsync();
            await _database.SeedDataAsync();
        }
    }
}
