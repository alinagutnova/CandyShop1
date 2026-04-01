namespace CandyShop.Models
{
    public class Product
    {
        static private int _counter = 0;

        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Cost { get; set; }

        public Product(string name, string description, decimal cost)
        {
            Name = name;
            Description = description;
            Cost = cost;
            Id = ++_counter;
        }

    }
}
