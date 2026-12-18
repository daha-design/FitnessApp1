namespace FitnessApp.ViewModels
{
    /// <summary>
    /// Абстракция управления уже зарегистрированными представлениями.
    /// Реализуется в слое View. ViewModelManager от неё не зависит.
    /// </summary>
    public interface IViewManager
    {
        void Show(ViewModel viewModel);
        void Close(ViewModel viewModel);
    }
}
