using System;

namespace PosApp.Services;

public interface INavigationService
{
    event Action<Type>? Navigated;
    void NavigateTo<TViewModel>() where TViewModel : class;
}
