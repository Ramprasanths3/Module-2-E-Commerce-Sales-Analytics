using Module_2_E_Commerce_Sales_Analytics_Engine.src.Models;

namespace ECommerceSalesAnalytics.Services
{
    public class OrderAnalytics
    {
        private readonly List<Order> _orders;

        public OrderAnalytics(List<Order> orders)
        {
            _orders = orders;
        }

        // 1. Get delivered orders
        public IEnumerable<Order> GetDeliveredOrders()
        {
            return _orders.Where(o => o.IsDelivered);
        }

        // 2. Get high-value orders (above 500)
        public IEnumerable<Order> GetHighValueOrders()
        {
            return _orders.Where(o => o.TotalAmount > 500);
        }

        // 3. Get Electronics orders
        public IEnumerable<Order> GetElectronicsOrders()
        {
            return _orders.Where(o => o.Category == "Electronics");
        }

        // 4. Calculate total revenue
        public decimal GetTotalRevenue()
        {
            return _orders.Sum(o => o.TotalAmount);
        }

        // 5. Find highest-value order
        public Order? GetHighestValueOrder()
        {
            return _orders.MaxBy(o => o.TotalAmount);
        }

        // 6. Group orders by category
        public IEnumerable<IGrouping<string, Order>> GroupByCategory()
        {
            return _orders.GroupBy(o => o.Category);
        }

        // 7. Count delivered orders
        public int GetDeliveredCount()
        {
            return _orders.Count(o => o.IsDelivered);
        }

        // 8. Count pending orders
        public int GetPendingCount()
        {
            return _orders.Count(o => !o.IsDelivered);
        }

        // 9. Sort orders by amount (highest first)
        public IEnumerable<Order> SortByAmount()
        {
            return _orders.OrderByDescending(o => o.TotalAmount);
        }
    }
}
