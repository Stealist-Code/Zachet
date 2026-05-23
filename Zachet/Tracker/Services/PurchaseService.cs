using Tracker.Classes;

namespace Tracker.Services
{
    public class PurchaseService
    {
        public void CreatePurhase()
        {
            var purchases = new List<Purchase>
            {
                new Purchase("Ресторан", Enums.Category.Развлечения, DateTime.Now, false),
                new Purchase("Больница", Enums.Category.Здоровье, DateTime.Now, true)
            };

            PurchaseData.Purchases.AddRange(purchases);
        }
    }
}
