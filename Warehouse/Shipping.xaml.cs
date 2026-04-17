
using MySql.Data.MySqlClient;
using Mysqlx.Crud;

namespace POPS;

public partial class Shipping : ContentPage
{
    private readonly string connString = "Server=misdb.wright.edu;Database=w054ixd_POPS;Uid=w054ixd;Pwd=vhYx2osqVSI;";
    private double pageWidth;
    private int flag;
    public List<Dictionary<string, string>> OrderDetails { get; set; }
    public List<Dictionary<string, string>> ShippingDetails { get; set; }
    private List<string> cusAddr { get; set; }


    public Shipping()
	{
		InitializeComponent();
	}


    protected override void OnSizeAllocated(double width, double height)
    {
        base.OnSizeAllocated(width, height);
        if (width > 0)
        {
            pageWidth = width;
            SeparatorLine.X2 = pageWidth;
        }

    }

    protected override async void OnAppearing()
    {
        cusAddr = new List<string>();
        string query = "Select ORDER_ID, CUSTOMER.CUS_ID, CUSTOMER.FIRST_NAME, CUSTOMER.LAST_NAME, CUSTOMER.STREET, CUSTOMER.CITY, CUSTOMER.STATE, CUSTOMER.ZIP FROM ORDERS JOIN CUSTOMER ON CUSTOMER.CUS_ID = ORDERS.CUS_ID WHERE ORDERSTATUS = 'Completed'";
        string query2 = "Select SHIPEMENT_ID , TRACKING_NUMBER, CARRIER, SHIPEMENT_DATE, WEIGHT, STREET, CITY, STATE, ZIP FROM SHIPMENT";
        SQLQuery(query,1); 
        SQLQuery(query2, 2);
        base.OnAppearing();

    }

