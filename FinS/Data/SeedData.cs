
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinS.Data
{
    public static class SeedData
    {
        public static List<FinTransaction> GetFinTransactions_test()
        {
            return new List<FinTransaction>{
                new FinTransaction {ID = 1, date = DateTime.Now, amount =  100, kategory = "for Kitchen", currency = "USD", balance = 1000},
                new FinTransaction {ID = 2, date = DateTime.Now, amount =  100, kategory = "food", currency = "USD", balance = 1100},
                new FinTransaction {ID = 3, date = DateTime.Now, amount =  100, kategory = "clothes", currency = "USD", balance = 1200},
                new FinTransaction {ID = 4, date = DateTime.Now, amount = -100, kategory = "food", currency = "USD", balance = 1100},
                new FinTransaction {ID = 5, date = DateTime.Now, amount =  100, kategory = "food", currency = "USD", balance = 1200},
                new FinTransaction {ID = 6, date = DateTime.Now, amount =  100, kategory = "food", currency = "USD", balance = 1300}
            };
        }

        public static List<Category> GetCategories_test()
        {
            return new List<Category>{
                new Category {ID = 1, CategoryName = "food"},
                new Category {ID = 2, CategoryName = "clothes"},
                new Category {ID = 3, CategoryName = "for kitchen"},
                new Category {ID = 4, CategoryName = "car"},
                new Category {ID = 5, CategoryName = "pet"},
                new Category {ID = 6, CategoryName = "home"},
                new Category {ID = 7, CategoryName = "mysc"},

            };
        }

        public static List<Currency> GetCurrencies_test()
        {
            return new List<Currency>{
                new Currency {ID = 1, CurrencyCode = "EUR"},
                new Currency {ID = 2, CurrencyCode = "USD"},
                new Currency {ID = 3, CurrencyCode = "JPY"},
                new Currency {ID = 4, CurrencyCode = "CNY"},
                new Currency {ID = 5, CurrencyCode = "UAH"}
            };
        }
    }
}
