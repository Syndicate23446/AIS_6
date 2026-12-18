using System;
using System.Collections.Generic;
using Model.Banks;
using Model.Employees;

namespace Model
{
    /// <summary>
    /// Создаёт сотрудников по названию должности.
    /// </summary>
    public class EmployeeFactory
    {
        /// <summary>
        /// Возвращает названия должностей для списка на форме.
        /// </summary>
        public IEnumerable<string> Positions
        {
            get
            {
                return new string[] { Engineer.PositionName, Manager.PositionName, Scientist.PositionName };
            }
        }

        /// <summary>
        /// Создаёт сотрудника выбранной должности.
        /// </summary>
        /// <param name="position">Название должности из списка фабрики.</param>
        /// <param name="name">ФИО сотрудника.</param>
        /// <param name="baseSalary">Оклад до удержания комиссии.</param>
        /// <param name="bankService">Банк для выплаты зарплаты.</param>
        /// <returns>Новый сотрудник выбранной должности без дополнительных характеристик.</returns>
        /// <exception cref="ArgumentException">Должность отсутствует в списке.</exception>
        public Employee CreateEmployee(string position, string name, double baseSalary, IBankService bankService)
        {
            switch (position)
            {
                case Engineer.PositionName:
                    return new Engineer(name, baseSalary, bankService);

                case Manager.PositionName:
                    return new Manager(name, baseSalary, bankService);

                case Scientist.PositionName:
                    return new Scientist(name, baseSalary, bankService);

                default:
                    throw new ArgumentException("Выберите должность из списка.");
            }
        }
    }
}
