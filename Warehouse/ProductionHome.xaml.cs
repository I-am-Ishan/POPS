
using MySql.Data.MySqlClient;
using Mysqlx.Crud;
using POPS.SQL;
using POPS.ViewModel;
using POPS.Model;


namespace POPS;

public partial class ProductionHome : ContentPage
{
    public ProductionHome()
    {
        InitializeComponent();
        BindingContext = new ProductionHomeViewModel(new DatabaseService());
    }

    private async void OnShippingClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new Shipping());
    }

    private async void OnRawMaterialsClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new RawMaterials());
    }

    private async void OnProductionOrdersClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new ProductionHome());
    }

    private async void OnProfileClicked(object sender, EventArgs e)
    {
        string SelectedOpt = SettingPicker.SelectedItem.ToString();
        if (SelectedOpt == "Logout")
        {
            await Navigation.PushAsync(new Login());
        }
    }
}