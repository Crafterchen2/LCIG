using System.Windows;
using System.Windows.Controls;

namespace Game.Controls.Maze;

internal abstract class Tile : UserControl
{
    public abstract bool CanWalkRight { get; }
    public abstract bool CanWalkForward { get; }
    public abstract bool CanWalkLeft { get; }
    
    public abstract bool CanEnter { get; }
    
    public abstract bool HasSpecial { get; }

    protected virtual void OnEnter() { }
    protected virtual void OnSpecial() { }

    protected object? RightButtonContent
    {
        get => _rtButton.Content;
        set => _rtButton.Content = value;
    }

    protected object? ForwardButtonContent
    {
        get => _fwButton.Content;
        set => _fwButton.Content = value;
    }

    protected object? LeftButtonContent
    {
        get => _ltButton.Content;
        set => _ltButton.Content = value;
    }

    protected object? BackwardButtonContent
    {
        get => _bwButton.Content;
        set => _bwButton.Content = value;
    }

    protected object? SpecialButtonContent
    {
        get => _spButton.Content;
        set => _spButton.Content = value;
    }

    private readonly Button _rtButton, _fwButton, _ltButton, _bwButton, _spButton;

    protected Tile()
    {
        var root = new DockPanel();
        {
            _rtButton = new Button();
            {
                _rtButton.Content = "Right";
                _rtButton.VerticalAlignment = VerticalAlignment.Center;
                _rtButton.Click += (_, _) => Console.WriteLine("TODO: Walk Right");
                DockPanel.SetDock(_rtButton, Dock.Right);
            }
            root.Children.Add(_rtButton);
            _fwButton = new Button();
            {
                _fwButton.Content = "Forward";
                _fwButton.HorizontalAlignment = HorizontalAlignment.Center;
                _fwButton.Click += (_, _) => Console.WriteLine("TODO: Walk Forward");
                DockPanel.SetDock(_fwButton, Dock.Top);
            }
            root.Children.Add(_fwButton);
            _ltButton = new Button();
            {
                _ltButton.Content = "Left";
                _ltButton.VerticalAlignment = VerticalAlignment.Center;
                _ltButton.Click += (_, _) => Console.WriteLine("TODO: Walk Left");
                DockPanel.SetDock(_ltButton, Dock.Left);
            }
            root.Children.Add(_ltButton);
            _bwButton = new Button();
            {
                _bwButton.Content = "Back";
                _bwButton.HorizontalAlignment = HorizontalAlignment.Center;
                _bwButton.Click += (_, _) => Console.WriteLine("TODO: Walk Backward");
                DockPanel.SetDock(_bwButton, Dock.Bottom);
            }
            root.Children.Add(_bwButton);
            _spButton = new Button();
            {
                _spButton.HorizontalAlignment = HorizontalAlignment.Center;
                _spButton.VerticalAlignment = VerticalAlignment.Center;
                _spButton.Content = "Special";
                _spButton.Click += (_, _) => OnSpecial();
            }
            root.Children.Add(_spButton);
        }
        Content = root;
    }

    public bool TryEnter()
    {
        if (!CanEnter) return false;
        OnEnter();
        return true;
    }

    public void UpdateButtonVisibilities()
    {
        _rtButton.Visibility = CanWalkRight ? Visibility.Visible : Visibility.Collapsed;
        _fwButton.Visibility = CanWalkForward ? Visibility.Visible : Visibility.Collapsed;
        _ltButton.Visibility = CanWalkLeft ? Visibility.Visible : Visibility.Collapsed;
        _spButton.Visibility = HasSpecial ? Visibility.Visible : Visibility.Collapsed;
    }
}