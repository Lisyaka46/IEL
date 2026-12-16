using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Threading;
using LibraryIEL.CORE.Themes.Palettes;
using LibraryIEL.Interfaces;
using System.ComponentModel;

namespace LibraryIEL.UserElementsControl.Base
{
    /// <summary>
    /// <b>БАЗОВЫЙ КЛАСС</b><br/>
    /// Контейнер IEL
    /// </summary>
    public class IELContainerBase : IELObjectBase, IIELObjectUsingMessage
    {
        #region Const
        /// <summary>
        /// Курсор наведения на элемент
        /// </summary>
        private static readonly Cursor CursorHand = new(StandardCursorType.Hand);

        /// <summary>
        /// Курсор отключённого состояния
        /// </summary>
        private static readonly Cursor CursorNo = new(StandardCursorType.No);
        #endregion

        #region UIElements
        /// <summary>
        /// Базовый объект в котором реализуется наследуемый элемент
        /// </summary>
        protected Border Base_BorderContainer { get; private set; }
        #endregion

        /// <summary>
        /// Состояние указывающее на вход курсора в границы визуального объекта
        /// </summary>
        protected bool IsEnter { get; private set; }

        #region Properties

        #region IntervalHover
        /// <summary>
        /// Таймер срабатывания задержки
        /// </summary>
        protected DispatcherTimer SourceTimer { get; private set; }

        /// <summary>
        /// Данные свойства <see cref="IntervalHover"/>
        /// </summary>
        public static readonly StyledProperty<TimeSpan> IntervalHoverProperty =
            AvaloniaProperty.Register<IELContainerBase, TimeSpan>(nameof(IntervalHover), defaultValue: TimeSpan.FromMilliseconds(1000d));

        /// <summary>
        /// Обработчик события изменения свойства <see cref="IntervalHover"/>
        /// </summary>
        private static void IntervalHoverHandler(IELContainerBase Element, AvaloniaPropertyChangedEventArgs Change)
        {
            TimeSpan NewValue = Change.GetNewValue<TimeSpan>();
            Element.SourceTimer.Interval = NewValue;
        }

        /// <summary>
        /// Время задержки перед срабатыванием события удержания мыши в кнопке
        /// <see cref="MouseHover"/>
        /// </summary>
        [Description("Временной промежуток, отвечающий за срабатывание события задержки курсора мыши на UI-объекте.\n" +
            $"Событие задержки курсора: {nameof(MouseHover)}")]
        [Category(Category_Management)]
        public TimeSpan IntervalHover
        {
            get => GetValue(IntervalHoverProperty);
            set => SetValue(IntervalHoverProperty, value);
        }

        /// <summary>
        /// Событие задержки курсора на элементе
        /// </summary>
        public event EventHandler? MouseHover;
        #endregion

        #region Content
        /// <summary>
        /// Данные свойства <see cref="Content"/>
        /// </summary>
        public static readonly StyledProperty<Control?> ContentProperty =
            AvaloniaProperty.Register<IELContainerBase, Control?>(nameof(Content));

        /// <summary>
        /// Обработчик события изменения свойства <see cref="Content"/>
        /// </summary>
        private static void ContentHandler(IELContainerBase Element, AvaloniaPropertyChangedEventArgs Change)
        {
            Control? NewValue = Change.GetNewValue<Control?>();
            Element.Base_BorderContainer.Child = NewValue;
        }

        /// <summary>
        /// Внутренний элемент объекта
        /// </summary>
        [Description("Контент элемента внутри границ барьера")]
        [Category(Category_Main)]
        public Control? Content
        {
            get => GetValue(ContentProperty);
            set => SetValue(ContentProperty, value);
        }
        #endregion

        #region CornerRadius
        /// <summary>
        /// Данные свойства <see cref="CornerRadius"/>
        /// </summary>
        public static readonly StyledProperty<CornerRadius> CornerRadiusProperty =
            AvaloniaProperty.Register<IELContainerBase, CornerRadius>(nameof(CornerRadius), new(0));

        /// <summary>
        /// Обработчик события изменения свойства <see cref="CornerRadius"/>
        /// </summary>
        private static void CornerRadiusHandler(IELContainerBase Element, AvaloniaPropertyChangedEventArgs Change)
        {
            CornerRadius NewValue = Change.GetNewValue<CornerRadius>();
            Element.Base_BorderContainer.CornerRadius = NewValue;
        }

        /// <summary>
        /// Скругление границ объекта
        /// </summary>
        [Description("Скругление границ главного контейнера элемента")]
        [Category(Category_Visual)]
        public CornerRadius CornerRadius
        {
            get => GetValue(CornerRadiusProperty);
            set => SetValue(CornerRadiusProperty, value);
        }
        #endregion

        #region BorderThickness
        /// <summary>
        /// Данные свойства <see cref="CornerRadius"/>
        /// </summary>
        public static readonly StyledProperty<Thickness> BorderThicknessProperty =
            AvaloniaProperty.Register<IELContainerBase, Thickness>(nameof(BorderThickness), new(0));

        /// <summary>
        /// Обработчик события изменения свойства <see cref="BorderThickness"/>
        /// </summary>
        private static void BorderThicknessHandler(IELContainerBase Element, AvaloniaPropertyChangedEventArgs Change)
        {
            Thickness NewValue = Change.GetNewValue<Thickness>();
            Element.Base_BorderContainer.BorderThickness = NewValue;
        }

