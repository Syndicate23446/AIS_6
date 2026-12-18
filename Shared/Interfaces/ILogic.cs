using System;
using Shared.EventArgum;

namespace Shared.Interfaces
{
    /// <summary>
    /// Управляет сотрудниками и передаёт результаты операций через события.
    /// </summary>
    public interface IEmployeeLogic
    {
        /// <summary>
        /// Передаёт перечни должностей и банков при инициализации.
        /// </summary>
        event EventHandler<InitializedEventArgs> Initialized;

        /// <summary>
        /// Передаёт актуальный список сотрудников при запуске и после успешных изменений.
        /// </summary>
        event EventHandler<DataChangedEventArgs> DataChanged;

        /// <summary>
        /// Передаёт описание ошибки при выполнении запроса.
        /// </summary>
        event EventHandler<ErrorOccurredEventArgs> ErrorOccurred;

        /// <summary>
        /// Передаёт доступные должности, банки и текущий список сотрудников.
        /// </summary>
        void Initialize();

        /// <summary>
        /// Добавляет сотрудника с выбранной должностью и банком.
        /// </summary>
        /// <param name="sender">Источник запроса.</param>
        /// <param name="e">Данные запроса пользователя.</param>
        void AddEmployee(object sender, AddEmployeeEventArgs e);

        /// <summary>
        /// Изменяет оклад выбранного сотрудника.
        /// </summary>
        /// <param name="sender">Источник запроса.</param>
        /// <param name="e">Данные запроса пользователя.</param>
        void ChangeSalary(object sender, ChangeSalaryEventArgs e);

        /// <summary>
        /// Заменяет банковский сервис выбранного сотрудника.
        /// </summary>
        /// <param name="sender">Источник запроса.</param>
        /// <param name="e">Данные запроса пользователя.</param>
        void ChangeBank(object sender, ChangeBankEventArgs e);

        /// <summary>
        /// Добавляет знание английского языка на уровне Intermediate.
        /// </summary>
        /// <param name="sender">Источник запроса.</param>
        /// <param name="e">Данные запроса пользователя.</param>
        void AddEnglish(object sender, AddEnglishEventArgs e);

        /// <summary>
        /// Добавляет учёную степень выбранному сотруднику.
        /// </summary>
        /// <param name="sender">Источник запроса.</param>
        /// <param name="e">Данные запроса пользователя.</param>
        void AddDegree(object sender, AddDegreeEventArgs e);

        /// <summary>
        /// Удаляет сотрудника вместе со всеми его характеристиками.
        /// </summary>
        /// <param name="sender">Источник запроса.</param>
        /// <param name="e">Данные запроса пользователя.</param>
        void DeleteEmployee(object sender, DeleteEmployeeEventArgs e);
    }
}
