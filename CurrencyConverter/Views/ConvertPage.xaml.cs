using CommunityToolkit.Maui.Views;

namespace CurrencyConverter.Views;

public partial class ConvertPage : ContentPage
{
	public ConvertPage(ConvertViewModel viewModel)
	{
		InitializeComponent();
		BindingContext = viewModel;
	}

    private void MidMarketTapped(object sender, TappedEventArgs e)
    {
        MidMarketPopup popup = new();
		this.ShowPopup(popup);       
    }
}