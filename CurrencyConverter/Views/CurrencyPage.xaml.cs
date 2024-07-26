using System.Diagnostics;

namespace CurrencyConverter.Views;

public partial class CurrencyPage : ContentPage
{
	public CurrencyPage(CurrencyViewModel viewModel)
	{
		InitializeComponent();
		BindingContext = viewModel;
	}
}