using System;

namespace FitnessApp.ViewModels
{
    /// <summary>
    /// Аргументы события о создании ViewModel.
    /// </summary>
    public sealed class ViewModelEventArgs : EventArgs
    {
        public ViewModel ViewModel { get; }

        public ViewModelEventArgs(ViewModel viewModel)
        {
            ViewModel = viewModel ?? throw new ArgumentNullException(nameof(viewModel));
        }
    }
}
