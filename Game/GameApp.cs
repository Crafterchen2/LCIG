using System.Windows;
using Game.ViewModels;

namespace Game;

internal class GameApp : Application
{
    private readonly GameWindow _gameWindow = new();
    
    internal GameApp()
    {
        GameState.StageChanged += StageChanged; // Register before setting to avoid missing changes
        GameState.CurrentStage = GameState.Stage.Booting;
        MainWindow = _gameWindow;
        ShutdownMode = ShutdownMode.OnMainWindowClose;
    }

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        GameState.CurrentStage = GameState.Stage.Setup;
        _gameWindow.Show();
    }

    private void StageChanged(GameState.Stage oldStage, GameState.Stage newStage)
    {
        if (newStage is not GameState.Stage.Crash) return;
        MessageBox.Show(
            owner: _gameWindow,
            caption: "The game has crashed :(",
            messageBoxText: $"The Application has detected an unrecoverable error or an illegal state.\n\nStage: {oldStage}\nMessage: {GameState.CrashMsg ?? "No Message."}",
            icon: MessageBoxImage.Error,
            button: MessageBoxButton.OK
        );
        GameState.CurrentStage = GameState.Stage.Shutdown;
        Shutdown(-1);
    }

    protected override void OnExit(ExitEventArgs e)
    {
        GameState.CurrentStage = GameState.Stage.Shutdown;
        base.OnExit(e);
        GameState.CurrentStage = GameState.Stage.Off;
    }
}