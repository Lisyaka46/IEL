namespace LibraryIEL.CORE.Debug.Segments
{
    /// <summary>
    /// Инициализировать строковый сегмент отладки
    /// </summary>
    /// <param name="HandlerText">Заголовок сегмента</param>
    public class SegmentString(string HandlerText) : DebugSegment<string>(HandlerText)
    {
        /// <summary>
        /// Обновить значение в сегменте
        /// </summary>
        /// <param name="Value">Объект, который представляет значение</param>
        protected override void UpdateSegment(string Value)
        {
            VisualValue.Text = Value;
        }
    }
}
