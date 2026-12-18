using System;
using System.Collections.Generic;
using System.Windows;
using FitnessApp.ViewModels;

namespace FitnessApp.Wpf
{
    /// <summary>
    /// Подписывается на создание ViewModel, создаёт соответствующие View,
    /// хранит их и управляет отображением и закрытием.
    /// </summary>
    public class ViewManager : IViewManager
    {
        private readonly Dictionary<ViewModel, View> views = new();

        /// <summary>
        /// Подписывает ViewManager на события ViewModelManager.
        /// </summary>
        public void Subscribe(ViewModelManager viewModelManager)
        {
            if (viewModelManager == null)
                throw new ArgumentNullException(nameof(viewModelManager));

            viewModelManager.ViewModelCreated += OnViewModelCreated;
        }

        /// <summary>
        /// Реагирует на создание ViewModel: создаёт, регистрирует и показывает View.
        /// </summary>
        private void OnViewModelCreated(object? sender, ViewModelEventArgs e)
        {
            View view;

            // Сопоставление конкретной ViewModel с её представлением.
            if (e.ViewModel is MainViewModel)
                view = new MainView();
            else
                throw new NotSupportedException(
                    "Для этой ViewModel не зарегистрировано соответствующее представление.");

            Register(e.ViewModel, view);

            if (Application.Current != null)
                Application.Current.MainWindow = view;

            Show(e.ViewModel);
        }

        /// <summary>
        /// Регистрирует окно, соответствующее ViewModel.
        /// </summary>
        public void Register(ViewModel viewModel, View view)
        {
            if (viewModel == null)
                throw new ArgumentNullException(nameof(viewModel));
            if (view == null)
                throw new ArgumentNullException(nameof(view));
            if (views.ContainsKey(viewModel))
                throw new InvalidOperationException("Для этой ViewModel окно уже зарегистрировано.");

            views.Add(viewModel, view);
            view.Closed += (_, _) => views.Remove(viewModel);
        }

        /// <summary>Показывает зарегистрированное окно.</summary>
        public void Show(ViewModel viewModel)
        {
            if (!views.TryGetValue(viewModel, out View? view))
                throw new InvalidOperationException("Окно для этой ViewModel не зарегистрировано.");

            view.Bind(viewModel);
            if (view.IsVisible)
                view.Activate();
            else
                view.Show();
        }

        /// <summary>Закрывает окно, связанное с указанной ViewModel.</summary>
        public void Close(ViewModel viewModel)
        {
            if (views.TryGetValue(viewModel, out View? view))
                view.Close();
        }

        /// <summary>Закрывает все зарегистрированные окна.</summary>
        public void CloseAll()
        {
            foreach (View view in new List<View>(views.Values))
                view.Close();

            views.Clear();
        }
    }
}
