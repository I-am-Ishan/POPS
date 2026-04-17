using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace POPS.ViewModel;

public class OrderItems : INotifyPropertyChanged
{

    public int ProductId { get; set; }

    public int Quantity { get; 
        set
        {
            if (Quantity != 0)
            {
                Quantity = value;
                OnPropertyChanged(nameof(Quantity));
            }
        }
    }

    public double UnitPrice { get; set; }

    public double LinePrice { get;
        set
        {
            if(LinePrice != 0)
            {
                LinePrice = Quantity * UnitPrice;
                OnPropertyChanged(nameof(LinePrice));
            }
        } 
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    protected void OnPropertyChanged(string propertyName)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
