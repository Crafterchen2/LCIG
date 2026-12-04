using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Game.ViewModels;

namespace Game;

internal class SetupWindow : Window
{
    internal bool IsClosed { get; private set; }
    
    internal SetupWindow()
    {
        Title = "Setup";
        ResizeMode = ResizeMode.NoResize;
        Width = 500;
        Height = 700;
        var root = new DockPanel();
        {
            var r1 = new Label();
            {
                r1.HorizontalContentAlignment = HorizontalAlignment.Center;
                r1.VerticalContentAlignment = VerticalAlignment.Center;
                r1.MinHeight = 50;
                r1.FontSize = 20;
                r1.Background = Brushes.LightCoral;
                r1.Content = "This window should NOT be visible on stream.";
                DockPanel.SetDock(r1, Dock.Top);
            }
            root.Children.Add(r1);
            var r2 = new TextBlock();
            {
                r2.TextWrapping = TextWrapping.Wrap;
                r2.Text = "This is the Setup Screen for <GAME NAME>. This window should not be visible on stream to avoid leaking details like keys and logins. Setup for the game is done ideally before the stream starts to avoid any risks.";
                DockPanel.SetDock(r2, Dock.Top);
            }
            root.Children.Add(r2);
            var r3 = new StackPanel();
            {
                r3.Orientation = Orientation.Horizontal;
                r3.HorizontalAlignment = HorizontalAlignment.Right;
                r3.Margin = new Thickness(5);
                var rs1 = new Button();
                {
                    rs1.Margin = new Thickness(0, 0, 2, 0);
                    rs1.IsCancel = true;
                    rs1.IsDefault = true; // When accidentally pressing ENTER, don't start the game.
                    rs1.Content = "Cancel";
                    rs1.Click += (_, _) => Close();
                }
                r3.Children.Add(rs1);
                var rs2 = new Button();
                {
                    rs2.Content = "Proceed to Main Menu";
                    rs2.Click += ProceedToMainMenu;
                }
                r3.Children.Add(rs2);
                DockPanel.SetDock(r3, Dock.Bottom);
            }
            root.Children.Add(r3);
            var r4 = new TabControl();
            {
                var rt1 = new TabItem();
                {
                    rt1.Header = "FAQ & Tutorial";
                    rt1.Content = "This is the spot for FAQ and tutorial. Make a new UserControl!";
                }
                r4.Items.Add(rt1);
                var rt2 = new TabItem();
                {
                    rt2.Header = "Game";
                    rt2.Content = "This is the spot for game settings. Make a new UserControl!";
                }
                r4.Items.Add(rt2);
                var rt3 = new TabItem();
                {
                    rt3.Header = "Streaming & Chat";
                    rt3.Content = "This is the spot for stream and chat settings. Make a new UserControl!";
                }
                r4.Items.Add(rt3);
                var rt4 = new TabItem();
                {
                    rt4.Header = "Credits & Licenses";
                    rt4.Content = "This is the spot for credits and disclosure of other licenses (if needed). Make a new UserControl!";
                }
                r4.Items.Add(rt4);
            }
            root.Children.Add(r4);
        }
        Content = root;
    }

    private void ProceedToMainMenu(object sender, RoutedEventArgs e)
    {
        Close();
        GameState.CurrentStage.Value = GameState.Stage.MainMenu;
    }

    protected override void OnClosed(EventArgs e)
    {
        IsClosed = true;
        base.OnClosed(e);
    }
}