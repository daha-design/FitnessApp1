using FitnessApp.ConsoleApp;
using FitnessApp.ViewModels;
using FitnessApp.Wpf;
using System.Windows;

namespace FitnessApp.Presenter
{
    /// <summary>
    /// Единая точка входа приложения. Пользователь выбирает интерфейс:
    /// WPF (MVVM) или консоль (MVP).
    /// </summary>
    internal static class Program
    {
        [STAThread]
        private static void Main(string[] args)
        {
            
            Console.WriteLine("1. Запустить WPF (MVVM)");
            Console.WriteLine("2. Запустить консоль (MVP)");
            Console.WriteLine("0. Выход");
            Console.Write("Выберите вариант запуска: ");

            string choice = Console.ReadLine() ?? string.Empty;

            switch (choice)
            {
                case "1":
                    RunWpf();
                    break;
                case "2":
                    RunConsole();
                    break;
                case "0":
                    return;
                default:
                    Console.WriteLine("Неизвестный вариант запуска.");
                    break;
            }
        }

        private static void RunWpf()
        {
            var application = new Application();
            var viewModelManager = new ViewModelManager();
            var viewManager = new ViewManager();

            // Сначала подписываемся, чтобы не пропустить событие создания ViewModel.
            viewManager.Subscribe(viewModelManager);
            viewModelManager.Start();

            // ViewManager создаёт и назначает главное окно при обработке события.
            application.Run();
        }

        private static void RunConsole()
        {
            var view = new ConsoleView();
            TrainingPresenter presenter = AppBootstrapper.CreatePresenter(view);
            view.Run();
        }
    }
}
