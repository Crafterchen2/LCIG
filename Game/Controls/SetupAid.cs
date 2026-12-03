using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Game.Controls;

public class SetupAid : UserControl
{
    private SetupWindow? _setupWindow;
    
    public SetupAid()
    {
        var root = new Grid();
        {
            var title = new Label();
            {
                title.HorizontalAlignment = HorizontalAlignment.Stretch;
                title.VerticalAlignment = VerticalAlignment.Stretch;
                title.HorizontalContentAlignment = HorizontalAlignment.Center;
                title.VerticalContentAlignment = VerticalAlignment.Center;
                title.FontSize = 50;
                title.Background = Brushes.LightGreen;
                title.Content = "This window should be visible on stream.";
            }
            root.Children.Add(title);
            var setup = new Button();
            {
                setup.HorizontalAlignment = HorizontalAlignment.Left;
                setup.VerticalAlignment = VerticalAlignment.Bottom;
                setup.Margin = new Thickness(20);
                setup.Click += ShowSetup;
                setup.Content = "Open Setup";
            }
            root.Children.Add(setup);
        }
        Content = root;
    }

    private void ShowSetup(object sender, RoutedEventArgs e)
    {
        if (_setupWindow is null or {IsClosed: true})
        {
            _setupWindow = new SetupWindow();
        }
        _setupWindow.Show();
        _setupWindow.Focus();
    }
}