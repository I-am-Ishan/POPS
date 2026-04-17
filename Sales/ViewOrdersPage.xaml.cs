

using MySql.Data.MySqlClient;
using POPS.ViewModel;
using System.Collections.ObjectModel;

namespace POPS;

public partial class ViewOrdersPage : ContentPage
{
    private readonly string connString = "Server=misdb.wright.edu;Database=w054ixd_POPS;Uid=w054ixd;Pwd=vhYx2osqVSI;";
    private string empID;
    private ObservableCollection<OrdersViewModel> OrderDetail { get; set; } = new();

    public ViewOrdersPage(string empid)
	{
        empID = empid;
		InitializeComponent();
	}

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        using var connection = new MySqlConnection(connString);
        using var connection1 = new MySqlConnection(connString);
        await connection.OpenAsync();
        await connection1.OpenAsync();
        var query = "SELECT FIRST_NAME, JOB_TITLE FROM EMPLOYEE WHERE EMP_ID = '" + empID + "'";
        using var command = new MySqlCommand(query, connection);
        using var reader = await command.ExecuteReaderAsync();

        await reader.ReadAsync();
        SalesPersonName.Text = reader.GetString(0);
        string job = reader.GetString(1);
        if (job == "Sales Manager")
        {
            EditOrderButton.IsVisible = true;
        }
        else
        {
            EditOrderButton.IsVisible = false;
        }
        reader.CloseAsync();

        var query2 = "SELECT * FROM ORDERS WHERE EMP_ID = '" + empID + "'";
        using var command2 = new MySqlCommand(query2, connection);
        using var reader2 = await command2.ExecuteReaderAsync();
        OrderDetail.Clear();
        while (await reader2.ReadAsync())
        {
            DisplayAlert("Success", $"{reader2.GetInt32(1)}", "OK");
            var query3 = "SELECT FIRST_NAME, LAST_NAME, STREET, CITY, STATE, ZIP FROM CUSTOMER WHERE CUS_ID = '" + reader2.GetInt32(1) + "'";
            using var command3 = new MySqlCommand(query3, connection1);
            using var reader3 = await command3.ExecuteReaderAsync();
            await reader3.ReadAsync();

            var orders = new OrdersViewModel
            {
                OrderId = reader2.GetInt32(0),
                CustomerId = reader2.GetInt32(1),
                EmployeeId = reader2.GetInt32(2),
                OrderDate = reader2.GetDateTime(3).ToString(),
                ItemTotal = reader2.GetDouble(4),
                SaleTax = reader2.GetDouble(5),
                Discount = reader2.GetDouble(6),
                TotalAmount = reader2.GetDouble(7),
                Status = reader2.GetString(8),
                CustomerName = reader3.GetString(0)+" "+ reader3.GetString(1),
                Address = reader3.GetString(2) + ", " + reader3.GetString(3) + ", " + reader3.GetString(4) + "," + reader3.GetString(5)
            };
            OrderDetail.Add(orders);
        }

    }

    private async void OnOrderClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new MainPage(empID));
    }

    private async void OnViewOrdersClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new ViewOrdersPage(empID));
    }

    private async void OnProfileClicked(object sender, EventArgs e)
    {
        string SelectedOpt = SettingPicker.SelectedItem.ToString();
        if (SelectedOpt == "Logout")
        {
            await Navigation.PushAsync(new Login());
        }
    }

    private async void OnEditOrderClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new EditOrder(empID));
    }
}