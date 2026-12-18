using FitnessApp.Logic;
using FitnessApp.Logic.Interfaces;
using Ninject;
using System.Windows;
using static System.Net.Mime.MediaTypeNames;

namespace FitnessApp.ViewModels
{
    /// <summary>
    /// Создаёт ViewModel и уведомляет подписчиков о её создании.
    /// Не зависит от ViewManager и конкретных представлений.
    /// </summary>
    public class ViewModelManager
    {
        private readonly IKernel ninjectKernel;

        /// <summary>
        /// Возникает после создания новой ViewModel.
        /// </summary>
        public event EventHandler<ViewModelEventArgs>? ViewModelCreated;
        

        

        public ViewModelManager()
        {
            ninjectKernel = new StandardKernel(new SimpleConfigModule());
        }

        /// <summary>
        /// Создаёт главную ViewModel и уведомляет подписчиков.
        /// </summary>
        public MainViewModel Start()
        {
            IFitnessFacade facade = ninjectKernel.Get<IFitnessFacade>();
            var viewModel = new MainViewModel(facade);

            ViewModelCreated?.Invoke(this, new ViewModelEventArgs(viewModel));

            return viewModel;
        }
    }
}
