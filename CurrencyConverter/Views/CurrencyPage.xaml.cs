using System.Diagnostics;

namespace CurrencyConverter.Views;

public partial class CurrencyPage : ContentPage
{
	public CurrencyPage(CurrencyViewModel viewModel)
	{
		InitializeComponent();
		BindingContext = viewModel;
	}

    protected override bool OnBackButtonPressed()
    {
        if (BindingContext is CurrencyViewModel viewModel)
        {
            var command = viewModel.GoBackCommand;
            command.Execute(this);
        }

        return base.OnBackButtonPressed();
    }
}