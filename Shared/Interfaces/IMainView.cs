using System;
using System.Collections.Generic;
using Shared.EventArgum;
using Shared.Dto;

namespace Shared.Interfaces
{
    /// <summary>
    /// Определяет запросы главного окна и способы отображения результатов.
    /// </summary>
    public interface IMainView
    {
        /// <summary>
        /// Добавление сотрудника по запросу пользователя.
        /// </summary>
        event EventHandler<AddEmployeeEventArgs> AddEmployeeRequested;

        /// <summary>
        /// Изменение оклада по запросу пользователя.
        /// </summary>
        event EventHandler<ChangeSalaryEventArgs> ChangeSalaryRequested;

        /// <summary>
        /// Смена банка по запросу пользователя.
        /// </summary>
        event EventHandler<ChangeBankEventArgs> ChangeBankRequested;

        /// <summary>
        /// Добавление сертификата по английскому языку по запросу пользователя.
        /// </summary>
        event EventHandler<AddEnglishEventArgs> AddEnglishRequested;

        /// <summary>
        /// Добавление учёной степени по запросу пользователя.
        /// </summary>
        event EventHandler<AddDegreeEventArgs> AddDegreeRequested;

        /// <summary>
        /// Удаление сотрудника по запросу пользователя.
        /// </summary>
        event EventHandler<DeleteEmployeeEventArgs> DeleteEmployeeRequested;

        /// <summary>
        /// Заполняет список должностей.
        /// </summary>
        /// <param name="positions">Названия должностей.</param>
        void ShowPositions(IReadOnlyList<string> positions);

        /// <summary>
        /// Заполняет список банков.
        /// </summary>
        /// <param name="bankNames">Названия банков.</param>
        void ShowBanks(IReadOnlyList<string> bankNames);

        /// <summary>
        /// Обновляет таблицу и сведения о выбранном сотруднике.
        /// </summary>
        /// <param name="employees">Актуальные записи для отображения.</param>
        void ShowEmployees(IReadOnlyList<EmployeeDto> employees);

        /// <summary>
        /// Показывает сообщение об ошибке.
        /// </summary>
        /// <param name="message">Текст сообщения.</param>
        void ShowError(string message);
    }
}
