using Tracker.Enums;

namespace Tracker.Classes
{
    public class Purchase
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public Category Category { get; set; }
        public DateTime Date {  get; set; }
        public bool IsAlways { get; set; }
        
        public Purchase(string name, Category category, DateTime date, bool isAlways)
        {
            Id = Guid.NewGuid();
            Category = category;
            Date = date;
            IsAlways = isAlways;
        }
    }
}
