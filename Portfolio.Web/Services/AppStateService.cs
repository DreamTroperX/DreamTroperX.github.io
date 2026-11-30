using Microsoft.JSInterop;

namespace Portfolio.Web.Services;

public enum AppLanguage
{
    Uk,
    En
}

public sealed class AppStateService
{
    private readonly IJSRuntime _js;
    private bool _initialized;

    public AppLanguage Language { get; private set; } = AppLanguage.Uk;
    public bool IsDarkTheme { get; private set; } = true;

    public event Action? OnChange;

    public AppStateService(IJSRuntime js)
    {
        _js = js;
    }

    public bool IsUk => Language == AppLanguage.Uk;

    public string T(string uk, string en) => IsUk ? uk : en;

    public async Task InitializeAsync()
    {
        if (_initialized) return;
        _initialized = true;

        try
        {
            var savedLang = await _js.InvokeAsync<string?>("portfolioTheme.getStorage", "portfolio_lang");
            if (savedLang == "en") Language = AppLanguage.En;
            else if (savedLang == "uk") Language = AppLanguage.Uk;

            var savedTheme = await _js.InvokeAsync<string?>("portfolioTheme.getStorage", "portfolio_theme");
            IsDarkTheme = savedTheme != "light";

            await _js.InvokeVoidAsync("portfolioTheme.applyTheme", IsDarkTheme ? "dark" : "light");
            await _js.InvokeVoidAsync("portfolioTheme.setLang", IsUk ? "uk" : "en");
        }
        catch
        {
            // Fallback to defaults if storage is unavailable
        }

        NotifyStateChanged();
    }

    public async Task ToggleLanguageAsync()
    {
        Language = IsUk ? AppLanguage.En : AppLanguage.Uk;
        try
        {
            await _js.InvokeVoidAsync("portfolioTheme.setStorage", "portfolio_lang", IsUk ? "uk" : "en");
            await _js.InvokeVoidAsync("portfolioTheme.setLang", IsUk ? "uk" : "en");
        }
        catch
        {
        }
        NotifyStateChanged();
    }

    public async Task ToggleThemeAsync()
    {
        IsDarkTheme = !IsDarkTheme;
        try
        {
            var theme = IsDarkTheme ? "dark" : "light";
            await _js.InvokeVoidAsync("portfolioTheme.setStorage", "portfolio_theme", theme);
            await _js.InvokeVoidAsync("portfolioTheme.applyTheme", theme);
        }
        catch
        {
        }
        NotifyStateChanged();
    }

    private void NotifyStateChanged() => OnChange?.Invoke();
}
