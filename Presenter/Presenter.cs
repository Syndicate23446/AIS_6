using Shared.EventArgum;
using Shared.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Presenter
{
    /// <summary>
    /// Связывает запросы главного окна с моделью и передаёт результаты представлению.
    /// </summary>
    public class Presenter : IDisposable
    {
        private readonly IMainView _view;
        private readonly IEmployeeLogic _logic;

        /// <summary>
        /// Подключает обработчики до первой загрузки данных.
        /// </summary>
        /// <param name="view">Главное окно.</param>
        /// <param name="logic">Модель сотрудников.</param>
        public Presenter(IMainView view, IEmployeeLogic logic)
        {
            _view = view;
            _logic = logic;

            _view.AddEmployeeRequested += _logic.AddEmployee;
            _view.ChangeSalaryRequested += _logic.ChangeSalary;
            _view.ChangeBankRequested += _logic.ChangeBank;
            _view.AddEnglishRequested += _logic.AddEnglish;
            _view.AddDegreeRequested += _logic.AddDegree;
            _view.DeleteEmployeeRequested += _logic.DeleteEmployee;

            _logic.Initialized += OnInitialized;
            _logic.DataChanged += OnDataChanged;
            _logic.ErrorOccurred += OnErrorOccurred;
        }

        /// <summary>
        /// Запрашивает первоначальное заполнение списков и таблицы.
        /// </summary>
        public void Initialize()
        {
            _logic.Initialize();
        }

        private void OnInitialized(object sender, InitializedEventArgs e)
        {
            _view.ShowPositions(e.Positions);
            _view.ShowBanks(e.BankNames);
        }

        private void OnDataChanged(object sender, DataChangedEventArgs e)
        {
            _view.ShowEmployees(e.Employees);
        }

        private void OnErrorOccurred(object sender, ErrorOccurredEventArgs e)
        {
            _view.ShowError(e.Message);
        }

        /// <summary>
        /// Отключает все подписки между представлением и моделью при закрытии окна.
        /// </summary>
        public void Dispose()
        {
            _view.AddEmployeeRequested -= _logic.AddEmployee;
            _view.ChangeSalaryRequested -= _logic.ChangeSalary;
            _view.ChangeBankRequested -= _logic.ChangeBank;
            _view.AddEnglishRequested -= _logic.AddEnglish;
            _view.AddDegreeRequested -= _logic.AddDegree;
            _view.DeleteEmployeeRequested -= _logic.DeleteEmployee;

            _logic.Initialized -= OnInitialized;
            _logic.DataChanged -= OnDataChanged;
            _logic.ErrorOccurred -= OnErrorOccurred;
        }
    }
}
