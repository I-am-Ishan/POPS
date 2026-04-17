using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace POPS.ViewModel;

public class OrdersViewModel
{
    public int OrderId { get; set; }

    public string OrderDate { get; set; }

    public string CustomerName { get; set; }

    public int CustomerId { get; set; }

    public int EmployeeId { get; set; }

    public double TotalAmount { get; set; }

    public double Discount { get; set; }
    public double ItemTotal { get; set; }

    public double SaleTax { get; set; }

    public string Status { get; set; }

    public string Address { get; set; }

}
