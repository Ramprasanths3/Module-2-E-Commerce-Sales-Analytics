
using Module_2_E_Commerce_Sales_Analytics_Engine.src.Data;
using Module_2_E_Commerce_Sales_Analytics_Engine.src.Models;
using ECommerceSalesAnalytics.Services;

namespace Module_2_E_Commerce_Sales_Analytics_Engine
{
    class Program
    {
        static void Main(string[] args)
        {
            // Get sample orders
            List<Order> orders = OrderData.GetOrder();

            // Create analytics object
            OrderAnalytics analytics = new OrderAnalytics(orders);

            Console.WriteLine("===== E-COMMERCE SALES ANALYTICS =====");

            // 1. Delivered Orders
            Console.WriteLine("\n1. DELIVERED ORDERS");

            analytics.GetDeliveredOrders()
                .ToList()
                .ForEach(o => Console.WriteLine(
                    $"{o.OrderId} | {o.CustomerName} | {o.TotalAmount}"));

            // 2. High Value Orders
            Console.WriteLine("\n2. HIGH VALUE ORDERS (> 500)");

            analytics.GetHighValueOrders()
                .ToList()
                .ForEach(o => Console.WriteLine(
                    $"{o.CustomerName} | {o.TotalAmount}"));

            // 3. Electronics Orders
            Console.WriteLine("\n3. ELECTRONICS ORDERS");

            analytics.GetElectronicsOrders()
                .ToList()
                .ForEach(o => Console.WriteLine(
                    $"{o.CustomerName} | {o.TotalAmount}"));

            // 4. Total Revenue
            Console.WriteLine("\n4. TOTAL SALES REVENUE");

            Console.WriteLine(analytics.GetTotalRevenue());

            // 5. Highest Value Order
            Console.WriteLine("\n5. HIGHEST VALUE ORDER");

            var highest = analytics.GetHighestValueOrder();

            Console.WriteLine(
                $"{highest?.CustomerName} | {highest?.TotalAmount}");

            // 6. Category-wise Orders
            Console.WriteLine("\n6. CATEGORY-WISE ORDERS");

            analytics.GroupByCategory()
                .ToList()
                .ForEach(group => Console.WriteLine(
                    $"{group.Key} | Orders: {group.Count()} | Sales: {group.Sum(o => o.TotalAmount)}"));

            // 7. Delivered and Pending Counts
            Console.WriteLine("\n7. ORDER STATUS");

            Console.WriteLine($"Delivered: {analytics.GetDeliveredCount()}");

            Console.WriteLine($"Pending: {analytics.GetPendingCount()}");

            // 8. Sorted Orders
            Console.WriteLine("\n8. ORDERS BY HIGHEST AMOUNT");

            analytics.SortByAmount()
                .ToList()
                .ForEach(o => Console.WriteLine(
                    $"{o.CustomerName} | {o.TotalAmount}"));
        }
    }
}

