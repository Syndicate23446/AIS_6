using System;
using System.Collections.Generic;

namespace Shared.EventArgum
{
    /// <summary>
    /// Передаёт перечни должностей и банков при инициализации.
    /// </summary>
    public sealed class InitializedEventArgs : EventArgs
    {
        /// <summary>
        /// Доступные должности.
        /// </summary>
        public IReadOnlyList<string> Positions { get; }

        /// <summary>
        /// Доступные банки.
        /// </summary>
        public IReadOnlyList<string> BankNames { get; }

        /// <summary>
        /// Сохраняет данные события.
        /// </summary>
        /// <param name="positions">Доступные должности.</param>
        /// <param name="bankNames">Доступные банки.</param>
        public InitializedEventArgs(IEnumerable<string> positions, IEnumerable<string> bankNames)
        {
            Positions = new List<string>(positions).AsReadOnly();
            BankNames = new List<string>(bankNames).AsReadOnly();
        }
    }
}
