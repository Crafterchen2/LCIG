using System.Windows;
using Game.Controls;
using Game.ViewModels;

namespace Game;

internal class GameWindow : Window
{
    internal GameWindow()
    {
        Title = "Game"; // TODO(flavor): Think of name for game
        GameState.StageChanged += StageChanged;
    }

    private void StageChanged(GameState.Stage oldStage, GameState.Stage newStage)
    {
        Content = newStage switch
        {
            GameState.Stage.Setup => new SetupAid(),
            GameState.Stage.MainMenu => new MainMenu(),
            GameState.Stage.Intro => "Intro here",
            GameState.Stage.Maze or GameState.Stage.Boss => "Actual Gameplay here",
            _ => null
        };
    }
}