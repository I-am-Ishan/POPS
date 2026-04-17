using System;
using System.Collections.Generic;
using System.Text;

namespace POPS.ViewModel
{
    internal class RawMaterialAlert
    {
        public int Material_ID { get; set; }
        public string Material_Name { get; set; }
        public int quantity { get; set; }
        public int stock { get; set; }
        public int min_stock { get; set; }
    }
}
