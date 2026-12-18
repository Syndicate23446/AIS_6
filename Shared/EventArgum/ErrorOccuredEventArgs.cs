using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.EventArgum
{
    /// <summary>
    /// Передаёт описание ошибки при выполнении запроса.
    /// </summary>
    public sealed class ErrorOccurredEventArgs : EventArgs
    {
        /// <summary>
        /// Сообщение для пользователя.
        /// </summary>
        public string Message { get; }

        /// <summary>
        /// Сохраняет данные события.
        /// </summary>
        /// <param name="message">Сообщение для пользователя.</param>
        public ErrorOccurredEventArgs(string message)
        {
            Message = message;
        }
    }
}
