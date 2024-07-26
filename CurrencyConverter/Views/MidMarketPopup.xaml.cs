using CommunityToolkit.Maui.Views;

namespace CurrencyConverter.Views;

public partial class MidMarketPopup : Popup
{
	public MidMarketPopup()
	{
		InitializeComponent();
	}

    private void OnGotItButtonClicked(object sender, EventArgs e) => Close();

}