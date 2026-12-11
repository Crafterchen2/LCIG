using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using Engine;
using Game.Controls;
using Game.ViewModels;

namespace Game;

internal class GameWindow : Window
{
    // ReSharper disable once CollectionNeverQueried.Local
    private readonly DisposingList _subs = new();
    
    private readonly ContentControl _game = new(){ Content = new Rectangle{ Fill = new SolidColorBrush(Color.FromArgb(128,000,000,255)), Margin = new Thickness(10)}};
    private readonly ContentControl _menu = new(){ Content = new Rectangle{ Fill = new SolidColorBrush(Color.FromArgb(128,000,120,060)), Margin = new Thickness(30)}};
    private readonly ContentControl _list = new(){ Content = new Rectangle{ Fill = new SolidColorBrush(Color.FromArgb(128,180,030,020)), Margin = new Thickness(20), Width = 120}};
    private readonly ContentControl _chat = new(){ Content = new Rectangle{ Fill = new SolidColorBrush(Color.FromArgb(128,255,010,255)), Margin = new Thickness(40), HorizontalAlignment = HorizontalAlignment.Stretch, VerticalAlignment = VerticalAlignment.Stretch}};
    private readonly ContentControl _cam  = new(){ Content = new Rectangle{ Fill = new SolidColorBrush(Color.FromArgb(128,255,255,040)), Margin = new Thickness(50), HorizontalAlignment = HorizontalAlignment.Stretch, VerticalAlignment = VerticalAlignment.Stretch, Height = 100}};
    
    public GameWindow()
    {
        Title = "Game"; // TODO(flavor): Think of name for game
        GameState.CurrentStage.Changed += StageChanged;
        _subs.Add(SetupConfig.Fullscreen.KeepUpdated(SetFullscreen));
        var root = new Grid();
        {
            root.Children.Add(_game);
            var overlay = new DockPanel();
            {
                var side = new DockPanel();
                {
                    side.Width = 300;
                    _subs.Add(SetupConfig.CameraPosition.KeepUpdated(pos =>
                    {
                        _cam.Visibility = pos is SetupConfig.CamPos.Collapsed ? Visibility.Collapsed : Visibility.Visible;
                        DockPanel.SetDock(_cam, pos is SetupConfig.CamPos.AboveChat ? Dock.Top : Dock.Bottom);
                        side.Visibility = pos is SetupConfig.CamPos.Collapsed && SetupConfig.ChatPosition.Value is SetupConfig.ChatPos.Collapsed ? Visibility.Collapsed : Visibility.Visible;
                    }));
                    _subs.Add(SetupConfig.ChatPosition.KeepUpdated(pos =>
                    {
                        _chat.Visibility = pos is SetupConfig.ChatPos.Collapsed ? Visibility.Collapsed : Visibility.Visible;
                        DockPanel.SetDock(side, pos is SetupConfig.ChatPos.Left ? Dock.Left : Dock.Right);
                        side.Visibility = pos is SetupConfig.ChatPos.Collapsed && SetupConfig.CameraPosition.Value is SetupConfig.CamPos.Collapsed ? Visibility.Collapsed : Visibility.Visible;
                    }));
                    // TODO: Set background when menu content is not null
                    _cam.HorizontalAlignment = HorizontalAlignment.Stretch;
                    side.Children.Add(_cam);
                    _chat.HorizontalAlignment = HorizontalAlignment.Stretch;
                    side.Children.Add(_chat);
                }
                overlay.Children.Add(side);
                var floats = new Grid();
                {
                    // _list
                    {
                        _list.HorizontalAlignment = HorizontalAlignment.Right;
                    }
                    floats.Children.Add(_list);
                    // _menu
                    {
                        _menu.HorizontalAlignment = HorizontalAlignment.Stretch;
                    }
                    floats.Children.Add(_menu);
                }
                overlay.Children.Add(floats);
            }
            root.Children.Add(overlay);
        }
        Content = root;
    }

    private void StageChanged(GameState.Stage oldStage, GameState.Stage newStage)
    {
        switch (newStage)
        {
            case GameState.Stage.Setup:
                _game.Content = new SetupAid();
            break;
            case GameState.Stage.MainMenu:
                _game.Content = new MainMenu();
            break;
            case GameState.Stage.Intro:
                _game.Content = "Intro here";
            break;
            case GameState.Stage.Maze:
                _game.Content = "Actual Gameplay here";
            break;
            case GameState.Stage.Shutdown:
                Close();
            break;
            default:
                _game.Content = null;
            break;
        }
    }

    protected override void OnClosing(CancelEventArgs e)
    {
        GameState.CurrentStage.Changed -= StageChanged;
        _subs.Dispose();
        base.OnClosing(e);
    }

    private void SetFullscreen(bool fullscreen)
    {
        if (fullscreen)
        {
            WindowStyle = WindowStyle.None;
            ResizeMode = ResizeMode.NoResize;
            WindowState = WindowState.Maximized;
        }
        else
        {
            WindowStyle = WindowStyle.SingleBorderWindow;
            ResizeMode = ResizeMode.CanResize;
            WindowState = WindowState.Normal;
        }

        Focus();
    }
}