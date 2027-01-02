using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using AnlgMusic.App.Deck;

namespace AnlgMusic.App;

/// <summary>
/// 唯一的顶层窗口。桌面、平板、手机三段都用它，只是切到对应的那一套版面。
/// </summary>
public sealed class DeckWindow : Window
{
    public DeckWindow(DeckLayout layout = DeckLayout.Desk)
    {
        var metrics = DeckMetrics.For(layout);
        Title = "ANLG MUSIC";
        Width = metrics.Width;
        Height = metrics.Height;
        MinWidth = 360;
        MinHeight = 320;
        Background = new SolidColorBrush(Color.Parse("#0f0c0a"));
        WindowStartupLocation = WindowStartupLocation.CenterScreen;

        var deck = new DeckView(PlayerSession, layout);
        var viewbox = new Viewbox
        {
            Child = deck,
            Stretch = Stretch.Uniform,
            StretchDirection = StretchDirection.Both
        };

        Content = viewbox;
        Opened += (_, _) => deck.Focus();

        // 面板上的方形小钮：沉浸全屏与普通窗口来回切
        deck.FullscreenRequested += () =>
        {
            WindowState = WindowState == WindowState.FullScreen
                ? WindowState.Normal
                : WindowState.FullScreen;
        };
    }

    public DeckView? DeckControl => (Content as Viewbox)?.Child as DeckView;

    public Core.PlayerSession PlayerSession { get; init; } = App.Session;
}
