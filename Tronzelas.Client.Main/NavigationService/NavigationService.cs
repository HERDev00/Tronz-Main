using System;
using Tronzelas.Client.ViewModel.INavigationService;

namespace Tronzelas.Client.Main.NavigationService;

public class NavigationServices : INavigationServices
{
    public void NavigateToAsync()
    {
        App.Current!.MainPage = new NavigationPage(new AppShell());
    }
}
