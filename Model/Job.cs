using System;
using System.Collections.Generic;
using System.Text;

namespace POPS.Model
{
    public class Job
    {
        public int OrderId { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public int WorkHours { get; set; }
    }
}
