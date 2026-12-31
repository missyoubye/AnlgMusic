using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using AnlgMusic.Core;

namespace AnlgMusic.App;

public partial class App : Application
{
    public override void Initialize() => AvaloniaXamlLoader.Load(this);

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            desktop.MainWindow = new DeckWindow();
        }
    }

    /// <summary>由各端 Shell 创建会话，App 只负责画。</summary>
    public static PlayerSession Session { get; set; } = new("desktop");
}
