namespace LibraryIEL.CORE.Delegates
{
    /// <summary>
    /// Класс управляемого событием объекта изменения текста
    /// </summary>
    public class IELTextChangedEventArgs : IELEventArgs
    {
        /// <summary>
        /// Входная строка
        /// </summary>
        public string InputText = string.Empty;

        /// <summary>
        /// Выходная строка
        /// </summary>
        public string OutputText = string.Empty;

        /// <summary>
        /// Очистить объект управления событием
        /// </summary>
        internal protected override void Clear()
        {
            InputText = string.Empty;
            OutputText = string.Empty;
            Handled = false;
        }
    }
}
