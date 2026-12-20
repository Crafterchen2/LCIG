using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Engine;
using Game.ViewModels;

namespace Game.Controls.Maze;

internal abstract class Tile : UserControl
{
    public abstract bool CanWalkRight { get; }
    public abstract bool CanWalkForward { get; }
    public abstract bool CanWalkLeft { get; }
    
    public abstract bool CanEnter { get; }
    
    public abstract bool HasSpecial { get; }
    
    public Direction Direction { get; }

    protected virtual void OnEnter() { }
    protected virtual void OnSpecial() { }

    protected object? SpecialButtonContent
    {
        get => _specialButton.Content;
        set => _specialButton.Content = value;
    }

    private const string arrowRoot = @"F:\IdeaProjects\Rider\LCIG\Game\Assets\Sprites\Arrows\";
    private static readonly BitmapImage NorthArrow = new(new Uri(arrowRoot + "North.png"));
    private static readonly BitmapImage EastArrow = new(new Uri(arrowRoot + "East.png"));
    private static readonly BitmapImage SouthArrow = new(new Uri(arrowRoot + "South.png"));
    private static readonly BitmapImage WestArrow = new(new Uri(arrowRoot + "West.png"));
    private static readonly BitmapImage BackArrow = new(new Uri(arrowRoot + "Return.png"));
    private static readonly BitmapImage RightArrow = new(new Uri(arrowRoot + "Right.png"));
    private static readonly BitmapImage LeftArrow = new(new Uri(arrowRoot + "Left.png"));
    private readonly Button _eButton, _nButton, _wButton, _sButton, _specialButton;

    protected Tile(Direction direction)
    {
        Direction = direction;
        RenderOptions.SetBitmapScalingMode(this, BitmapScalingMode.NearestNeighbor);
        RenderTransform = new RotateTransform(Direction switch
        {
            Direction.North or Direction.Forward => 0,
            Direction.East or Direction.Right => 90,
            Direction.South or Direction.Backward => 180,
            Direction.West or Direction.Left => 270,
            _ => throw new ArgumentOutOfRangeException(nameof(Direction), Direction, null)
        }, GameScene.CellSize / 2, GameScene.CellSize / 2);
        var root = new DockPanel();
        {
            _nButton = new Button();
            {
                _nButton.Content = new Image { Source = NorthArrow, Stretch = Stretch.None };
                _nButton.HorizontalAlignment = HorizontalAlignment.Center;
                _nButton.Click += (_, _) => UpdateMazeCoord(Direction.Forward);
                DockPanel.SetDock(_nButton, Dock.Top);
            }
            root.Children.Add(_nButton);
            _sButton = new Button();
            {
                _sButton.Content = new Image { Source = SouthArrow, Stretch = Stretch.None };
                _sButton.HorizontalAlignment = HorizontalAlignment.Center;
                _sButton.Click += (_, _) => UpdateMazeCoord(Direction.Backward);
                DockPanel.SetDock(_sButton, Dock.Bottom);
            }
            root.Children.Add(_sButton);
            _eButton = new Button();
            {
                _eButton.Content = new Image { Source = EastArrow, Stretch = Stretch.None };
                _eButton.VerticalAlignment = VerticalAlignment.Center;
                _eButton.Click += (_, _) => UpdateMazeCoord(Direction.Right);
                DockPanel.SetDock(_eButton, Dock.Right);
            }
            root.Children.Add(_eButton);
            _wButton = new Button();
            {
                _wButton.Content = new Image { Source = WestArrow, Stretch = Stretch.None };
                _wButton.VerticalAlignment = VerticalAlignment.Center;
                _wButton.Click += (_, _) => UpdateMazeCoord(Direction.Left);
                DockPanel.SetDock(_wButton, Dock.Left);
            }
            root.Children.Add(_wButton);
            _specialButton = new Button();
            {
                _specialButton.HorizontalAlignment = HorizontalAlignment.Center;
                _specialButton.VerticalAlignment = VerticalAlignment.Center;
                _specialButton.Content = $"Special ({GetType().Name})";
                _specialButton.Click += (_, _) => OnSpecial();
            }
            root.Children.Add(_specialButton);
        }
        UpdateButtons();
        Content = root;
    }

