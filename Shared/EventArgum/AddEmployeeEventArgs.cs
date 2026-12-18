using System;

namespace Shared.EventArgum
{
    /// <summary>
    /// Добавление сотрудника по запросу пользователя.
    /// </summary>
    public sealed class AddEmployeeEventArgs : EventArgs
    {
        /// <summary>
        /// ФИО сотрудника.
        /// </summary>
        public string Name { get; }

        /// <summary>
        /// Название должности.
        /// </summary>
        public string Position { get; }

        /// <summary>
        /// Месячный оклад до удержания комиссии.
        /// </summary>
        public double BaseSalary { get; }

        /// <summary>
        /// Название банка.
        /// </summary>
        public string BankName { get; }

        /// <summary>
        /// Сохраняет данные запроса.
        /// </summary>
        /// <param name="name">ФИО сотрудника.</param>
        /// <param name="position">Название должности.</param>
        /// <param name="baseSalary">Месячный оклад до удержания комиссии.</param>
        /// <param name="bankName">Название банка.</param>
        public AddEmployeeEventArgs(string name, string position, double baseSalary, string bankName)
        {
            Name = name;
            Position = position;
            BaseSalary = baseSalary;
            BankName = bankName;
        }
    }
}
