using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Game.ViewModels;

namespace Game;

internal class GameApp : Application
{
    private const string AssetRoot = @"Assets\";

    private readonly GameWindow _gameWindow = new();

    public GameApp()
    {
        GameState.CurrentStage.Changed += StageChanged; // Register before setting to avoid missing changes
        GameState.CurrentStage.Value = GameState.Stage.Booting;
        MainWindow = _gameWindow;
        ShutdownMode = ShutdownMode.OnMainWindowClose;
    }

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        GameState.CurrentStage.Value = GameState.Stage.Setup;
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
        Shutdown(-1);
    }

    protected override void OnExit(ExitEventArgs e)
    {
        base.OnExit(e);
        GameState.CurrentStage.Value = GameState.Stage.Off;
    }
}