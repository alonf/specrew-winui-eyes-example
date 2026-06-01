using System.Windows.Input;

namespace WinUIEyes.App.Views;

public sealed class RelayCommand(Action execute) : ICommand
{
    public event EventHandler? CanExecuteChanged;

    public bool CanExecute(object? parameter) => true;

    public void Execute(object? parameter)
    {
        execute();
        CanExecuteChanged?.Invoke(this, EventArgs.Empty);
    }
}
