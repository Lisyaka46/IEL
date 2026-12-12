using System.ComponentModel;

namespace LibraryIEL.CORE.Delegates
{
    /// <summary>
    /// Абстрактный класс управляемого событием объекта
    /// </summary>
    public abstract class IELEventArgs : HandledEventArgs
    {
        /// <summary>
        /// Очистка всех параметров экземпляра управления событием без создания нового объекта
        /// </summary>
        internal protected abstract void Clear();
    }
}
