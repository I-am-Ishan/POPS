using MySql.Data.MySqlClient;
using POPS.ViewModel;
using System.Collections.ObjectModel;

namespace POPS;

public partial class EditOrder : ContentPage
{
    private readonly string connString = "Server=misdb.wright.edu;Database=w054ixd_POPS;Uid=w054ixd;Pwd=vhYx2osqVSI;";
    private string empID;

    private ObservableCollection<OrdersViewModel> OrderDetail { get; set; } = new();
    private ObservableCollection<OrderItems> OrderItemDetails { get; set; } = new();

    public EditOrder(string empid)
    {
        empID = empid;
        InitializeComponent();
    }
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        using var connection = new MySqlConnection(connString);
        await connection.OpenAsync();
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
    }

    public async void OnOrderClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new MainPage(empID));
    }

    public async void OnViewOrdersClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new ViewOrdersPage(empID));
    }

    public async void OnProfileClicked(object sender, EventArgs e)
    {
        string SelectedOpt = SettingPicker.SelectedItem.ToString();
        if (SelectedOpt == "Logout")
        {
            await Navigation.PushAsync(new Login());
        }
    }

    public async void OnEditOrderClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new EditOrder(empID));
    }

    public async void OnSearchButtonClicked(object sender, EventArgs e)
    {
        OrdersList.ItemsSource = OrderDetail;
        using var connection = new MySqlConnection(connString);
        await connection.OpenAsync();
        using var connection1 = new MySqlConnection(connString);
        await connection1.OpenAsync();
        var query = "SELECT CUS_ID, EMP_ID, ORDERDATE, SALE_TOTAL, ORDERSTATUS FROM ORDERS WHERE ORDER_ID = '" + OrderSearchEntry.Text + "'";
        var query2 = "SELECT PRODUCT_ID, QUANTITIY, UNIT_PRICE FROM ORDER_LINE_ITEM WHERE ORDER_ID = '" + OrderSearchEntry.Text + "'";
        using var command = new MySqlCommand(query, connection);
        using var command2 = new MySqlCommand(query2, connection1);
        using var reader = await command.ExecuteReaderAsync();
        using var reader2 = await command2.ExecuteReaderAsync();


        while (await reader.ReadAsync())
        {
            var orders = new OrdersViewModel
            {
                OrderId = int.Parse(OrderSearchEntry.Text),
                CustomerId = reader.GetInt32(0),
                EmployeeId = reader.GetInt32(1),
                OrderDate = reader.GetDateTime(2).ToString(),
                TotalAmount = reader.GetDouble(3),
                Status = reader.GetString(4)
            };
            while (await reader2.ReadAsync())
            {
                var orderItem = new OrderItems
                {
                    ProductId = reader2.GetInt32(0),
                    Quantity = reader2.GetInt32(1),
                    UnitPrice = reader2.GetDouble(2),
                    LinePrice = reader2.GetInt32(1) * reader2.GetDouble(2)
                };
                OrderItemDetails.Add(orderItem);
            }

            OrderDetail.Add(orders);
        }
        
    }

    

    public async void OnSaveLineClicked(object sender, EventArgs e)
    {
        var button = (Button)sender;
        var item = (OrderItems)button.BindingContext;

        bool result = await DisplayAlert("Confirmation", $"Update Product {item.ProductId}?", "Yes", "No");

        if (result)
        {
            using var connection = new MySqlConnection(connString);
            await connection.OpenAsync();

            // Use the 'item' object directly for your values!
            var query = $"UPDATE ORDER_LINE_ITEM SET QUANTITY = {item.Quantity} " +
                        $"WHERE PRODUCT_ID = {item.ProductId} AND ORDER_ID = {OrderSearchEntry.Text}";

            using var command = new MySqlCommand(query, connection);
            await command.ExecuteNonQueryAsync();
        }
    }

    public async void OnDeleteLineClicked(object sender, EventArgs e)
    {
        var button = (Button)sender;
        var item = (OrderItems)button.BindingContext;
        bool result = await DisplayAlert("Confirmation", "Do you want to delete this item form the order?", "Yes", "No");
        if (result)
        {
            using var connection = new MySqlConnection(connString);
            await connection.OpenAsync();
            var query = "DELETE * FROM ORDER_LINE_ITEM WHERE PRODUCT_ID = '" + item.ProductId + "' AND ORDER_ID = '" + OrderSearchEntry.Text + "'";
            using var command = new MySqlCommand(query, connection);
            await command.ExecuteNonQueryAsync();
        }
    }

    public async void OnDeleteOrderClicked(object sender, EventArgs e)
    {
                var currentOrder = OrderDetail.FirstOrDefault();

        if (currentOrder == null) return;

        bool result = await DisplayAlert("Confirmation", $"Delete order {currentOrder.OrderId}?", "Yes", "No");

        if (result)
        {
            using var connection = new MySqlConnection(connString);
            await connection.OpenAsync();

            var query = $"DELETE FROM ORDER_LINE_ITEM WHERE ORDER_ID = {currentOrder.OrderId}";
            var query2 = $"DELETE FROM ORDERS WHERE ORDER_ID = {currentOrder.OrderId}";

            using var command = new MySqlCommand(query, connection);
            await command.ExecuteNonQueryAsync();

            using var command2 = new MySqlCommand(query2, connection);
            await command2.ExecuteNonQueryAsync();

            OrderDetail.Clear();
        }
    }

    public void OnEditLineClicked(object sender, EventArgs e)
    {
        var button = (Button)sender;
        if (button.Text == "Edit")
        {
            button.Text = "Close Edit";
            button.IsVisible = true;
        }
        else
        {
            button.Text = "Edit";
            button.IsVisible = false;
        }
    }
}