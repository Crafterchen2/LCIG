using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using Game.ViewModels;

namespace Game.Controls;

public class MainMenu : UserControl
{
    public MainMenu()
    {
        Background = Brushes.LightBlue;
        var root = new StackPanel();
        {
            root.HorizontalAlignment = HorizontalAlignment.Center;
            root.VerticalAlignment = VerticalAlignment.Center;
            var r1 = new Label();
            {
                r1.HorizontalContentAlignment = HorizontalAlignment.Center;
                r1.FontSize = 50;
                r1.Content = "LOGO HERE";
            }
            root.Children.Add(r1);
            var r2 = new Rectangle();
            {
                r2.Height = 4;
                r2.RadiusX = 2;
                r2.RadiusY = 2;
                r2.Fill = Brushes.LightGray;
                r2.Margin = new Thickness(0, 10, 0, 20);
            }
            root.Children.Add(r2);
            var r3 = new Button();
            {
                r3.Content = "Start";
                r3.Click += StartGame;
            }
            root.Children.Add(r3);
            var r4 = new Button();
            {
                r4.Content = "Setup";
                r4.Click += ReturnToSetup;
            }
            root.Children.Add(r4);
            var r5 = new Button();
            {
                r5.Content = "Exit";
                r5.Click += ShutdownGame;
            }
            root.Children.Add(r5);
        }
        Content = root;
    }

    private void ShutdownGame(object sender, RoutedEventArgs e)
    {
        GameState.CurrentStage.Value = GameState.Stage.Shutdown;
    }

    private void ReturnToSetup(object sender, RoutedEventArgs e)
    {
        GameState.CurrentStage.Value = GameState.Stage.Setup;
    }

    private void StartGame(object sender, RoutedEventArgs e)
    {
        GameState.CurrentStage.Value = GameState.Stage.Intro;
    }
}