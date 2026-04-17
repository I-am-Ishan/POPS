using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using POPS.SQL;
using System.Collections.ObjectModel;
using POPS.Model;


namespace POPS.ViewModel;

public partial class ProductionHomeViewModel : ObservableObject
{
    private readonly IDatabaseService _db;

    [ObservableProperty]
    private ObservableCollection<ProductionItem> productionDetails = new();

    [ObservableProperty]
    private string searchText;

    public ProductionHomeViewModel() : this(new DatabaseService())
    {
    }

    public ProductionHomeViewModel(IDatabaseService db)
    {
        _db = db;
        LoadOrders();
    }

    [RelayCommand]
    private async void LoadOrders()
    {
        string query = @"SELECT ORDERS.ORDER_ID, ORDERDATE, PRODUCT_ID, ORDER_LINE_ITEM.QUANTITIY 
                         FROM ORDERS 
                         JOIN ORDER_LINE_ITEM ON ORDERS.ORDER_ID = ORDER_LINE_ITEM.ORDER_ID 
                         WHERE ORDERSTATUS IN ('Processing','Pending')";

        var reader = await _db.ExecuteReaderAsync(query);

        ProductionDetails.Clear();
        while (await reader.ReadAsync())
        {
            ProductionDetails.Add(new ProductionItem
            {
                Order_ID = reader.GetInt32(0),
                OrderDate = reader.GetDateTime(1),
                Product_ID = reader.GetInt32(2),
                Quantity = reader.GetInt32(3)
            });
        }
    }

    [RelayCommand]
    private async Task Search()
    {
        if (string.IsNullOrWhiteSpace(SearchText))
        {
            LoadOrders();
            return;
        }

        string query = $@"SELECT ORDERS.ORDER_ID, ORDERDATE, PRODUCT_ID, ORDER_LINE_ITEM.QUANTITIY 
                          FROM ORDERS 
                          JOIN ORDER_LINE_ITEM ON ORDERS.ORDER_ID = ORDER_LINE_ITEM.ORDER_ID 
                          WHERE ORDERSTATUS IN ('Processing','Pending')
                          AND ORDERS.ORDER_ID = {SearchText}";

        var reader = await _db.ExecuteReaderAsync(query);

        ProductionDetails.Clear();
        while (await reader.ReadAsync())
        {
            ProductionDetails.Add(new ProductionItem
            {
                Order_ID = reader.GetInt32(0),
                OrderDate = reader.GetDateTime(1),
                Product_ID = reader.GetInt32(2),
                Quantity = reader.GetInt32(3)
            });
        }
    }

    [RelayCommand]
    private async Task CompleteOrder(ProductionItem item)
    {
        string query = $"UPDATE ORDERS SET ORDERSTATUS = 'COMPLETED' WHERE ORDER_ID = {item.Order_ID}";
        await _db.ExecuteNonQueryAsync(query);
        LoadOrders();
    }
}
