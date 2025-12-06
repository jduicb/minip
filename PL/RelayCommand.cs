using System;
using System.Windows.Input;

namespace PL;

/// <summary>
/// Simple ICommand implementation for MVVM pattern
/// </summary>
public class RelayCommand : ICommand
{
    private readonly Action _execute;
    private readonly Func<bool>? _canExecute;

    public RelayCommand(Action execute, Func<bool>? canExecute = null)
    {
        _execute = execute;
        _canExecute = canExecute;
    }

    public event EventHandler? CanExecuteChanged
    {
        add => CommandManager.RequerySuggested += value;
        remove => CommandManager.RequerySuggested -= value;
    }

    public bool CanExecute(object? parameter) => _canExecute?.Invoke() ?? true;
    public void Execute(object? parameter) => _execute();
}

/// <summary>
/// Generic ICommand implementation for MVVM pattern with parameter
/// </summary>
public class RelayCommand<T> : ICommand
{
    private readonly Action<T?> _execute;
    private readonly Func<T?, bool>? _canExecute;

    public RelayCommand(Action<T?> execute, Func<T?, bool>? canExecute = null)
    {
        _execute = execute;
        _canExecute = canExecute;
    }

    public event EventHandler? CanExecuteChanged
    {
        add => CommandManager.RequerySuggested += value;
        remove => CommandManager.RequerySuggested -= value;
    }

    public bool CanExecute(object? parameter)
    {
        if (_canExecute == null) return true;
        
        if (parameter is T typedParameter)
            return _canExecute(typedParameter);
        
        if (parameter == null)
        {
            // Handle nullable value types (e.g., Nullable<int>)
            var nullableType = Nullable.GetUnderlyingType(typeof(T));
            if (nullableType != null || !typeof(T).IsValueType)
                return _canExecute(default);
        }
        
        return false;
    }

    public void Execute(object? parameter)
    {
        if (parameter is T typedParameter)
            _execute(typedParameter);
        else if (parameter == null)
        {
            // Handle nullable value types
            var nullableType = Nullable.GetUnderlyingType(typeof(T));
            if (nullableType != null || !typeof(T).IsValueType)
                _execute(default);
        }
    }
}
