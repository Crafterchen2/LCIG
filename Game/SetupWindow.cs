using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Game.Controls;
using Game.ViewModels;

namespace Game;

internal class SetupWindow : Window
{
    internal static SetupWindow? Window { get; private set; }

    internal bool IsClosed { get; private set; }

    private SetupWindow()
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
                BuildButtons(r3);
                GameState.CurrentStage.Changed += (_, _) => BuildButtons(r3);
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
                    rt2.Header = "Game Settings";
                    rt2.Content = new Settings();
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
                    rt4.Content =
                        "This is the spot for credits and disclosure of other licenses (if needed). Make a new UserControl!";
                }
                r4.Items.Add(rt4);
            }
            root.Children.Add(r4);
        }
        Content = root;
    }

    private void BuildButtons(StackPanel panel)
    {
        panel.Children.Clear();
        var rs1 = new Button();
        {
            rs1.IsCancel = true;
            rs1.IsDefault = true; // When accidentally pressing ENTER, don't start the game.
            rs1.Content = "Close";
            rs1.Click += (_, _) => Close();
        }
        panel.Children.Add(rs1);
        switch (GameState.CurrentStage.Value)
        {
            case GameState.Stage.Setup:
                var rs2 = new Button();
                {
                    rs2.Margin = new Thickness(3, 0, 3, 0);
                    rs2.Content = "Proceed to Main Menu";
                    rs2.Click += ProceedToMainMenu;
                }
                panel.Children.Add(rs2);
                var rs3 = new Button();
                {
                    rs3.Content = "Proceed to Main Menu and Close";
                    rs3.Click += CloseAndProceedToMainMenu;
                }
                panel.Children.Add(rs3);
            break;
            case GameState.Stage.MainMenu:
                var rs4 = new Button();
                {
                    rs4.Margin = new Thickness(3, 0, 0, 0);
                    rs4.Content = "Return to Setup";
                    rs4.Click += ReturnToSetup;
                }
                panel.Children.Add(rs4);
            break;
        }
    }

    private void ReturnToSetup(object sender, RoutedEventArgs e)
    {
        GameState.CurrentStage.Value = GameState.Stage.Setup;
    }

    private void ProceedToMainMenu(object sender, RoutedEventArgs e)
    {
        GameState.CurrentStage.Value = GameState.Stage.MainMenu;
    }

    private void CloseAndProceedToMainMenu(object sender, RoutedEventArgs e)
    {
        Close();
        ProceedToMainMenu(sender, e);
    }

    internal static void ShowWindow()
    {
        if (Window is null or { IsClosed: true })
        {
            Window = new SetupWindow();
        }

        Window.Show();
    }

    protected override void OnClosed(EventArgs e)
    {
        IsClosed = true;
        base.OnClosed(e);
    }
}