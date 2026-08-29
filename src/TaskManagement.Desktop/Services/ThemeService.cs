using System.Linq;
using System.Windows;

namespace TaskManagement.Desktop.Services;

public enum AppTheme
{
    Dark,
    Light
}

public sealed class ThemeService
{
    private const string DarkThemeUri = "Themes/Colors.Dark.xaml";
    private const string LightThemeUri = "Themes/Colors.Light.xaml";

    public AppTheme Current { get; private set; } = AppTheme.Dark;

    public void Apply(AppTheme theme)
    {
        var uri = theme == AppTheme.Dark ? DarkThemeUri : LightThemeUri;
        var newDictionary = new ResourceDictionary { Source = new Uri(uri, UriKind.Relative) };

        var dictionaries = System.Windows.Application.Current.Resources.MergedDictionaries;
        var existing = dictionaries.FirstOrDefault(d =>
            d.Source is not null && (d.Source.OriginalString == DarkThemeUri || d.Source.OriginalString == LightThemeUri));

        if (existing is not null)
            dictionaries.Remove(existing);

        dictionaries.Insert(0, newDictionary);

        Current = theme;
    }

    public void Toggle()
    {
        Apply(Current == AppTheme.Dark ? AppTheme.Light : AppTheme.Dark);
    }
}
