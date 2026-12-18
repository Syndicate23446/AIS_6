using System;

namespace Shared.EventArgum
{
    /// <summary>
    /// Удаление сотрудника по запросу пользователя.
    /// </summary>
    public sealed class DeleteEmployeeEventArgs : EventArgs
    {
        /// <summary>
        /// Идентификатор сотрудника.
        /// </summary>
        public int EmployeeId { get; }

        /// <summary>
        /// Сохраняет данные запроса.
        /// </summary>
        /// <param name="employeeId">Идентификатор сотрудника.</param>
        public DeleteEmployeeEventArgs(int employeeId)
        {
            EmployeeId = employeeId;
        }
    }
}
