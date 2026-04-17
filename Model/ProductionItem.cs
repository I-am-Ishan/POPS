using System;
using System.Collections.Generic;
using System.Text;

namespace POPS.Model
{
    public class ProductionItem
    {
        public int Order_ID { get; set; }
        public DateTime OrderDate { get; set; }
        public int Product_ID { get; set; }
        public int Quantity { get; set; }
    }

}
