
using SQLite;


namespace FinS.Data
{
    public static class Constants
    {

        public const string DatabaseFilename = "database.db3";

        public const string currency_txt_path = "currencies.txt";
        public const string category_txt_path = "financial_categories_en.txt";

        public const SQLite.SQLiteOpenFlags Flags =
            // open the database in read/write mode
            SQLite.SQLiteOpenFlags.ReadWrite |
            // create the database if it doesn't exist
            SQLite.SQLiteOpenFlags.Create |
            // enable multi-threaded database access
            SQLite.SQLiteOpenFlags.SharedCache;

        public static string DatabasePath =>
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), DatabaseFilename);
    }
    public class DB
    {
        //SQLiteAsyncConnection database;
        private readonly SQLiteAsyncConnection connection;

        /*
        async Task Init()
        {
            if (database is not null)
                return;

            database = new SQLiteAsyncConnection(Constants.DatabasePath, Constants.Flags);
            var result = await database.CreateTableAsync<Transaction>();
        }

        public async Task<List<Transaction>> GetItemsAsync()
        {
            await Init();
            return await database.Table<Transaction>().ToListAsync();
        }

        public async Task<Transaction> GetItemAsync(int id)
        {
            await Init();
            return await database.Table<Transaction>().Where(i => i.ID == id).FirstOrDefaultAsync();
        }

        public async Task<int> SaveItemAsync(Transaction item)
        {
            await Init();
            if (item.ID != 0)
                return await database.UpdateAsync(item);
            else
                return await database.InsertAsync(item);
        }

        public async Task<int> DeleteItemAsync(Transaction item)
        {
            await Init();
            return await database.DeleteAsync(item);
        }

        public async ValueTask CloseConn()
        {
            if(database != null)
                await database.CloseAsync();
            
        }

    */

        public DB()
        {
            var path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "database.db3");
            connection = new SQLiteAsyncConnection(path, Constants.Flags);
        }

        public async Task initializeDatabaseAsync()
        {
            await connection.CreateTableAsync<Category>();
            await connection.CreateTableAsync<Currency>();
            await connection.CreateTableAsync<FinTransaction>();

        }

        public async Task ImportCurrenciesFromFileAsync(string filePath)
        {
            //await initializeDatabaseAsync(); // Убеждаемся, что БД инициализирована
            try
            {
                if (!File.Exists(Constants.currency_txt_path))
                {
                    Console.WriteLine("File currencies.txt not found");
                    return;
                }

                string content = await File.ReadAllTextAsync(filePath);
                // RemoveEmptyEntries уберет лишние пробелы, если они есть
                string[] codes = content.Split(new[] { ' ', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);

                await connection.DeleteAllAsync<Currency>();

                var currencyArray = codes.Select(code => new Currency
                {
                    CurrencyCode = code.Trim().ToUpper()
                }).ToArray();

                // 6. Массовая вставка в БД (транзакцией) — это намного быстрее, чем по одному
                if (currencyArray.Any())
                {
                    await connection.InsertAllAsync(currencyArray);
                }

            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error during import currencies.txt: {ex.Message}");
            }
        }

        public async Task ImportCategoriesFromFileAsync(string filePath)
        {
            //await initializeDatabaseAsync(); // Убеждаемся, что БД инициализирована
            try
            {
                if (!File.Exists(Constants.category_txt_path))
                {
                    Console.WriteLine("File financial_categories_en.txt not found");
                    return;
                }

                string content = await File.ReadAllTextAsync(filePath);
                // RemoveEmptyEntries уберет лишние пробелы, если они есть
                string[] categories = content.Split(new[] { ' ', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);

                await connection.DeleteAllAsync<Category>();

                var categoryArray = categories.Select(category => new Category
                {
                    CategoryName = category.Trim().ToUpper()
                }).ToArray();

                // 6. Массовая вставка в БД (транзакцией) — это намного быстрее, чем по одному
                if (categoryArray.Any())
                {
                    await connection.InsertAllAsync(categoryArray);
                }

            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error during import financial_categories_en.txt: {ex.Message}");
            }
        }
        public async Task SeedDataAsync()
        {
            var firstTransaction = await connection.Table<FinTransaction>().FirstOrDefaultAsync();

            if (firstTransaction == null)

            {
                var transactions = SeedData.GetFinTransactions_test();

                await connection.InsertAllAsync(transactions);
            }

            var firstCurrency = await connection.Table<Currency>().FirstOrDefaultAsync();

            if (firstCurrency == null)
            {
                await ImportCurrenciesFromFileAsync(Constants.currency_txt_path);
            }
            var firstCategory = await connection.Table<Category>().FirstOrDefaultAsync();

            if (firstCategory == null)
            {
                await ImportCategoriesFromFileAsync(Constants.category_txt_path);
            }
        }

        public async Task<FinTransaction[]> GetFinTransactionsAsync() =>
            await connection.Table<FinTransaction>().ToArrayAsync();

        public async Task<Category[]> getCategoriesAsync() =>
            await connection.Table<Category>().ToArrayAsync();

        public async Task<Currency[]> getCurrenciesAsync() =>
            await connection.Table<Currency>().ToArrayAsync();

        public async Task insertNewTransactionAsync(FinTransaction newTransaction)
        {
            await connection.InsertAsync(newTransaction);
        }

        public async Task<FinTransaction[]> GetPerYearAsync(int year)
        {
            try
            {
                //var query = @"SELECT * FROM FinTransaction WHERE strftime('%Y', date) = ?";
                //var perYear = await connection.QueryAsync<FinTransaction>(query, year.ToString());
                //var perYear = await connection.Table<FinTransaction>().Where(i => i.date.Year == year).ToArrayAsync();
                //return perYear.ToArray();

                var startDate = new DateTime(year, 1, 1);
                var endDate = new DateTime(year, 12, 31, 23, 59, 59);

                return await connection.Table<FinTransaction>()
                                       .Where(i => i.date >= startDate && i.date <= endDate)
                                       .ToArrayAsync();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка БД: {ex.Message}");
                return Array.Empty<FinTransaction>();
            }
        }

        public async ValueTask CloseConn()
        {
            if (connection != null)
                await connection.CloseAsync();

        }

    }

}
