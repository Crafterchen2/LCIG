using System.Windows.Input;

namespace Engine;

public class UniversalCommand : ICommand
{
    private readonly Action<object?> execute;
    private readonly Predicate<object?>? canExecute;
    private readonly bool defaultCanExecute;

    public event EventHandler? CanExecuteChanged;

    public UniversalCommand(Action<object?> execute, bool defaultCanExecute = true)
    {
        this.execute = execute;
        canExecute = null;
        this.defaultCanExecute = defaultCanExecute;
    }

    public UniversalCommand(Action<object?> execute, Predicate<object?> canExecute)
    {
        this.execute = execute;
        this.canExecute = canExecute;
        defaultCanExecute = false;
    }

    public bool CanExecute(object? parameter) => canExecute?.Invoke(parameter) ?? defaultCanExecute;
    public void Execute(object? parameter) => execute.Invoke(parameter);
    public void InvokeCanExecuteChanged(EventArgs? args) => CanExecuteChanged?.Invoke(this, args ?? EventArgs.Empty);
}