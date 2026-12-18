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
        private readonly Dictionary<string, Func<string, double, IBankService, Employee>> _positions;

        /// <summary>
        /// Получает названия всех должностей, доступных при создании сотрудника.
        /// </summary>
        public IEnumerable<string> Positions
        {
            get { return _positions.Keys; }
        }

        /// <summary>
        /// Связывает каждую должность с функцией создания сотрудника.
        /// </summary>
        public EmployeeFactory()
        {
            _positions = new Dictionary<string, Func<string, double, IBankService, Employee>>();

            _positions.Add(Engineer.PositionName, (name, salary, bank) => new Engineer(name, salary, bank));

            _positions.Add(Manager.PositionName, (name, salary, bank) => new Manager(name, salary, bank));

            _positions.Add(Scientist.PositionName, (name, salary, bank) => new Scientist(name, salary, bank));
        }

        /// <summary>
        /// Находит функцию для выбранной должности и создаёт сотрудника.
        /// </summary>
        /// <param name="position">Название должности из списка фабрики.</param>
        /// <param name="name">ФИО сотрудника.</param>
        /// <param name="baseSalary">Оклад до удержания комиссии.</param>
        /// <param name="bankService">Банк для выплаты зарплаты.</param>
        /// <returns>Новый сотрудник выбранной должности без дополнительных характеристик.</returns>
        /// <exception cref="ArgumentException">Должность отсутствует в списке.</exception>
        public Employee CreateEmployee(string position, string name, double baseSalary, IBankService bankService)
        {
            Func<string, double, IBankService, Employee> create;

            if (string.IsNullOrWhiteSpace(position) || !_positions.TryGetValue(position, out create))
            {
                throw new ArgumentException("Выберите должность из списка.");
            }

            return create(name, baseSalary, bankService);
        }
    }
}
