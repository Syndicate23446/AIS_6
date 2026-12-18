using System;

namespace Shared.EventArgum
{
    /// <summary>
    /// Добавление учёной степени по запросу пользователя.
    /// </summary>
    public sealed class AddDegreeEventArgs : EventArgs
    {
        /// <summary>
        /// Идентификатор сотрудника.
        /// </summary>
        public int EmployeeId { get; }

        /// <summary>
        /// Область наук.
        /// </summary>
        public string ScienceArea { get; }

        /// <summary>
        /// Тема диссертации.
        /// </summary>
        public string DissertationTitle { get; }

        /// <summary>
        /// Год защиты диссертации.
        /// </summary>
        public int Year { get; }

        /// <summary>
        /// Сохраняет данные запроса.
        /// </summary>
        /// <param name="employeeId">Идентификатор сотрудника.</param>
        /// <param name="scienceArea">Область наук.</param>
        /// <param name="dissertationTitle">Тема диссертации.</param>
        /// <param name="year">Год защиты диссертации.</param>
        public AddDegreeEventArgs(int employeeId, string scienceArea, string dissertationTitle, int year)
        {
            EmployeeId = employeeId;
            ScienceArea = scienceArea;
            DissertationTitle = dissertationTitle;
            Year = year;
        }
    }
}
