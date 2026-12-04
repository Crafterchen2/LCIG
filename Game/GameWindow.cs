using System.Windows;
using Game.Controls;
using Game.ViewModels;

namespace Game;

internal class GameWindow : Window
{
    internal GameWindow()
    {
        Title = "Game"; // TODO(flavor): Think of name for game
        SetFullscreen(SetupConfig.Fullscreen);
        GameState.CurrentStage.Changed += StageChanged;
        SetupConfig.Fullscreen.Changed += (_, newValue) => SetFullscreen(newValue);
    }

    private void StageChanged(GameState.Stage oldStage, GameState.Stage newStage)
    {
        switch (newStage)
        {
            case GameState.Stage.Setup:
                Content = new SetupAid();
            break;
            case GameState.Stage.MainMenu:
                Content = new MainMenu();
            break;
            case GameState.Stage.Intro:
                Content = "Intro here";
            break;
            case GameState.Stage.Maze or GameState.Stage.Boss:
                Content = "Actual Gameplay here";
            break;
            case GameState.Stage.Shutdown:
                GameState.CurrentStage.Changed -= StageChanged;
                Close();
            break;
            default:
                Content = null;
            break;
        }
    }

    private void SetFullscreen(bool fullscreen)
    {
        if (fullscreen)
        {
            WindowStyle = WindowStyle.None;
            ResizeMode = ResizeMode.NoResize;
            WindowState = WindowState.Maximized;
        }
        else
        {
            WindowStyle = WindowStyle.SingleBorderWindow;
            ResizeMode = ResizeMode.CanResize;
            WindowState = WindowState.Normal;
        }

        Focus();
    }
}