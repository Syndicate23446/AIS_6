using System;
using System.Collections.Generic;
using Model.Banks;
using Model.Decorators;
using Model.Employees;
using Shared.Interfaces;
using Shared.EventArgum;
using Shared.Dto;

namespace Model
{
    /// <summary>
    /// Хранит сотрудников в памяти и сообщает о результатах операций.
    /// </summary>
    public class EmployeeLogic : IEmployeeLogic
    {
        private readonly Dictionary<int, Employee> _employees = new Dictionary<int, Employee>();
        private readonly Dictionary<string, IBankService> _bankServices = new Dictionary<string, IBankService>();

        private readonly EmployeeFactory _employeeFactory;
        private int _id = 1;

        /// <summary>
        /// Передаёт доступные должности и банки при инициализации.
        /// </summary>
        public event EventHandler<InitializedEventArgs> Initialized;

        /// <summary>
        /// Передаёт данные для таблицы при запуске и после успешного изменения.
        /// </summary>
        public event EventHandler<DataChangedEventArgs> DataChanged;

        /// <summary>
        /// Передаёт описание ошибки при выполнении запроса.
        /// </summary>
        public event EventHandler<ErrorOccurredEventArgs> ErrorOccurred;

        /// <summary>
        /// Создаёт пустой список сотрудников и регистрирует банковские сервисы.
        /// </summary>
        /// <param name="employeeFactory">Фабрика сотрудников.</param>
        /// <param name="bankServices">Доступные сервисы с уникальными названиями.</param>
        public EmployeeLogic(EmployeeFactory employeeFactory, IEnumerable<IBankService> bankServices)
        {
            _employeeFactory = employeeFactory;

            foreach (IBankService bank in bankServices)
            {
                if (bank == null || string.IsNullOrWhiteSpace(bank.Name))
                {
                    throw new ArgumentException("У каждого банка должно быть название.");
                }

                if (_bankServices.ContainsKey(bank.Name))
                {
                    throw new ArgumentException("Банк уже зарегистрирован: " + bank.Name);
                }

                _bankServices.Add(bank.Name, bank);
            }

            if (_bankServices.Count == 0)
            {
                throw new ArgumentException("Укажите хотя бы один банк.");
            }
        }

        /// <summary>
        /// После подписки обработчиков передаёт списки для выбора, затем текущую таблицу.
        /// </summary>
        public void Initialize()
        {
            Initialized?.Invoke(this, new InitializedEventArgs(_employeeFactory.Positions, _bankServices.Keys));

            OnDataChanged();
        }

        /// <summary>
        /// Создаёт сотрудника и присваивает ему новый идентификатор.
        /// </summary>
        /// <param name="sender">Источник запроса.</param>
        /// <param name="e">ФИО, должность, оклад и выбранный банк.</param>
        public void AddEmployee(object sender, AddEmployeeEventArgs e)
        {
            ApplyChange(e);
        }

        /// <summary>
        /// Изменяет оклад, сохраняя банк, должность и все характеристики сотрудника.
        /// </summary>
        /// <param name="sender">Источник запроса.</param>
        /// <param name="e">Идентификатор сотрудника и новый оклад.</param>
        public void ChangeSalary(object sender, ChangeSalaryEventArgs e)
        {
            ApplyChange(e);
        }

        /// <summary>
        /// Заменяет стратегию расчёта выплаты для одного сотрудника.
        /// </summary>
        /// <param name="sender">Источник запроса.</param>
        /// <param name="e">Идентификатор сотрудника и название нового банка.</param>
        public void ChangeBank(object sender, ChangeBankEventArgs e)
        {
            ApplyChange(e);
        }

        /// <summary>
        /// Добавляет сотруднику знание английского языка на уровне Intermediate.
        /// </summary>
        /// <param name="sender">Источник запроса.</param>
        /// <param name="e">Идентификатор сотрудника, название и год выдачи сертификата.</param>
        public void AddEnglish(object sender, AddEnglishEventArgs e)
        {
            ApplyChange(e);
        }

        /// <summary>
        /// Дополняет сведения о сотруднике учёной степенью.
        /// </summary>
        /// <param name="sender">Источник запроса.</param>
        /// <param name="e">Идентификатор сотрудника, область наук, тема и год защиты.</param>
        public void AddDegree(object sender, AddDegreeEventArgs e)
        {
            ApplyChange(e);
        }

