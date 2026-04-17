namespace POPS;

public partial class SplashScreen : ContentPage
{
    private double pageWidth, pageHeight;
	public SplashScreen()
	{
		InitializeComponent();
	}

    protected override void OnSizeAllocated(double width, double height)
    {
        base.OnSizeAllocated(width, height);
        if (width > 0)
        {
            pageWidth = width-5;
        }
        if (height > 0)
        {
            pageHeight = height;
            double TopCalc = (int)(pageHeight / 2);
            LoadingLocation.Margin = new Thickness(0, TopCalc, 0, 0);

        }
    }
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        for (int i = 0; i < 20; i++) {
            await Task.Delay(20);
            LoadingLine.X2 = i * (pageWidth / 20);
            PercentageLabel.Text = (i*5) + "%";
        }
        LoadingLine.X2 = 99 * (pageWidth / 100);

        PercentageLabel.Text = "99%";
        await Task.Delay(2000);

        // Navigate to the next page
        await Navigation.PushAsync(new Login());
    }

}