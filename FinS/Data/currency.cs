using SQLite;


namespace FinS.Data
{
    public class Currency
    {
        [PrimaryKey, AutoIncrement]
        public int ID { get; set; }
        public string CurrencyCode { get; set; }


    }
}