        /// <summary>
        /// Удаляет запись сотрудника вместе со всеми его характеристиками.
        /// </summary>
        /// <param name="sender">Источник запроса.</param>
        /// <param name="e">Идентификатор удаляемого сотрудника.</param>
        public void DeleteEmployee(object sender, DeleteEmployeeEventArgs e)
        {
            ApplyChange(e);
        }

        private void ApplyChange(EventArgs request)
        {
            if (request == null)
            {
                OnErrorOccurred("Отсутствуют данные запроса.");
                return;
            }

            try
            {
                switch (request)
                {
                    case AddEmployeeEventArgs addEmployee:
                        CreateEmployee(addEmployee);
                        break;

                    case ChangeSalaryEventArgs changeSalary:
                        SetSalary(changeSalary);
                        break;

                    case ChangeBankEventArgs changeBank:
                        SetBank(changeBank);
                        break;

                    case AddEnglishEventArgs addEnglish:
                        AttachCertificate(addEnglish);
                        break;

                    case AddDegreeEventArgs addDegree:
                        AssignDegree(addDegree);
                        break;

                    case DeleteEmployeeEventArgs deleteEmployee:
                        RemoveEmployee(deleteEmployee);
                        break;

                    default:
                        throw new ArgumentException("Неизвестный запрос.");
                }
            }
            catch (ArgumentException exception)
            {
                OnErrorOccurred(exception.Message);
                return;
            }
            catch (InvalidOperationException exception)
            {
                OnErrorOccurred(exception.Message);
                return;
            }

            OnDataChanged();
        }

        private void CreateEmployee(AddEmployeeEventArgs e)
        {
            IBankService bank = FindBankService(e.BankName);
            Employee employee = _employeeFactory.CreateEmployee(e.Position, e.Name, e.BaseSalary, bank);

            _employees.Add(_id, employee);
            _id++;
        }

        private void SetSalary(ChangeSalaryEventArgs e)
        {
            Employee employee = FindEmployee(e.EmployeeId);
            employee.BaseSalary = e.BaseSalary;
        }

        private void SetBank(ChangeBankEventArgs e)
        {
            Employee employee = FindEmployee(e.EmployeeId);
            employee.BankService = FindBankService(e.BankName);
        }

        private void AttachCertificate(AddEnglishEventArgs e)
        {
            Employee employee = FindEmployee(e.EmployeeId);
            _employees[e.EmployeeId] = new IntermediateEnglishCertificate(employee, e.ExaminationTitle, e.YearOfCertificate);
        }

        private void AssignDegree(AddDegreeEventArgs e)
        {
            Employee employee = FindEmployee(e.EmployeeId);
            _employees[e.EmployeeId] = new AcademicDegree(employee, e.ScienceArea, e.DissertationTitle, e.Year);
        }

        private void RemoveEmployee(DeleteEmployeeEventArgs e)
        {
            if (!_employees.Remove(e.EmployeeId))
            {
                throw new InvalidOperationException("Сотрудник не найден.");
            }
        }

        private Employee FindEmployee(int id)
        {
            Employee employee;

            if (!_employees.TryGetValue(id, out employee))
            {
                throw new InvalidOperationException("Сотрудник не найден.");
            }

            return employee;
        }

        private IBankService FindBankService(string name)
        {
            IBankService bank;

            if (string.IsNullOrWhiteSpace(name) || !_bankServices.TryGetValue(name, out bank))
            {
                throw new ArgumentException("Выберите банк из списка.");
            }

            return bank;
        }

        private EmployeeDto CreateEmployeeDto(int id, Employee employee)
        {
            string position = employee.GetOriginalEmployee().GetInfo();

            return new EmployeeDto(id, employee.Name, position, employee.GetInfo(), employee.BaseSalary, employee.BankService.Name, employee.CalculateSalary());
        }

        private void OnDataChanged()
        {
            List<EmployeeDto> employees = new List<EmployeeDto>();

            foreach (KeyValuePair<int, Employee> pair in _employees)
            {
                employees.Add(CreateEmployeeDto(pair.Key, pair.Value));
            }

            DataChanged?.Invoke(this, new DataChangedEventArgs(employees));
        }

        private void OnErrorOccurred(string message)
        {
            ErrorOccurred?.Invoke(this, new ErrorOccurredEventArgs(message));
        }
    }
}
