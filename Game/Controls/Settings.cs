using System.Windows.Controls;
using Game.ViewModels;

namespace Game.Controls;

internal class Settings : UserControl
{
    internal Settings()
    {
        var root = new StackPanel();
        {
            root.CanHorizontallyScroll = false;
            root.CanVerticallyScroll = true;
            var r1 = new CheckBox();
            {
                r1.Content = "Fullscreen";
                r1.IsChecked = SetupConfig.Fullscreen;
                r1.Click += (_, _) => SetupConfig.Fullscreen.Value = r1.IsChecked ?? false;
            }
            root.Children.Add(r1);
        }
        Content = root;
    }
}