namespace ApiArtichaut.AvaloniaApplication.ViewModels;

public record NavigationItem(string Title, Func<PageViewModelBase> CreateViewModel);
