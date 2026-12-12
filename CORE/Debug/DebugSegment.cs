using System.Drawing.Printing;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Markup;

namespace LibraryIEL.CORE.Debug
{
    /// <summary>
    /// Сегмент контейнера отладки
    /// </summary>
    public abstract class DebugSegment<T> : IDebugSegment
    {
        /// <summary>
        /// Текст заголовка отладочного сегмента
        /// </summary>
        public readonly string Handler;

        /// <summary>
        /// Визуальный объект сегмента
        /// </summary>
        private TextBlock Visual;

        /// <summary>
        /// Визуальный объект заголовка сегмента
        /// </summary>
        private Run VisualHandler;

        /// <summary>
        /// Визуальный объект значения сегмента
        /// </summary>
        protected Run VisualValue;

        /// <summary>
        /// Инициализировать сегмент отладки
        /// </summary>
        /// <param name="HandlerText">Заголовок сегмента</param>
        public DebugSegment(string HandlerText)
        {
            Visual = new()
            {
                Margin = new(10d, 0d, 0d, 0d)
            };
            Handler = HandlerText;
            VisualHandler = new Run($"{HandlerText}: ");
            VisualValue = new Run("----------");
            Visual.Inlines.Add(VisualHandler);
            Visual.Inlines.Add(VisualValue);
        }

        /// <summary>
        /// Добавить отладочный сегмент в визуальное дерево
        /// </summary>
        /// <param name="Parent">Элемент поддерживающий размещение дочерних элементов</param>
        internal void AddParent(Panel Parent)
        {
            Parent.Children.Add(Visual);
        }

        /// <summary>
        /// Убрать отладочный сегмент из визуального дерева
        /// </summary>
        /// <param name="Parent">Элемент поддерживающий размещение дочерних элементов</param>
        internal void RemoveParent(Panel Parent)
        {
            Parent.Children.Remove(Visual);
        }

        /// <summary>
        /// Обновить значение в сегменте
        /// </summary>
        /// <param name="Value">Объект, который представляет значение</param>
        protected abstract void UpdateSegment(T Value);

        /// <summary>
        /// Обновить сегмент без зависимости параметра
        /// </summary>
        public void UpdateSegment(object Value)
        {
            if (Value is T TypedValue)
                UpdateSegment(TypedValue);
            else VisualValue.Text = Value.ToString();
        }
    }

    /// <summary>
    /// Сегмент контейнера отладки
    /// </summary>
    public interface IDebugSegment
    {
        /// <summary>
        /// Обновить значение в сегменте
        /// </summary>
        public void UpdateSegment(object Value);
    }
}
