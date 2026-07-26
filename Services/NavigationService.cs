using System;

namespace PosApp.Services;

public class NavigationService : INavigationService
{
    public event Action<Type>? Navigated;

    public void NavigateTo<TViewModel>() where TViewModel : class
    {
        Navigated?.Invoke(typeof(TViewModel));
    }
}
