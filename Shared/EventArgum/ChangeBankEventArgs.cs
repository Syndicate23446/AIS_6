using System;

namespace Shared.EventArgum
{
    /// <summary>
    /// Смена банка по запросу пользователя.
    /// </summary>
    public sealed class ChangeBankEventArgs : EventArgs
    {
        /// <summary>
        /// Идентификатор сотрудника.
        /// </summary>
        public int EmployeeId { get; }

        /// <summary>
        /// Название банка.
        /// </summary>
        public string BankName { get; }

        /// <summary>
        /// Сохраняет данные запроса.
        /// </summary>
        /// <param name="employeeId">Идентификатор сотрудника.</param>
        /// <param name="bankName">Название банка.</param>
        public ChangeBankEventArgs(int employeeId, string bankName)
        {
            EmployeeId = employeeId;
            BankName = bankName;
        }
    }
}
