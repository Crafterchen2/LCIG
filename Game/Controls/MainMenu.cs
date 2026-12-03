using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Game.Controls;

public class MainMenu : UserControl
{
    public MainMenu()
    {
        Content = new Label
        {
            HorizontalAlignment = HorizontalAlignment.Stretch,
            VerticalAlignment = VerticalAlignment.Stretch,
            HorizontalContentAlignment = HorizontalAlignment.Center,
            VerticalContentAlignment = VerticalAlignment.Center,
            FontSize = 50,
            Background = Brushes.LightBlue,
            Content = "LOGO HERE"
        };
    }
}