    private async void SQLQuery(string query ,int i)
    {
        using var connection = new MySqlConnection(connString);
        await connection.OpenAsync();
        using var command = new MySqlCommand(query, connection);
        if (i == 1)
        {
            using var reader = await command.ExecuteReaderAsync();
            OrderDetails = new List<Dictionary<string, string>>();
            while (await reader.ReadAsync())
            {
                var enter = new Dictionary<string, string>
                {
                    {"OrderId", reader.GetInt32(0).ToString()},
                    {"CustomerId" ,reader.GetInt32(1).ToString()},
                    { "CustomerName", reader.GetString(2)+ " "+ reader.GetString(3) },
                    { "Address", reader.GetString(4)+ ", "+ reader.GetString(5)+ ", "+ reader.GetString(6)+ ", "+ reader.GetString(7) }

                };
                OrderDetails.Add(enter);
            }

        }
        else if (i == 2)
        {
            using var reader = await command.ExecuteReaderAsync();
            ShippingDetails = new List<Dictionary<string, string>>();
            while (await reader.ReadAsync())
            {
                var enter = new Dictionary<string, string>
                {
                    {"ShipmentId", reader.GetInt32(0).ToString()},
                    {"TrackingNo" ,reader.GetString(1)},
                    { "Carrier", reader.GetString(2) },
                    {"ShipmentDate", reader.GetDateTime(3).ToString() },
                    {"Weight", reader.GetDouble(4).ToString() },
                    {"Address", reader.GetString(5)+ ", "+ reader.GetString(6)+ ", "+ reader.GetString(7)+ ", "+ reader.GetString(8) }

                };
                ShippingDetails.Add(enter);
            }

        }
        else if (i == 3)
        {
            flag = 0;
            using var reader = await command.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                flag = 1;
            }
        }
        else if (i == 4)
        {
            command.Parameters.AddWithValue("@id", OrderIDEntry.Text);
            command.ExecuteNonQuery();
            DisplayAlert("Updated", "The Shipping Details are Updated", "OK");
        }
        else if(i == 6)
        {
            command.Parameters.AddWithValue("@Status", OrderStatusPicker.SelectedItem.ToString());
            command.Parameters.AddWithValue("@id", OrderIDEntry.Text);
            command.ExecuteNonQuery();
            DisplayAlert("Updated", "The Order Status is Updated", "OK");

        }
        else if (i == 5)
        {
            cusAddr.Clear();
            using var reader = await command.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                cusAddr.Add(reader.GetString(0));
                cusAddr.Add(reader.GetString(1));
                cusAddr.Add(reader.GetString(2));
                cusAddr.Add(reader.GetString(3));
                cusAddr.Add(reader.GetString(4));
            }
        }

        BindingContext = this;
    }


    private async void OnProductionOrdersClicked(object sender, EventArgs e)
    {
		await Navigation.PushAsync(new ProductionHome());

    }

    private async void OnRawMaterialsClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new RawMaterials());
    }

    private async void OnShippingClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new Shipping());
    }

    private async void OnProfileClicked(object sender, EventArgs e)
    {
        string SelectedOpt = SettingPicker.SelectedItem.ToString();
        if (SelectedOpt == "Logout")
        {
            await Navigation.PushAsync(new Login());
        }
    }
    private void OnSearchClicked(object sender, EventArgs e)
    {
        OrderDetails.Clear();
        string query = "Select ORDER_ID, CUSTOMER.CUS_ID, CUSTOMER.FIRST_NAME, CUSTOMER.LAST_NAME, CUSTOMER.STREET, CUSTOMER.CITY, CUSTOMER.STATE, CUSTOMER.ZIP FROM ORDERS JOIN CUSTOMER ON CUSTOMER.CUS_ID = ORDERS.CUS_ID WHERE ORDERSTATUS = 'Completed' AND ORDERS.ORDER_ID = '" + SearchEntry.Text + "'";
        SQLQuery(query,1);
    }

    private void OnShippingSearchClicked(object sender, EventArgs e)
    {
        string query = $"Select SHIPEMENT_ID , TRACKING_NUMBER, CARRIER, SHIPEMENT_DATE, WEIGHT, STREET, CITY, STATE, ZIP FROM SHIPMENT WHERE ORDER_ID = '{ShippingSearchEntry.Text}'";
        SQLQuery(query,2);
    }


    private void OnShippingUpdateClicked(object sender, EventArgs e)
    {
        if (OrderStatusPicker.SelectedItem.ToString() == "Shipped"){
            string query = $"Select * from SHIPMENT WHERE ORDER_ID= '{OrderIDEntry.Text}'";
            SQLQuery(query, 3);
            if (flag == 0)
            {
                string chkQuery = $"Select CUSTOMER.STREET, CUSTOMER.CITY, CUSTOMER.STATE, CUSTOMER.ZIP, CUSTOMER.CONTACT_NO from ORDERS JOIN CUSTOMER ON CUSTOMER.CUS_ID = ORDERS.CUS_ID WHERE ORDER_ID= '{OrderIDEntry.Text}'";
                SQLQuery(chkQuery, 5);
                string query2 = $"INSERT INTO SHIPMENT (SHIPEMENT_ID, ORDER_ID, TRACKING_NUMBER, CARRIER, SHIPEMENT_DATE, DELIVERY_DATE, STREET, CITY, STATE, ZIP, CONTACT_NO, WEIGHT) VALUES ({int.Parse(ShippingIdEntry.Text)},@id, {TrackingIdEntry.Text}, {CarrierEntry.Text},{DateTime.Now},{null},{cusAddr[0]},{cusAddr[1]},{cusAddr[2]},{cusAddr[3]},{null},{int.Parse(WeightEntry.Text)})";
                SQLQuery(query2, 4);
            }
            else
            {
                string query2 = $"UPDATE SHIPMENT SET SHIPEMENT_ID ={int.Parse(ShippingIdEntry.Text)}, TRACKING_NUMBER= {TrackingIdEntry.Text}, CARRIER= {CarrierEntry.Text}, WEIGHT= {int.Parse(WeightEntry.Text)} WHERE ORDER_ID= @id";
                SQLQuery(query2, 4);
            }
        }
        else
        {
            string query = "UPDATE ORDERS SET ORDERSTATUS = @Status WHERE ORDER_ID= @id";
            SQLQuery(query, 6);
        }
        OnAppearing();
    }
}