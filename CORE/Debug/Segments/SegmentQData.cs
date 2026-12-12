using LibraryIEL.CORE.Themes.Data;
using System.Windows.Media;

namespace LibraryIEL.CORE.Debug.Segments
{
    /// <summary>
    /// Класс сегмента отладки QData
    /// </summary>
    public class SegmentQData : DebugSegment<QData>
    {
        /// <summary>
        /// Инициализировать строковый сегмент отладки
        /// </summary>
        /// <param name="HandlerText">Заголовок сегмента</param>
        public SegmentQData(string HandlerText) : base(HandlerText)
        {
            VisualValue.Foreground = Brushes.DarkGoldenrod;
        }

        /// <summary>
        /// Обновить значение в сегменте
        /// </summary>
        /// <param name="Value">Объект, который представляет значение</param>
        protected override void UpdateSegment(QData Value)
        {
            VisualValue.Text = $"D:{Value.Default}\nS:{Value.Select}\nU:{Value.Used}\nN:{Value.NotEnabled}";
        }
    }
}
