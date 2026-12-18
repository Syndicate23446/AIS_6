using Shared.Dto;
using Shared.EventArgum;
using Shared.Interfaces;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace View
{
    public partial class MainForm : Form, IMainView
    {
        private bool _updatingTable;
        private int? _selectedEmployeeId;

        /// <summary>
        /// Передаёт данные для создания сотрудника.
        /// </summary>
        public event EventHandler<AddEmployeeEventArgs> AddEmployeeRequested;

        /// <summary>
        /// Передаёт запрос на изменение оклада.
        /// </summary>
        public event EventHandler<ChangeSalaryEventArgs> ChangeSalaryRequested;

        /// <summary>
        /// Передаёт запрос на смену банка.
        /// </summary>
        public event EventHandler<ChangeBankEventArgs> ChangeBankRequested;

        /// <summary>
        /// Передаёт сведения о сертификате по английскому языку.
        /// </summary>
        public event EventHandler<AddEnglishEventArgs> AddEnglishRequested;

        /// <summary>
        /// Передаёт сведения об учёной степени.
        /// </summary>
        public event EventHandler<AddDegreeEventArgs> AddDegreeRequested;

        /// <summary>
        /// Передаёт идентификатор сотрудника после подтверждения удаления.
        /// </summary>
        public event EventHandler<DeleteEmployeeEventArgs> DeleteEmployeeRequested;

        /// <summary>
        /// Создаёт элементы формы и задаёт допустимые годы получения характеристик.
        /// </summary>
        public MainForm()
        {
            InitializeComponent();
            employeesDataGridView.AutoGenerateColumns = false;

            int year = DateTime.Today.Year;
            certificateYearNumericUpDown.Maximum = year;
            degreeYearNumericUpDown.Maximum = year;
            ClearCertificate();
            ClearDegree();
            ShowSelection();
        }

        /// <summary>
        /// Заполняет список должностей на вкладке добавления.
        /// </summary>
        /// <param name="positions">Названия должностей из модели.</param>
        public void ShowPositions(IReadOnlyList<string> positions)
        {
            positionComboBox.Items.Clear();
            foreach (string position in positions)
            {
                positionComboBox.Items.Add(position);
            }
        }

        /// <summary>
        /// Заполняет оба списка банков, сохраняя независимый выбор в каждом.
        /// </summary>
        /// <param name="bankNames">Доступные банковские сервисы.</param>
        public void ShowBanks(IReadOnlyList<string> bankNames)
        {
            bankComboBox.Items.Clear();
            newBankComboBox.Items.Clear();

            foreach (string bankName in bankNames)
            {
                bankComboBox.Items.Add(bankName);
                newBankComboBox.Items.Add(bankName);
            }
        }

        /// <summary>
        /// Обновляет таблицу, восстанавливает выбор по ID и очищает сохранённые поля.
        /// </summary>
        /// <param name="employees">Снимок данных из события модели.</param>
        public void ShowEmployees(IReadOnlyList<EmployeeDto> employees)
        {
            int oldCount = employeesDataGridView.Rows.Count;
            int oldIndex = employeesDataGridView.CurrentRow?.Index ?? 0;

            _updatingTable = true;
            try
            {
                employeesDataGridView.DataSource = new List<EmployeeDto>(employees);

                if (employees.Count > 0)
                {
                    int index = FindRowIndex(employees, oldIndex);
                    employeesDataGridView.CurrentCell = employeesDataGridView.Rows[index].Cells[0];
                    employeesDataGridView.Rows[index].Selected = true;
                }
            }
            finally
            {
                _updatingTable = false;
            }

            employeesGroupBox.Text = "Сотрудники (" + employees.Count + ")";
            ShowSelection();

            if (employees.Count > oldCount)
            {
                nameTextBox.Clear();
                positionComboBox.SelectedIndex = -1;
                salaryNumericUpDown.Value = 0;
                bankComboBox.SelectedIndex = -1;
                nameTextBox.Focus();
            }
            else if (operationsTabControl.SelectedTab == englishTab)
            {
                ClearCertificate();
            }
            else if (operationsTabControl.SelectedTab == degreeTab)
            {
                ClearDegree();
            }
        }

        /// <summary>
        /// Показывает сообщение об ошибке, не сбрасывая поля ввода.
        /// </summary>
        /// <param name="message">Описание ошибки.</param>
        public void ShowError(string message)
        {
            MessageBox.Show(this, message, "Проверьте данные",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private int FindRowIndex(IReadOnlyList<EmployeeDto> employees, int oldIndex)
        {
            for (int i = 0; i < employees.Count; i++)
            {
                if (employees[i].Id == _selectedEmployeeId)
                {
                    return i;
                }
            }

            return Math.Min(oldIndex, employees.Count - 1);
        }

        private EmployeeDto GetSelectedEmployee()
        {
            DataGridViewRow row = employeesDataGridView.CurrentRow;
            return row?.DataBoundItem as EmployeeDto;
        }

        private void EmployeesDataGridView_CurrentCellChanged(object sender, EventArgs e)
        {
            if (!_updatingTable)
            {
                ShowSelection();
            }
        }

        private void ShowSelection()
        {
            EmployeeDto employee = GetSelectedEmployee();
            bool selected = employee != null;

            salaryTab.Enabled = selected;
            bankTab.Enabled = selected;
            englishTab.Enabled = selected;
            degreeTab.Enabled = selected;
            deleteEmployeeButton.Enabled = selected;

            if (_selectedEmployeeId != employee?.Id)
            {
                ClearCertificate();
                ClearDegree();
            }
            _selectedEmployeeId = employee?.Id;

            if (!selected)
            {
                operationsTabControl.SelectedTab = addTab;
                employeeInfoTextBox.Text = "Выберите сотрудника в таблице.";
                newSalaryNumericUpDown.Value = 0;
                newBankComboBox.SelectedIndex = -1;
                currentSalaryLabel.Text = "";
                currentBankLabel.Text = "";
                return;
            }

            employeeInfoTextBox.Text = employee.Name + Environment.NewLine + "\n" + employee.Info;
            newSalaryNumericUpDown.Value = (decimal)employee.BaseSalary;
            currentSalaryLabel.Text = employee.BaseSalary.ToString("N2") + " руб.";
            newBankComboBox.SelectedItem = employee.BankName;
            currentBankLabel.Text = employee.BankName;
        }

        private void OperationsTabControl_Selecting(object sender, TabControlCancelEventArgs e)
        {
            if (e.TabPage != addTab && !_selectedEmployeeId.HasValue)
            {
                e.Cancel = true;
            }
        }

        private void ClearCertificate()
        {
            certificateTitleTextBox.Clear();
            certificateYearNumericUpDown.Value = DateTime.Today.Year;
        }

        private void ClearDegree()
        {
            scienceAreaTextBox.Clear();
            dissertationTitleTextBox.Clear();
            degreeYearNumericUpDown.Value = DateTime.Today.Year;
        }

        private bool HasInput(Control field, string message)
        {
            if (!string.IsNullOrWhiteSpace(field.Text))
            {
                return true;
            }

            ShowError(message);
            field.Focus();
            return false;
        }

        private void AddEmployeeButton_Click(object sender, EventArgs e)
        {
            if (!HasInput(nameTextBox, "Введите ФИО сотрудника.") ||
                !HasInput(positionComboBox, "Выберите должность.") ||
                !HasInput(salaryNumericUpDown, "Введите оклад.") ||
                !HasInput(bankComboBox, "Выберите банк."))
            {
                return;
            }

            AddEmployeeEventArgs args = new AddEmployeeEventArgs(nameTextBox.Text,
                positionComboBox.Text, (double)salaryNumericUpDown.Value, bankComboBox.Text);
            AddEmployeeRequested?.Invoke(this, args);
        }

        private void ChangeSalaryButton_Click(object sender, EventArgs e)
        {
            EmployeeDto employee = GetSelectedEmployee();
            if (employee == null || !HasInput(newSalaryNumericUpDown, "Введите новый оклад."))
            {
                return;
            }

            ChangeSalaryEventArgs args = new ChangeSalaryEventArgs(
                employee.Id, (double)newSalaryNumericUpDown.Value);
            ChangeSalaryRequested?.Invoke(this, args);
        }

        private void ChangeBankButton_Click(object sender, EventArgs e)
        {
            EmployeeDto employee = GetSelectedEmployee();
            if (employee == null || !HasInput(newBankComboBox, "Выберите банк."))
            {
                return;
            }

            ChangeBankEventArgs args = new ChangeBankEventArgs(employee.Id, newBankComboBox.Text);
            ChangeBankRequested?.Invoke(this, args);
        }

        private void AddEnglishButton_Click(object sender, EventArgs e)
        {
            EmployeeDto employee = GetSelectedEmployee();
            if (employee == null ||
                !HasInput(certificateTitleTextBox, "Введите название сертификата.") ||
                !HasInput(certificateYearNumericUpDown, "Введите год получения сертификата."))
            {
                return;
            }

            AddEnglishEventArgs args = new AddEnglishEventArgs(employee.Id,
                certificateTitleTextBox.Text, (int)certificateYearNumericUpDown.Value);
            AddEnglishRequested?.Invoke(this, args);
        }

        private void AddDegreeButton_Click(object sender, EventArgs e)
        {
            EmployeeDto employee = GetSelectedEmployee();
            if (employee == null ||
                !HasInput(scienceAreaTextBox, "Введите область наук.") ||
                !HasInput(dissertationTitleTextBox, "Введите тему диссертации.") ||
                !HasInput(degreeYearNumericUpDown, "Введите год защиты."))
            {
                return;
            }

            AddDegreeEventArgs args = new AddDegreeEventArgs(employee.Id, scienceAreaTextBox.Text,
                dissertationTitleTextBox.Text, (int)degreeYearNumericUpDown.Value);
            AddDegreeRequested?.Invoke(this, args);
        }

        private void DeleteEmployeeButton_Click(object sender, EventArgs e)
        {
            EmployeeDto employee = GetSelectedEmployee();
            if (employee == null)
            {
                return;
            }

            string message = "Удалить сотрудника вместе со всеми характеристиками?" +
                Environment.NewLine + Environment.NewLine + employee.Name +
                " (" + employee.Position + ", № " + employee.Id + ")";

            DialogResult answer = MessageBox.Show(this, message, "Удаление сотрудника",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);

            if (answer == DialogResult.Yes)
            {
                DeleteEmployeeRequested?.Invoke(this, new DeleteEmployeeEventArgs(employee.Id));
            }
        }
    }
}
