using System.Windows;
using System.Windows.Media;

namespace LibraryIEL.CORE.Debug.Segments
{
    /// <summary>
    /// Класс сегмента отладки BOOL
    /// </summary>
    public class SegmentBool : DebugSegment<bool>
    {
        /// <summary>
        /// Инициализировать строковый сегмент отладки
        /// </summary>
        /// <param name="HandlerText">Заголовок сегмента</param>
        public SegmentBool(string HandlerText) : base(HandlerText)
        {
            VisualValue.FontStyle = SystemFonts.MessageFontStyle;
        }

        /// <summary>
        /// Обновить значение в сегменте
        /// </summary>
        /// <param name="Value">Объект, который представляет значение</param>
        protected override void UpdateSegment(bool Value)
        {
            VisualValue.Foreground = Value ? Brushes.Green : Brushes.DarkRed;
            VisualValue.Text = Value ? "TRUE" : "FALSE";
        }
    }
}
