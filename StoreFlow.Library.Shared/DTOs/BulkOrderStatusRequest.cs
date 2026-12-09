using System.Collections.Generic;

namespace StoreFlow.Library.Shared.DTOs
{
    public class BulkOrderStatusRequest
    {
        /* We want to look at submitted orders in bulk
         * and possibly update them in bulk to simulate 
         * an Order processing service running on the backend processing orders
         * will move unfulfillable orders to 'Backlog'
         */
        public List<int> OrderIds { get; set; } = new();
        public string Status { get; set; } = "Packaging";
        public bool AdvanceNext { get; set; } = true;
    }
}

