using System;

namespace Shared.EventArgum
{
    /// <summary>
    /// Изменение оклада по запросу пользователя.
    /// </summary>
    public sealed class ChangeSalaryEventArgs : EventArgs
    {
        /// <summary>
        /// Идентификатор сотрудника.
        /// </summary>
        public int EmployeeId { get; }

        /// <summary>
        /// Новый месячный оклад до удержания комиссии.
        /// </summary>
        public double BaseSalary { get; }

        /// <summary>
        /// Сохраняет данные запроса.
        /// </summary>
        /// <param name="employeeId">Идентификатор сотрудника.</param>
        /// <param name="baseSalary">Новый месячный оклад до удержания комиссии.</param>
        public ChangeSalaryEventArgs(int employeeId, double baseSalary)
        {
            EmployeeId = employeeId;
            BaseSalary = baseSalary;
        }
    }
}
