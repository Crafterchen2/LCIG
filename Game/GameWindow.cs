using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using Engine;
using Game.Controls;
using Game.Controls.Maze;
using Game.ViewModels;

namespace Game;

internal class GameWindow : Window
{
    // ReSharper disable once CollectionNeverQueried.Local
    private readonly DisposingList _subs = new();
    
    private readonly ContentControl _game = new(){ Content = new Rectangle{ Fill = new SolidColorBrush(Color.FromArgb(128,000,000,255)), Margin = new Thickness(10)}};
    private readonly ContentControl _menu = new(){ /*Content = new Rectangle{ Fill = new SolidColorBrush(Color.FromArgb(128,000,120,060)), Margin = new Thickness(30)}*/ };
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
                _game.Content = new Button
                {
                    Content = "Continue to maze (TODO: Add intro)",
                    Command = new UniversalCommand(_ =>
                    {
                        var m = new Tile[4, 6];
                        m[0,0] = new BlockerTile();
                        m[1,0] = new ExitTile();
                        m[2,0] = new BlockerTile();
                        m[3,0] = new BlockerTile();
                        
                        m[0,1] = new CorridorTile(Direction.Left, CorridorTile.Block.Forward, CorridorTile.Block.Right);
                        m[1,1] = new CorridorTile(Direction.Forward);
                        m[2,1] = new CorridorTile(Direction.Right, CorridorTile.Block.Left);
                        m[3,1] = new CorridorTile(Direction.Right, CorridorTile.Block.Forward, CorridorTile.Block.Left);
                        
                        m[0,2] = new CorridorTile(Direction.Left, CorridorTile.Block.Forward);
                        m[1,2] = new CorridorTile(Direction.Forward);
                        m[2,2] = new CorridorTile(Direction.Right);
                        m[3,2] = new CorridorTile(Direction.Right, CorridorTile.Block.Forward);
                        
                        m[0,3] = new CorridorTile(Direction.Left, CorridorTile.Block.Forward);
                        m[1,3] = new CorridorTile(Direction.Forward);
                        m[2,3] = new CorridorTile(Direction.Right);
                        m[3,3] = new CorridorTile(Direction.Right, CorridorTile.Block.Forward);
                        
                        m[0,4] = new CorridorTile(Direction.Left, CorridorTile.Block.Forward, CorridorTile.Block.Left);
                        m[1,4] = new CorridorTile(Direction.Left, CorridorTile.Block.Left);
                        m[2,4] = new CorridorTile(Direction.Left);
                        m[3,4] = new CorridorTile(Direction.Right, CorridorTile.Block.Forward, CorridorTile.Block.Right);
                        
                        m[0,5] = new BlockerTile();
                        m[1,5] = new BlockerTile();
                        m[2,5] = new EntryTile();
                        m[3,5] = new BlockerTile();
                        GameState.Maze.Value = m;
                        GameState.MazeXyd.Value = new GameState.MazeCoord(2, 5, Direction.North);
                        GameState.CurrentStage.Value = GameState.Stage.Maze;
                    })
                };
            break;
            case GameState.Stage.Maze:
                _game.Content = new GameScene();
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