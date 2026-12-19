using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Input;

namespace DQMJoker3Pro
{
	internal class RelayCommand(Action<Object?> _action, Predicate<Object?> _predicate) : ICommand
	{
		public event EventHandler? CanExecuteChanged
		{
			add => CommandManager.RequerySuggested += value;
			remove => CommandManager.RequerySuggested -= value;
		}

		public bool CanExecute(Object? parameter) => _predicate(parameter);

		public void Execute(Object? parameter) => _action(parameter);
	}
}
