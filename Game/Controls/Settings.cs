using System.Windows.Controls;
using Game.ViewModels;

namespace Game.Controls;

internal class Settings : UserControl
{
    public Settings()
    {
        var root = new StackPanel();
        {
            root.CanHorizontallyScroll = false;
            root.CanVerticallyScroll = true;
            var r1 = new CheckBox();
            {
                r1.Content = "Fullscreen";
                r1.IsChecked = SetupConfig.Fullscreen.Value;
                r1.Click += (_, _) => SetupConfig.Fullscreen.Value = r1.IsChecked ?? false;
            }
            root.Children.Add(r1);
            var r2 = new ComboBox();
            {
                r2.Items.Add("Below Chat");
                r2.Items.Add("Above Chat");
                r2.Items.Add("Hidden");
                r2.SelectionChanged += (_, _) => SetupConfig.CameraPosition.Value = Enum.GetValues<SetupConfig.CamPos>()[r2.SelectedIndex]; 
                r2.SelectedIndex = (int)SetupConfig.CameraPosition.Value;
            }
            root.Children.Add(r2);
            var r3 = new ComboBox();
            {
                r3.Items.Add("Right");
                r3.Items.Add("Left");
                r3.Items.Add("Hidden");
                r3.SelectionChanged += (_, _) => SetupConfig.ChatPosition.Value = Enum.GetValues<SetupConfig.ChatPos>()[r3.SelectedIndex];
                r3.SelectedIndex = (int)SetupConfig.ChatPosition.Value;
            }
            root.Children.Add(r3);
            var r4 = new CheckBox();
            {
                r4.Content = "Use Integrated Chat Display";
                r4.IsChecked = SetupConfig.UseIntegratedChat.Value;
                r4.Click += (_, _) => SetupConfig.UseIntegratedChat.Value = r4.IsChecked ?? false;
            }
            root.Children.Add(r4);
        }
        Content = root;
    }
}