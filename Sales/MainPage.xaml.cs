using MySql.Data.MySqlClient;

namespace POPS
{
    public partial class MainPage : ContentPage
    {
        private readonly string connString = "Server=misdb.wright.edu;Database=w054ixd_POPS;Uid=w054ixd;Pwd=vhYx2osqVSI;";
        private string empID;
        public MainPage( string empid)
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
            if(job == "Sales Manager")
            {
                EditOrderButton.IsVisible = true;
            }
            else
            {
                EditOrderButton.IsVisible= false;
            }

        }

        private void SettingOpenned(object sender, EventArgs e)
        {

        }

        private void AddItemClicked(object sender, EventArgs e)
        {

        }

        private void OnSubmitClicked(object sender, EventArgs e)
        {
            // Handle order submission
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
}
