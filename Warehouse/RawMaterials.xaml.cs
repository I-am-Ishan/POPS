using MySql.Data.MySqlClient;
using POPS.ViewModel;
using System.Collections.ObjectModel;
using System.ComponentModel;

namespace POPS;

public partial class RawMaterials : ContentPage
{
    private readonly string connString = "Server=misdb.wright.edu;Database=w054ixd_POPS;Uid=w054ixd;Pwd=vhYx2osqVSI;";
    public List<Dictionary<string, string>> RawMaterailsDetails { get; set; } = new();
    public List<Dictionary<string, string>> LowRawMaterailsDetails { get; set; } = new();

    public RawMaterials()
	{
		InitializeComponent();
        BindingContext = this;
    }

    protected override async void OnAppearing()
    {

        base.OnAppearing();
        var query = $"SELECT * FROM  RAW_MATERIAL";
        var query2 = $"SELECT * FROM  RAW_MATERIAL WHERE QUANTITIY < MINIMUM_STOCK";
        SQLQuery(query,1);
        SQLQuery(query2,2);


    }

    private async void SQLQuery(string query,int i)
    {
        if(i==1)
        {
            RawMaterailsDetails.Clear();
        }
        else if(i==2)
        {
            LowRawMaterailsDetails.Clear();
        }

        using var connection = new MySqlConnection(connString);
        await connection.OpenAsync();
        using var command = new MySqlCommand(query, connection);
        using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            var orders = new Dictionary<string, string>
            {
                {"Material_ID" , reader.GetInt32(0).ToString() },
                {"Material_Name", reader.GetString(1) },
                {"Quantity", reader.GetInt32(2).ToString() },
                {"Stock", reader.GetInt32(3).ToString() },
                {"Min_Stock", reader.GetInt32(4).ToString() }
            };
            if(i== 1)
            { 
                RawMaterailsDetails.Add(orders);
                //DisplayAlert("Raw Material", $"{orders["Material_ID"]},   {orders["Quantity"]},  {orders["Min_Stock"]}", "ok");
            }
            else if(i==2)
            {
                LowRawMaterailsDetails.Add(orders);
                //DisplayAlert("LowMaterial", $"{orders["Material_ID"]}","ok");
            }
        }

        OnPropertyChanged(nameof(RawMaterailsDetails));
        OnPropertyChanged(nameof(LowRawMaterailsDetails));

    }


    private async void OnProductionOrdersClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new ProductionHome());
    }

    private async void OnRawMaterialsClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new RawMaterials());
    }

    private async void OnProfileClicked(object sender, EventArgs e)
    {
        string SelectedOpt = SettingPicker.SelectedItem.ToString();
        if (SelectedOpt == "Logout")
        {
            await Navigation.PushAsync(new Login());
        }
    }

    private async void OnSearchClicked(object sender, EventArgs e)
    {

        var query = $"SELECT * FROM  RAW_MATERIAL WHERE MATERIAL_ID= '{SearchEntry.Text}'";
        SQLQuery(query,1);
    }



    private async void OnRequested(object sender, EventArgs e)
    {
        var button = (Button)sender;
        var ids = (Dictionary<string, string>)button.BindingContext;
        var mid = ids["Material_ID"];
        var quantity = int.Parse(ids["Quantity"]);
        var min_stock = int.Parse(ids["Min_Stock"]);
        var requested_quantity = int.Parse(ids["Requested_Quantity"]);
        if (quantity > min_stock && (quantity- requested_quantity)>0)
        {
            quantity = quantity-requested_quantity;
            using var connection = new MySqlConnection(connString);
            await connection.OpenAsync();
            var query = $"UPDATE RAW_MATERIAL SET QUANTITIY = {quantity} WHERE MATERIAL_ID = {mid}";
            using var command = new MySqlCommand(query, connection);
            await command.ExecuteNonQueryAsync();
        }
    }

    private async void OnShippingClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new Shipping());
    }

    private void OnRequestAllClicked(object sender, EventArgs e)
    {
        DisplayAlert("Request All", $"{LowRawMaterailsDetails.Count} raw materials have been requested.", "OK");
    }

    private async void OnAdded(object sender, EventArgs e)
    {
        var button = (Button)sender;
        var ids = (Dictionary<string, string>)button.BindingContext;
        var mid = ids["Material_ID"];
        var quantity = int.Parse(ids["Quantity"]);
        var min_stock = int.Parse(ids["Min_Stock"]);
        var requested_quantity = int.Parse(ids["Requested_Quantity"]);
        if (requested_quantity>0)
        {
            quantity = quantity + requested_quantity;
            using var connection = new MySqlConnection(connString);
            await connection.OpenAsync();
            var query = $"UPDATE RAW_MATERIAL SET QUANTITIY = {quantity} WHERE MATERIAL_ID = {mid}";
            using var command = new MySqlCommand(query, connection);
            await command.ExecuteNonQueryAsync();
        }
    }


    public event PropertyChangedEventHandler PropertyChanged;

    protected void OnPropertyChanged(string name)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }



}