    private void UpdateMazeCoord(Direction turnDir)
    {
        turnDir = CalcDir(turnDir);
        var xyd = GameState.MazeXyd.Value;
        var d = turnDir.Resolve(xyd.D);
        xyd = new GameState.MazeCoord(xyd.X + d.TranslateHorizontalDelta(1), xyd.Y - d.TranslateVerticalDelta(1), d);
        Console.Write($"Asking Tile at {xyd.X}:{xyd.Y} (D = {xyd.D})");
        if (GameState.Maze.Value[xyd.X, xyd.Y].CanEnter) GameState.MazeXyd.Value = xyd;
        GameState.Maze.Value[xyd.X, xyd.Y].TryEnter();
    }

    public bool TryEnter()
    {
        if (!CanEnter) return false;
        UpdateButtons();
        OnEnter();
        return true;
    }

    public void UpdateButtons()
    {
        Console.WriteLine($"Updating with TileDir = {Direction} and World = {GameState.MazeXyd.Value.D}");
        //_eButton.Visibility = CanWalkRight ? Visibility.Visible : Visibility.Collapsed;
        //_nButton.Visibility = CanWalkForward ? Visibility.Visible : Visibility.Collapsed;
        //_wButton.Visibility = CanWalkLeft ? Visibility.Visible : Visibility.Collapsed;
        //_sButton.Visibility = CanWalkLeft ? Visibility.Visible : Visibility.Collapsed;
        //_nButton.Content = new Image{Source = _nArrow, Stretch = Stretch.None};
        //_eButton.Content = new Image{Source = _eArrow, Stretch = Stretch.None};
        //_sButton.Content = new Image{Source = _sArrow, Stretch = Stretch.None};
        //_wButton.Content = new Image{Source = _wArrow, Stretch = Stretch.None};
        //_nButton.Content = "F";
        //_eButton.Content = "R";
        //_sButton.Content = "B";
        //_wButton.Content = "L";
        //_nButton.Content = new Image{Source = SwitchImgOnDir(CalcDir(Direction.Forward)), Stretch = Stretch.None};
        //_eButton.Content = new Image{Source = SwitchImgOnDir(CalcDir(Direction.Right)), Stretch = Stretch.None};
        //_sButton.Content = new Image{Source = SwitchImgOnDir(CalcDir(Direction.Backward)), Stretch = Stretch.None};
        //_wButton.Content = new Image{Source = SwitchImgOnDir(CalcDir(Direction.Left)), Stretch = Stretch.None};
        SwitchButtonOnDir(CalcDir(Direction.Right)).Visibility = CanWalkRight ? Visibility.Visible : Visibility.Hidden;
        SwitchButtonOnDir(CalcDir(Direction.Forward)).Visibility = CanWalkForward ? Visibility.Visible : Visibility.Hidden;
        SwitchButtonOnDir(CalcDir(Direction.Left)).Visibility = CanWalkLeft ? Visibility.Visible : Visibility.Hidden;
        SwitchButtonOnDir(CalcDir(Direction.Backward)).Visibility = this is EntryTile ? Visibility.Hidden : Visibility.Visible;
        _specialButton.Content = $"{GetType().Name} {Random.Shared.Next(999)}";
        //_specialButton.Visibility = HasSpecial ? Visibility.Visible : Visibility.Collapsed;
        
    }

    private ImageSource SwitchImgOnDir(Direction d) => d switch
    {
        Direction.North or Direction.Forward => NorthArrow,
        Direction.East => EastArrow,
        Direction.South => SouthArrow,
        Direction.West => WestArrow,
        Direction.Right => RightArrow,
        Direction.Left => LeftArrow,
        Direction.Backward => BackArrow,
        _ => throw new ArgumentOutOfRangeException(nameof(Direction), Direction, null)
    };

    private Button SwitchButtonOnDir(Direction d) => d switch
    {
        Direction.North or Direction.Forward => _nButton,
        Direction.East or Direction.Right => _eButton,
        Direction.South or Direction.Backward => _sButton,
        Direction.West or Direction.Left => _wButton,
        _ => throw new ArgumentOutOfRangeException(nameof(Direction), Direction, null)
    };

    private Direction CalcDir(Direction button)
    {
        return button.Clockwise(Direction.AntiClockwiseDelta(GameState.MazeXyd.Value.D));
    }
}