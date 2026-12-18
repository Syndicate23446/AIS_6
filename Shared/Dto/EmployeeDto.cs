using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.Dto
{
    /// <summary>
    /// Содержит данные для строки таблицы и подробного описания сотрудника.
    /// </summary>
    public sealed class EmployeeDto
    {
        /// <summary>
        /// Идентификатор сотрудника в модели.
        /// </summary>
        public int Id { get; }

        /// <summary>
        /// ФИО сотрудника.
        /// </summary>
        public string Name { get; }

        /// <summary>
        /// Название должности.
        /// </summary>
        public string Position { get; }

        /// <summary>
        /// Должность и все дополнительные характеристики.
        /// </summary>
        public string Info { get; }

        /// <summary>
        /// Месячный оклад до удержания комиссии.
        /// </summary>
        public double BaseSalary { get; }

        /// <summary>
        /// Название банка.
        /// </summary>
        public string BankName { get; }

        /// <summary>
        /// Сумма к перечислению после удержания комиссии.
        /// </summary>
        public double CalculatedSalary { get; }

        /// <summary>
        /// Сохраняет данные сотрудника на момент обновления списка.
        /// </summary>
        /// <param name="id">Идентификатор сотрудника в модели.</param>
        /// <param name="name">ФИО сотрудника.</param>
        /// <param name="position">Название должности.</param>
        /// <param name="info">Должность и все дополнительные характеристики.</param>
        /// <param name="baseSalary">Месячный оклад до удержания комиссии.</param>
        /// <param name="bankName">Название банка.</param>
        /// <param name="calculatedSalary">Сумма к перечислению после удержания комиссии.</param>
        public EmployeeDto(int id, string name, string position, string info, double baseSalary, string bankName, double calculatedSalary)
        {
            Id = id;
            Name = name;
            Position = position;
            Info = info;
            BaseSalary = baseSalary;
            BankName = bankName;
            CalculatedSalary = calculatedSalary;
        }
    }
}
