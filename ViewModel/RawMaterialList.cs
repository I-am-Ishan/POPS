using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace POPS.ViewModel
{
    public class RawMaterialList: INotifyPropertyChanged
    {
        public int Material_ID { get; set; }
        public string Material_Name { get; set; }
        public int quantity { get; set; }
        public int stock { get; set; }
        public int min_stock { get; set; }
        public int requestedMaterial { get;
            set
            {
                requestedMaterial = value;
                OnPropertyChanged(nameof(requestedMaterial));
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
