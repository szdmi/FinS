using SQLite;


namespace FinS.Data
{
    public class FinTransaction
    {
        [PrimaryKey, AutoIncrement]
        public int ID { get; set; }
        public DateTime date { get; set; }

        public int amount{ get; set; }
        public string kategory { get; set; }

        public string currency { get; set; }
        public int balance { get; set; }
    }
}
