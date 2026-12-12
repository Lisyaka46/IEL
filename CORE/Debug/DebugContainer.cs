using System.Windows.Controls;
using System.Windows.Documents;

namespace LibraryIEL.CORE.Debug
{
    /// <summary>
    /// отображающий диагностические данные
    /// </summary>
    public class DebugContainer
    {
        /// <summary>
        /// Визуальный контейнер отладки параметров
        /// </summary>
        public readonly StackPanel Visual;

        /// <summary>
        /// Объект отображения заголовка отладочного контейнера
        /// </summary>
        private readonly TextBlock TitleElement;

        /// <summary>
        /// Заголовок отладочного контейнера
        /// </summary>
        internal string Title
        {
            get => TitleElement.Text;
            set => TitleElement.Text = value;
        }

        /// <summary>
        /// Массив всех сегментов
        /// </summary>
        private readonly Dictionary<string, IDebugSegment> BlockSegments = [];

        /// <summary>
        /// Узнать текущий сегмент по ключу
        /// </summary>
        /// <param name="Key">Ключ</param>
        public IDebugSegment this[string Key] => BlockSegments[Key];

        /// <summary>
        /// Инициализировать отладочный контейнер для отображения информации
        /// </summary>
        public DebugContainer()
        {
            Visual = new()
            {
                Orientation = Orientation.Vertical,
            };
            TitleElement = new()
            {
                FontSize = 16d,
            };
            Visual.Children.Add(TitleElement);
        }

        /// <summary>
        /// Создать новый сегмент текста
        /// </summary>
        internal void AddSegment<T>(DebugSegment<T> SourceSegment)
        {
            if (BlockSegments.ContainsKey(SourceSegment.Handler))
                throw new ArgumentException("Невозможно добавить сегмент, который уже существует");
            SourceSegment.AddParent(Visual);
            BlockSegments.Add(SourceSegment.Handler, SourceSegment);
        }

        ////
        //internal void UpdateLayout()
        //{
        //    foreach (KeyValuePair<string, IDebugSegment> SourceSegment in BlockSegments)
        //        SourceSegment.Value.UpdateSegment();
        //}

        /// <summary>
        /// Создать новый сегмент текста
        /// </summary>
        internal void DeleteSegment<T>(string Key)
        {
            if (!BlockSegments.TryGetValue(Key, out IDebugSegment? Value)) return;
            ((DebugSegment<T>)Value).RemoveParent(Visual);
            BlockSegments.Remove(Key);
        }
    }
}
