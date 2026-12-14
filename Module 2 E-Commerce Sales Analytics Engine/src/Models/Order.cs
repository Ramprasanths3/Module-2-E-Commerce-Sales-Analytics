using System;
using System.Collections.Generic;
using System.Text;

namespace Module_2_E_Commerce_Sales_Analytics_Engine.src.Models
{
    public class Order
    {
        public int OrderId { get; set; }
        public required string CustomerName { get; set; }

        public required string Category { get; set; }

        public decimal TotalAmount { get; set; }
        public bool IsDelivered { get; set; }
    }
}
