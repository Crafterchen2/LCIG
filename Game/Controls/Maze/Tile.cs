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
        get => _spcBtn.Content;
        set => _spcBtn.Content = value;
    }

    private readonly Button _fwdBtn, _rgtBtn, _bwdBtn, _lftBtn, _spcBtn;
    private readonly DockPanel _buttons;

    protected Tile(Direction direction, Asset background)
    {
        Direction = direction;
        RenderOptions.SetBitmapScalingMode(this, BitmapScalingMode.NearestNeighbor);
        var root = new Grid();
        {
            root.Children.Add(new Image
            {
                RenderTransform = new RotateTransform(Direction switch
                {
                    Direction.North or Direction.Forward => 0,
                    Direction.East or Direction.Right => 90,
                    Direction.South or Direction.Backward => 180,
                    Direction.West or Direction.Left => 270,
                    _ => throw new ArgumentOutOfRangeException(nameof(Direction), Direction, null)
                }, GameScene.CellSize / 2, GameScene.CellSize / 2),
                Source = background.GetData<BitmapImage>()
            });
            _buttons = new DockPanel();
            {
                _buttons.Children.Add(_fwdBtn = MakeDirButton(Direction.Forward));
                _buttons.Children.Add(_bwdBtn = MakeDirButton(Direction.Backward));
                _buttons.Children.Add(_rgtBtn = MakeDirButton(Direction.Right));
                _buttons.Children.Add(_lftBtn = MakeDirButton(Direction.Left));
                _spcBtn = new Button();
                {
                    _spcBtn.HorizontalAlignment = HorizontalAlignment.Center;
                    _spcBtn.VerticalAlignment = VerticalAlignment.Center;
                    _spcBtn.Content = $"Special ({GetType().Name})";
                    _spcBtn.Name = "SpecialBtn";
                    _spcBtn.Click += (_, _) => OnSpecial();
                }
                _buttons.Children.Add(_spcBtn);
            }
            root.Children.Add(_buttons);
        }
        Content = root;
    }

    private void UpdateMazeCoord(Direction turnDir)
    {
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
        _buttons.RenderTransform = new RotateTransform(GameState.MazeXyd.Value.D switch
        {
            Direction.North or Direction.Forward => 0,
            Direction.East or Direction.Right => 90,
            Direction.South or Direction.Backward => 180,
            Direction.West or Direction.Left => 270,
            _ => throw new ArgumentOutOfRangeException(nameof(Direction), Direction, null)
        }, GameScene.CellSize / 2, GameScene.CellSize / 2);
        
        /*
         * Visibility of buttons:
         * 1. Calculate Shape
         * 2. Rotate this shape according to camera
         * 3. Apply shape to buttons
         * Unaffected by return value of TryEnter. if the player can't enter, then display a popup.
         */
        _spcBtn.Content = $"{GetType().Name} {Random.Shared.Next(999)}"; // TODO: Remove debug
        //_specialButton.Visibility = HasSpecial ? Visibility.Visible : Visibility.Collapsed; // TODO: Reactivate
    }

    private Button MakeDirButton(Direction dir)
    {
        var rv = new Button();
        {
            rv.Content = new Image { Stretch = Stretch.None, Source = Assets.Arrows.FromDirection(dir).GetData<BitmapImage>()};
            rv.Name = $"{dir}Button";
            if (dir.IsVertical) rv.HorizontalAlignment = HorizontalAlignment.Center;
            if (dir.IsHorizontal) rv.VerticalAlignment = VerticalAlignment.Center;
            rv.Click += (_, _) => UpdateMazeCoord(dir);
            DockPanel.SetDock(rv, dir switch
            {
                Direction.North or Direction.Forward => Dock.Top,
                Direction.East or Direction.Right => Dock.Right,
                Direction.South or Direction.Backward => Dock.Bottom,
                Direction.West or Direction.Left => Dock.Left,
                _ => throw new ArgumentOutOfRangeException(nameof(dir))
            });
        }
        return rv;
    }
}