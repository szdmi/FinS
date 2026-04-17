//using Android.Database;
using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FinS.Data;
using Microcharts;
using SkiaSharp;
using System.Collections.ObjectModel;
using System.Transactions;
using System.Collections.Immutable;
using CommunityToolkit.Mvvm.Input;
//using Android.Webkit;

namespace FinS.ViewModels
{
    public partial class HomeViewModel : ObservableObject
    {
        private readonly DB database;

        [ObservableProperty]
        private string[] _currencies = [];

        [ObservableProperty]
        private string[] _categories = [];

        [ObservableProperty]
        private int _yearSelected = 0;

        [ObservableProperty]
        private FinTransaction newTransaction = new FinTransaction();

        [ObservableProperty]
        private string transactionAmount;

        [ObservableProperty]
        private int[] _years = [];

        [ObservableProperty]
        private Chart _balanceChart;

        [ObservableProperty]
        private FinTransaction[] _transactions = [];

        // flags
        [ObservableProperty]
        private bool _isLoading;

        [ObservableProperty]
        private bool _creatingTransaction;

        


        [RelayCommand]
        private void CreateTransaction()
        {
            CreatingTransaction = true;
        }

        [RelayCommand]
        private async Task AddTransaction()
        {

            int value;
            if(!int.TryParse(TransactionAmount,out value))
            {
                
                return;
            }
            
            NewTransaction.amount = value;
            NewTransaction.date = DateTime.Now;
            NewTransaction.balance = currentBalance + value;
            await database.insertNewTransactionAsync(NewTransaction);
            CreatingTransaction = false;
            
        }

        [RelayCommand]
        private void CancelTransaction()
        {
            CreatingTransaction = false;
        }


        public HomeViewModel(DB database)
        {

            this.database = database;
            
        }

        private int currentBalance = 0;

        private bool _isInitialized;
        public async ValueTask InitializeAsync()
        {

            //      database loading
            if (_isInitialized)
            {
                return;
            }
            _isInitialized = true;
            IsLoading = true;

            //Transactions = await database.GetPerYearAsync(DateTime.Now.Year);
            Transactions = await database.GetFinTransactionsAsync();

            var str_categories = await database.getCategoriesAsync();

            Categories = str_categories.Select(t => t.CategoryName).ToArray();

            var str_currencies = await database.getCurrenciesAsync();

            Currencies = str_currencies.Select(t => t.CurrencyCode).ToArray();

            //      creating a chart and loading data
            var entries = Transactions.Select(t => new ChartEntry((float)t.balance)
            {
                Label = t.date.ToString("dd.MM"),
                ValueLabel = t.balance.ToString(),

            }).ToArray();

            BalanceChart = new LineChart { Entries = entries };

            var Latest = Transactions.MaxBy(t => t.date);

            if (Latest != null)
                currentBalance = Latest.balance;

            //      loading array of years for picker 
            int [] yearsUnordered = Transactions.Select(t => t.date.Year).ToArray();
            //int[] yearsUnordered = { 2025, 2026, DateTime.Now.Year, 2027 };

            Array.Sort(yearsUnordered);
            yearsUnordered = yearsUnordered.Distinct().ToArray();

            Years = yearsUnordered;

            IsLoading = false;
        }

        partial void OnYearSelectedChanged(int value)
        {
            Task.Run(async () => await YearChangedAsync());
        }
        public async Task YearChangedAsync()
        {
            IsLoading = true;

            Transactions = await database.GetPerYearAsync(YearSelected);


            //      change data for chart
            var entries = Transactions.Select(t => new ChartEntry((float)t.balance)
            {
                Label = t.date.ToString("dd.MM"),
                ValueLabel = t.balance.ToString(),

            }).ToArray();


            BalanceChart = (entries.Length > 0) ? (new LineChart { Entries = entries }) : (new LineChart { Entries = new[]
            {
                new ChartEntry(0)
                {
                    Label = "No data",
                ValueLabel = "0"
                }
            }
            });
            

            //      loading array of years for picker 
            //int [] yearsUnordered = Transactions.Select(t => t.date.Year).ToArray();
           //int[] yearsUnordered = { 2025, 2026, DateTime.Now.Year, 2027 };

            //Array.Sort(yearsUnordered);
            //yearsUnordered = yearsUnordered.Distinct().ToArray();

            //Years = yearsUnordered;

            IsLoading = false;



        }

    }
}