        /// <summary>
        /// Толщина границ объекта
        /// </summary>
        [Description("Толщина границ главного контейнера элемента")]
        [Category(Category_Visual)]
        public Thickness BorderThickness
        {
            get => Base_BorderContainer.GetValue(Border.BorderThicknessProperty);
            set => Base_BorderContainer.SetValue(Border.BorderThicknessProperty, value);
        }
        #endregion

        #region Padding
        /// <summary>
        /// Данные свойства <see cref="Padding"/>
        /// </summary>
        public static readonly StyledProperty<Thickness> PaddingProperty =
            AvaloniaProperty.Register<IELContainerBase, Thickness>(nameof(Padding), new(0));

        /// <summary>
        /// Обработчик события изменения свойства <see cref="Padding"/>
        /// </summary>
        private static void PaddingHandler(IELContainerBase Element, AvaloniaPropertyChangedEventArgs Change)
        {
            Thickness NewValue = Change.GetNewValue<Thickness>();
            Element.Base_BorderContainer.Padding = NewValue;
        }

        /// <summary>
        /// Внутреннее смещение в объекте
        /// </summary>
        [Description("Смещение контента внутри границ элемента")]
        [Category(Category_Visual)]
        public Thickness Padding
        {
            get => GetValue(PaddingProperty);
            set => SetValue(PaddingProperty, value);
        }
        #endregion

        #region Message
        /// <summary>
        /// Данные свойства <see cref="Message"/>
        /// </summary>
        public static readonly StyledProperty<string> MessageProperty =
            AvaloniaProperty.Register<IELContainerBase, string>(nameof(Message), defaultValue: string.Empty);

        /// <summary>
        /// Сообщение для отображения сводки об объекте через объект <see cref="IELBlockMessage"/>
        /// </summary>
        [Description($"Сообщение, отображаемое с помощью \"{nameof(IELBlockMessage)}\"")]
        [Category(Category_Message)]
        public string Message
        {
            get => GetValue(MessageProperty);
            set => SetValue(MessageProperty, value);
        }
        #endregion

        #region IsEnabled
        /// <summary>
        /// Обработчик события изменения свойства IsEnabled
        /// </summary>
        private static void IsEnabledHandler(IELContainerBase Element, AvaloniaPropertyChangedEventArgs Change)
        {
            bool NewValue = Change.GetNewValue<bool>();
            Element.Base_BorderContainer.IsEnabled = NewValue;

            Element.SourceTimer.Stop();
            Element.Cursor = NewValue ? CursorHand : CursorNo;
            Element.SetActiveSpecrum(NewValue ? SpectrumColor.Default : SpectrumColor.NotEnabled);
        }
        #endregion

        #endregion
        
        /// <summary>
        /// Статический конструктор для переопределения свойств
        /// </summary>
        static IELContainerBase()
        {
            IntervalHoverProperty.Changed.AddClassHandler<IELContainerBase>(IntervalHoverHandler);
            ContentProperty.Changed.AddClassHandler<IELContainerBase>(ContentHandler);
            IsEnabledProperty.Changed.AddClassHandler<IELContainerBase>(IsEnabledHandler);
            PaddingProperty.Changed.AddClassHandler<IELContainerBase>(PaddingHandler);
            BorderThicknessProperty.Changed.AddClassHandler<IELContainerBase>(BorderThicknessHandler);
            CornerRadiusProperty.Changed.AddClassHandler<IELContainerBase>(CornerRadiusHandler);
        }

        /// <summary>
        /// Инициализировать базовый класс визуализации контейнера
        /// </summary>
        protected IELContainerBase() : base()
        {
            Focusable = true;
            Base_BorderContainer = new()
            {
                BorderThickness = new(2),
                Background = SourceBackground.SourceBrush,
                BorderBrush = SourceBorderBrush.SourceBrush,
                HorizontalAlignment = HorizontalAlignment.Stretch,
                VerticalAlignment = VerticalAlignment.Stretch,
                Focusable = false
            };
            SourceTimer = new()
            {
                Interval = IntervalHover,
            };
            SourceTimer.Tick += (sender, e) =>
            {
                MouseHover?.Invoke(this, e);
                SourceTimer.Stop();
            };

            PointerEntered += (sender, e) =>
            {
                if (IsEnabled)
                {
                    if (!IsFocused) SetActiveSpecrum(SpectrumColor.Select);
                    IsEnter = true;
                    SourceTimer.Start();
                }
            };

            PointerExited += (sender, e) =>
            {
                if (IsEnabled)
                {
                    if (!IsFocused) SetActiveSpecrum(SpectrumColor.Default);
                    IsEnter = false;
                    SourceTimer.Stop();
                }
            };
            SetValue(ContentControl.ContentProperty, Base_BorderContainer);
        }

        /// <summary>
        /// Узнать позицию и размер объекта
        /// </summary>
        /// <param name="RelativeTo">Относительно какого элемента расчитывается позиция</param>
        public Rect GetRectFrom(Visual RelativeTo) =>
            new(this.TranslatePoint(new Point(0, 0), RelativeTo) ?? new Point(0, 0), new Size(Width, Height));
    }
}
