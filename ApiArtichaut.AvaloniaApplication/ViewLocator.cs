using ApiArtichaut.AvaloniaApplication.ViewModels;
using Avalonia.Controls;
using Avalonia.Controls.Templates;

namespace ApiArtichaut.AvaloniaApplication;

/// <summary>LoginViewModel is shown with LoginView
/// It finds the screen for a ViewModel by name</summary>
public class ViewLocator : IDataTemplate
{
    public Control Build(object? data)
    {
        string name = data!.GetType().FullName!.Replace("ViewModel", "View");
        Type? type = Type.GetType(name);
        return type is null
            ? new TextBlock { Text = "View not found: " + name }
            : (Control)Activator.CreateInstance(type)!;
    }

    public bool Match(object? data) => data is ViewModelBase;
}
