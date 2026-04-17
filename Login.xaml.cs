using MySql.Data.MySqlClient;

namespace POPS;

public partial class Login : ContentPage
{
    private readonly string connString = "Server=misdb.wright.edu;Database=w054ixd_POPS;Uid=w054ixd;Pwd=vhYx2osqVSI;";
    bool isPasswordVisible = false;
    public Login()
	{
		InitializeComponent();
	}

    private async void OnLoginButtonClicked(object sender, EventArgs e)
    {
        string pass = "";
        if (EmailEntry.Text != null || PasswordEntry.Text != null)
        {
            using var connection = new MySqlConnection(connString);
            await connection.OpenAsync();

            // Query based on tab selection
            string emailChk = EmailEntry.Text;
            var query = "SELECT EmpPassword, Emp_ID FROM EMPLOYEE_EMAIL WHERE EmpEmail = '" + emailChk + "'";
            using var command = new MySqlCommand(query, connection);
            using var reader = await command.ExecuteReaderAsync();
            string passChk = PasswordEntry.Text;
            while (await reader.ReadAsync())
            {
                pass = reader.GetString(0);
            }
            if (passChk == pass)
            {
                string empId = reader.GetInt32(1).ToString();
                await Navigation.PushAsync(new MainPage(empId));
            }
            else
            {
                ErrorMess.Text = "Incorrect password.";

            }
        }
        {
            ErrorMess.Text = "Please enter both email and password.";
        }

        
    }

    private void OnShowPasswordChanged(object sender, CheckedChangedEventArgs e)
    {
        if (isPasswordVisible == false)
        {
            isPasswordVisible = true;
        }
        else
        {
            isPasswordVisible = false;
        }
        PasswordEntry.IsPassword = !isPasswordVisible;
    }
}