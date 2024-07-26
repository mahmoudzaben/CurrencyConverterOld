using CurrencyConverter.Helpers;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CurrencyConverter.Views
{
    public abstract class BasePageCS : ContentPage
    {
        public abstract void Build();

        protected override void OnNavigatedTo(NavigatedToEventArgs args)
        {
            base.OnNavigatedTo(args);

            Build();
#if DEBUG
            HotReloadService.UpdateApplicationEvent += ReloadPage;
#endif
        }

        protected override void OnNavigatedFrom(NavigatedFromEventArgs args)
        {
            base.OnNavigatedFrom(args);

#if DEBUG
            HotReloadService.UpdateApplicationEvent -= ReloadPage;
#endif
        }

        private void ReloadPage(Type[]? obj)
        {
            MainThread.BeginInvokeOnMainThread(() => Build());
        }
    }
}
