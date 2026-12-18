using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.EventArgum
{
    /// <summary>
    /// Добавление сертификата по английскому языку по запросу пользователя.
    /// </summary>
    public sealed class AddEnglishEventArgs : EventArgs
    {
        /// <summary>
        /// Идентификатор сотрудника.
        /// </summary>
        public int EmployeeId { get; }

        /// <summary>
        /// Название сертификата.
        /// </summary>
        public string ExaminationTitle { get; }

        /// <summary>
        /// Год выдачи сертификата.
        /// </summary>
        public int YearOfCertificate { get; }

        /// <summary>
        /// Сохраняет данные запроса.
        /// </summary>
        /// <param name="employeeId">Идентификатор сотрудника.</param>
        /// <param name="examinationTitle">Название сертификата.</param>
        /// <param name="yearOfCertificate">Год выдачи сертификата.</param>
        public AddEnglishEventArgs(int employeeId, string examinationTitle, int yearOfCertificate)
        {
            EmployeeId = employeeId;
            ExaminationTitle = examinationTitle;
            YearOfCertificate = yearOfCertificate;
        }
    }
}
