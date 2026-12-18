using System;
using System.Collections.Generic;
using Shared.Dto;

namespace Shared.EventArgum
{
    /// <summary>
    /// Передаёт актуальный список сотрудников при запуске и после успешных изменений.
    /// </summary>
    public sealed class DataChangedEventArgs : EventArgs
    {
        /// <summary>
        /// Список сотрудников на момент события.
        /// </summary>
        public IReadOnlyList<EmployeeDto> Employees { get; }

        /// <summary>
        /// Сохраняет данные события.
        /// </summary>
        /// <param name="employees">Список сотрудников на момент события.</param>
        public DataChangedEventArgs(IEnumerable<EmployeeDto> employees)
        {
            Employees = new List<EmployeeDto>(employees).AsReadOnly();
        }
    }
}
