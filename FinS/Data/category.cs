using SQLite;

namespace FinS.Data
{
    public class Category
    {
        [PrimaryKey, AutoIncrement]
        public int ID { get; set; }
        public string CategoryName { get; set;}
    }
}
