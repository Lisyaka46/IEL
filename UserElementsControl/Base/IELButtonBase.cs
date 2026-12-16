using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Documents;
using Avalonia.Controls.Shapes;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;
using LibraryIEL.CORE.Animation;
using LibraryIEL.CORE.Delegates;
using LibraryIEL.CORE.Enums;
using LibraryIEL.CORE.Themes.Palettes;
using System.ComponentModel;
using System.Threading.Channels;

namespace LibraryIEL.UserElementsControl.Base
{
    /// <summary>
    /// <b>БАЗОВЫЙ КЛАСС</b><br/>
    /// Кнопка IEL
    /// </summary>
    public class IELButtonBase : IELContainerBase
    {
        #region ConstDescriptions
        /// <summary>
        /// Коментарий к описанию устаревших событий
        /// </summary>
        private const string DescriptionCommentObsoleteEvent = "Событие является недопустимым для объекта.\n" +
            $"Используйте события {nameof(BasicActivate)} и {nameof(AdditionalActivate)}, а также свойства управления к ним";

        /// <summary>
        /// Комментарий к описанию активации кнопки с помощью клавиатуры, при фокусе на элементе
        /// </summary>
        private const string DescriptionCommentActivateElementFocusKeyboard =
            "При получении фокуса на элемент кнопки, подразумевается что её можно активировать с помощью:\n" +
            $"- {nameof(Key.Enter)}, основное событие кнопки {nameof(BasicActivate)} (Левая кнопка мыши)\n" +
            $"- {nameof(ActivateKey)}, дополнительное событие кнопки {nameof(AdditionalActivate)} (Правая кнопка мыши)";

        /// <summary>
        /// Комментарий к описанию направляющих
        /// </summary>
        private const string DescriptionCommentGuide =
            "Направляющие представляют собой индикаторы векторных линий, которые являются лишь визуальной состовляющей кнопки.\n" +
            $"Направляющие НЕ являются частью свойства {nameof(Content)}";

        /// <summary>
        /// Комментарий к описанию направляющих о изменении на обоих объектах
        /// </summary>
        private const string DescriptionCommentGuideChangeDouble =
            "Отражается сразу на обоих направляющих!\n" + DescriptionCommentGuide;
        #endregion

        /// <summary>
        /// Состояние принудительной установки отображения клавиши
        /// </summary>
        private bool IsVisibleSetConst = false;

        /// <summary>
        /// Состояние указывающее на совершённую обработку зажатия клавиши
        /// </summary>
        private bool IsKeyDown = false;

        #region UIElements
        /// <summary>
        /// Главный объект отображения содержимого кнопки
        /// </summary>
        private Viewbox Base_ViewBoxButton;

        /// <summary>
        /// Главный контейнер кнопки
        /// </summary>
        private Grid Base_HeadGridButton;

        /// <summary>
        /// Главный контейнер контента кнопки
        /// </summary>
        private Grid Base_HeadGridContentButton;

        /// <summary>
        /// Контейнер отображения клавиши
        /// </summary>
        private Border Base_BorderKeyVisible;

        /// <summary>
        /// Объект текста отображения названия клавиши
        /// </summary>
        private TextBlock Base_TextBlockKeyVisible;

        /// <summary>
        /// Объект контекста названия клавиши
        /// </summary>
        private Run Base_RunTextKey;

        #region LeftGuide < |=|
        /// <summary>
        /// Левый контейнер отображения направляющей
        /// </summary>
        private Border Base_LeftGuideContainer;

        /// <summary>
        /// Элемент левой направляющей
        /// </summary>
        private Grid Base_LeftGuideGrid;

        /// <summary>
        /// Элемент горизонтальной части левой направляющей -
        /// </summary>
        private Line Base_LeftGuideLine;

        /// <summary>
        /// Элемент изгибающей части левой направляющей <![CDATA[<]]>
        /// </summary>
        private Polyline Base_LeftGuidePolyLine;
        #endregion

        #region RightGuide |=| >
        /// <summary>
        /// Правый контейнер отображения направляющей
        /// </summary>
        private Border Base_RightGuideContainer;

        /// <summary>
        /// Элемент правой направляющей
        /// </summary>
        private Grid Base_RightGuideGrid;

        /// <summary>
        /// Элемент горизонтальной части правой направляющей -
        /// </summary>
        private Line Base_RightGuideLine;

        /// <summary>
        /// Элемент изгибающей части правой направляющей <![CDATA[>]]>
        /// </summary>
        private Polyline Base_RightGuidePolyLine;
        #endregion

        /// <summary>
        /// Главный объект отображения содержимого кнопки
        /// </summary>
        protected readonly ContentControl Base_ButtonContentContainer;
        #endregion

        #region Events
        /// <summary>
        /// Объект события базовой активации (левая кнопка мыши)
        /// </summary>
        [Description("Событие управляемая активацией основного события кнопки.\n" +
            "Активация кнопки зависит от состояний параметров:\n" +
            $"- С помощью клавиатуры {nameof(IsEnabledActivateKeyboard)}\n" +
            $"- С помощью мыши {nameof(IsEnabledActivateMouse)}")]
        public event EventHandler? BasicActivate;

        /// <summary>
        /// Объект события дополнительной активации (правая кнопка мыши)
        /// </summary>
        [Description("Событие управляемая активацией дополнительного события кнопки.\n" +
            "Активация кнопки зависит от состояний параметров:\n" +
            $"- С помощью клавиатуры {nameof(IsEnabledActivateKeyboard)}\n" +
            $"- С помощью мыши {nameof(IsEnabledActivateMouse)}")]
        public event EventHandler? AdditionalActivate;
        #endregion

        #region Properties

        #region IsEnabledActivateMouse
        /// <summary>
        /// Данные свойства <see cref="IsEnabledActivateMouse"/>
        /// </summary>
        public static readonly StyledProperty<bool> IsEnabledActivateMouseProperty =
            AvaloniaProperty.Register<IELButtonBase, bool>(nameof(IsEnabledActivateMouse), defaultValue: true);

        /// <summary>
        /// Состояние отвечающее за возможность активации кнопки с помощью мыши
        /// </summary>
        [Description("Состояние возможности активации кнопки с помощью мыши")]
        [Category(Category_Management)]
        public bool IsEnabledActivateMouse
        {
            get => GetValue(IsEnabledActivateMouseProperty);
            set => SetValue(IsEnabledActivateMouseProperty, value);
        }
        #endregion

        #region IsEnabledActivateKeyboard
        /// <summary>
        /// Данные свойства <see cref="IsEnabledActivateKeyboard"/>
        /// </summary>
        public static readonly StyledProperty<bool> IsEnabledActivateKeyboardProperty =
            AvaloniaProperty.Register<IELButtonBase, bool>(nameof(IsEnabledActivateKeyboard), defaultValue: false);

        /// <summary>
        /// Состояние отвечающее за возможность активации кнопки с помощью клавиатуры
        /// </summary>
        [Description("Состояние возможности активации кнопки с помощью клавиатуры.\n" +
            DescriptionCommentActivateElementFocusKeyboard)]
        [Category(Category_Management)]
        public bool IsEnabledActivateKeyboard
        {
            get => GetValue(IsEnabledActivateKeyboardProperty);
            set => SetValue(IsEnabledActivateKeyboardProperty, value);
        }
        #endregion

        #region IsMultiActivateKeyboard
        /// <summary>
        /// Данные свойства <see cref="IsMultiActivateKeyboard"/>
        /// </summary>
        public static readonly StyledProperty<bool> IsMultiActivateKeyboardProperty =
            AvaloniaProperty.Register<IELButtonBase, bool>(nameof(IsMultiActivateKeyboard), defaultValue: false);

        /// <summary>
        /// Состояние отвечающее за возможность множественной активации кнопки с помощью клавиатуры
        /// </summary>
        [Description("Состояние возможности множественной активации кнопки с помощью клавиатуры.\n" +
            DescriptionCommentActivateElementFocusKeyboard)]
        [Category(Category_Management)]
        public bool IsMultiActivateKeyboard
        {
            get => GetValue(IsMultiActivateKeyboardProperty);
            set => SetValue(IsMultiActivateKeyboardProperty, value);
        }
        #endregion

        #region MultiActivateKeyboardInterval

        #region SourceTimerMultiActivate
        /// <summary>
        /// Таймер срабатывания множественной активации кнопки с помощью клавиатуры
        /// </summary>
        protected DispatcherTimer SourceTimerMultiActivate { get; private set; }

        /// <summary>
        /// Таймер отсчёта начала множественной активации кнопки
        /// </summary>
        private readonly System.Timers.Timer SourceTimerMultiActivateHover;

        /// <summary>
        /// Состояние активации события клавиши
        /// </summary>
        private bool? ActivateBasicEvent;

        /// <summary>
        /// Обработчик события множественной активации кнопки с помощью клавиатуры
        /// </summary>
        private void SourceTimerMultiActivateHandler(object? sender, EventArgs e)
        {
            if (!IsEnabled || !IsMultiActivateKeyboard || !ActivateBasicEvent.HasValue) return;
            if (IsEnabledSettingQ)
                SourceBorderBrush.SetActiveSpecrum(SpectrumColor.Select, false);
            ActivateButton(ActivateBasicEvent.Value ? Key.Enter : ActivateKey);
            if (IsEnabledSettingQ)
                SourceBorderBrush.SetActiveSpecrum(SpectrumColor.Used, true);
        }
        #endregion

        /// <summary>
        /// Данные свойства <see cref="MultiActivateKeyboardInterval"/>
        /// </summary>
        public static readonly StyledProperty<TimeSpan> MultiActivateKeyboardIntervalProperty =
            AvaloniaProperty.Register<IELButtonBase, TimeSpan>(nameof(MultiActivateKeyboardInterval), defaultValue: TimeSpan.FromMilliseconds(100d));

        /// <summary>
        /// Обработчик события изменения свойства <see cref="MultiActivateKeyboardInterval"/>
        /// </summary>
        private static void MultiActivateKeyboardIntervalHandler(IELButtonBase Element, AvaloniaPropertyChangedEventArgs Change)
        {
            TimeSpan NewValue = Change.GetNewValue<TimeSpan>();
            Element.SourceTimerMultiActivate.Interval = NewValue;
        }

        /// <summary>
        /// Интервал множественной активации кнопки с помощью клавиатуры
        /// </summary>
        [Description("Интервал множественной активации кнопки с помощью клавиатуры.\n" +
            $"Множественная активация кнопки будет включена после того как пройдёт интервал для события {nameof(MouseHover)}.\n" +
            DescriptionCommentActivateElementFocusKeyboard)]
        [Category(Category_Management)]
        public TimeSpan MultiActivateKeyboardInterval
        {
            get => GetValue(MultiActivateKeyboardIntervalProperty);
            set => SetValue(MultiActivateKeyboardIntervalProperty, value);
        }
        #endregion

        #region IsVisibleActivateKey
        /// <summary>
        /// Данные свойства <see cref="IsVisibleActivateKey"/>
        /// </summary>
        public static readonly StyledProperty<bool> IsVisibleActivateKeyProperty =
            AvaloniaProperty.Register<IELButtonBase, bool>(nameof(IsVisibleActivateKey), defaultValue: false);

        /// <summary>
        /// Обработчик события изменения свойства <see cref="IsVisibleActivateKey"/>
        /// </summary>
        private static void IsVisibleActivateKeyHandler(IELButtonBase Element, AvaloniaPropertyChangedEventArgs Change)
        {
            bool NewValue = Change.GetNewValue<bool>();
            ManagerAnimation.AnimateTakingZeroTo(Element.Base_BorderKeyVisible, MarginProperty,
                NewValue ? new Thickness(0d) : new Thickness(-8d, 0d, 0d, 0d), TimeSpan.FromMilliseconds(300d));
            ManagerAnimation.AnimateTakingZeroTo(Element.Base_BorderKeyVisible, OpacityProperty,
                NewValue ? 1d : 0d, TimeSpan.FromMilliseconds(300d));
        }

        /// <summary>
        /// Состояние отображения клавиши активации кнопки
        /// </summary>
        [Description("Состояние отображения названия клавиши для клавиши активации кнопки")]
        [Category(Category_Main)]
        public bool IsVisibleActivateKey
        {
            get => GetValue(IsVisibleActivateKeyProperty);
            set => SetValue(IsVisibleActivateKeyProperty, value);
        }
        #endregion

        #region ActivateKeyFontSize
        /// <summary>
        /// Данные свойства <see cref="ActivateKeyFontSize"/>
        /// </summary>
        public static readonly StyledProperty<double> ActivateKeyFontSizeProperty =
            AvaloniaProperty.Register<IELButtonBase, double>(nameof(ActivateKeyFontSize), defaultValue: 8d);

        /// <summary>
        /// Обработчик события изменения свойства <see cref="ActivateKeyFontSize"/>
        /// </summary>
        private static void ActivateKeyFontSizeHandler(IELButtonBase Element, AvaloniaPropertyChangedEventArgs Change)
        {
            double NewValue = Change.GetNewValue<double>();
            Element.Base_TextBlockKeyVisible.FontSize = NewValue;
        }

        /// <summary>
        /// Размер текста названия кнопки отображения прикреплённой клавиши активации
        /// </summary>
        [Description("Размер названия клавиши прикреплённой для активации кнопки с помощью клавиатуры")]
        [Category(Category_Text)]
        public double ActivateKeyFontSize
        {
            get => GetValue(ActivateKeyFontSizeProperty);
            set => SetValue(ActivateKeyFontSizeProperty, value);
        }
        #endregion

        #region ActivateKey
        /// <summary>
        /// Данные свойства <see cref="ActivateKey"/>
        /// </summary>
        public static readonly StyledProperty<Key> ActivateKeyProperty =
            AvaloniaProperty.Register<IELButtonBase, Key>(nameof(ActivateKey), defaultValue: Key.None);

        /// <summary>
        /// Обработчик события изменения свойства <see cref="ActivateKey"/>
        /// </summary>
        private static void ActivateKeyHandler(IELButtonBase Element, AvaloniaPropertyChangedEventArgs Change)
        {
            Key NewValue = Change.GetNewValue<Key>();
            Element.Base_RunTextKey.Text = NewValue.ToString();
        }

        /// <summary>
        /// Прикреплённая клавиша для активации кнопки с помощью клавиатуры
        /// </summary>
        [Description("Прикреплённая клавиша для активации кнопки с помощью клавиатуры.\n" +
            $"Активация кнопки с помощью клавиатуры зависит от состояний параметров {nameof(IsEnabledActivateKeyboard)}")]
        [Category(Category_Management)]
        public Key ActivateKey
        {
            get => GetValue(ActivateKeyProperty);
            set => SetValue(ActivateKeyProperty, value);
        }
        #endregion

        #region Content
        /// <summary>
        /// Данные свойства <see cref="Content"/>
        /// </summary>
        public static readonly new StyledProperty<Control?> ContentProperty =
            AvaloniaProperty.Register<IELButtonBase, Control?>(nameof(Content));

        /// <summary>
        /// Обработчик события изменения свойства <see cref="Content"/>
        /// </summary>
        private static void ContentHandler(IELButtonBase Element, AvaloniaPropertyChangedEventArgs Change)
        {
            Control? NewValue = Change.GetNewValue<Control?>();
            Element.Base_ButtonContentContainer.Content = NewValue;
        }

        /// <summary>
        /// Внутренний элемент объекта
        /// </summary>
        [Description("Контент элемента кнопки")]
        [Category(Category_Main)]
        public new Control? Content
        {
            get => GetValue(ContentProperty);
            set => SetValue(ContentProperty, value);
        }
        #endregion

        #region PaddingButtonContent
        /// <summary>
        /// Данные свойства <see cref="PaddingButtonContent"/>
        /// </summary>
        public static readonly StyledProperty<Thickness> PaddingButtonContentProperty =
            AvaloniaProperty.Register<IELButtonBase, Thickness>(nameof(PaddingButtonContent), defaultValue: new Thickness(5d));

        /// <summary>
        /// Обработчик события изменения свойства <see cref="PaddingButtonContent"/>
        /// </summary>
        private static void PaddingButtonContentHandler(IELButtonBase Element, AvaloniaPropertyChangedEventArgs Change)
        {
            Thickness NewValue = Change.GetNewValue<Thickness>();
            Element.Base_ButtonContentContainer.Margin = NewValue;
        }

        /// <summary>
        /// Внутреннее смещение контента в кнопке
        /// </summary>
        [Description("Внутреннее смещение контента кнопки.")]
        [Category(Category_Visual)]
        public Thickness PaddingButtonContent
        {
            get => GetValue(PaddingButtonContentProperty);
            set => SetValue(PaddingButtonContentProperty, value);
        }
        #endregion

        #region GuidesCornerRadius
        /// <summary>
        /// Данные свойства <see cref="GuidesCornerRadius"/>
        /// </summary>
        public static readonly StyledProperty<CornerRadius> GuidesCornerRadiusProperty =
            AvaloniaProperty.Register<IELButtonBase, CornerRadius>(nameof(GuidesCornerRadius), defaultValue: new CornerRadius(0d));

        /// <summary>
        /// Обработчик события изменения свойства <see cref="GuidesCornerRadius"/>
        /// </summary>
        private static void GuidesCornerRadiusHandler(IELButtonBase Element, AvaloniaPropertyChangedEventArgs Change)
        {
            CornerRadius NewValue = Change.GetNewValue<CornerRadius>();
            Element.Base_LeftGuideContainer.CornerRadius = NewValue;
            Element.Base_RightGuideContainer.CornerRadius = NewValue;
        }

        /// <summary>
        /// Скругление границ объектов направляющих кнопки
        /// </summary>
        [Description("Скругление границ направляющих для кнопки.\n" + DescriptionCommentGuide)]
        [Category(Category_Visual)]
        public CornerRadius GuidesCornerRadius
        {
            get => GetValue(GuidesCornerRadiusProperty);
            set => SetValue(GuidesCornerRadiusProperty, value);
        }
        #endregion

        #region GuidesBorderThickness
        /// <summary>
        /// Данные свойства <see cref="GuidesBorderThickness"/>
        /// </summary>
        public static readonly StyledProperty<Thickness> GuidesBorderThicknessProperty =
            AvaloniaProperty.Register<IELButtonBase, Thickness>(nameof(GuidesBorderThickness), defaultValue: new Thickness(2));

        /// <summary>
        /// Обработчик события изменения свойства <see cref="GuidesBorderThickness"/>
        /// </summary>
        private static void GuidesBorderThicknessHandler(IELButtonBase Element, AvaloniaPropertyChangedEventArgs Change)
        {
            Thickness NewValue = Change.GetNewValue<Thickness>();
            Element.Base_LeftGuideContainer.BorderThickness = NewValue;
            Element.Base_RightGuideContainer.BorderThickness = NewValue;
        }

        /// <summary>
        /// Толщина границ направляющих кнопки
        /// </summary>
        [Description("Толщина границ направляющих для кнопки.\n" + DescriptionCommentGuide)]
        [Category(Category_Visual)]
        public Thickness GuidesBorderThickness
        {
            get => GetValue(GuidesBorderThicknessProperty);
            set => SetValue(GuidesBorderThicknessProperty, value);
        }
        #endregion

        #region GuidesMargin
        /// <summary>
        /// Данные свойства <see cref="GuidesMargin"/>
        /// </summary>
        public static readonly StyledProperty<Thickness> GuidesMarginProperty =
            AvaloniaProperty.Register<IELButtonBase, Thickness>(nameof(GuidesMargin), defaultValue: new Thickness(2));

        /// <summary>
        /// Обработчик события изменения свойства <see cref="GuidesMargin"/>
        /// </summary>
        private static void GuidesMarginHandler(IELButtonBase Element, AvaloniaPropertyChangedEventArgs Change)
        {
            Thickness NewValue = Change.GetNewValue<Thickness>();
            Element.Base_LeftGuideContainer.Margin = NewValue;
            Element.Base_RightGuideContainer.Margin =
                new Thickness(NewValue.Right, NewValue.Top, NewValue.Left, NewValue.Bottom);
        }

        /// <summary>
        /// Смещение направляющих в кнопке
        /// </summary>
        [Description("Смещение направляющих внутри кнопки.\n" +
            "Смещение присваивается для обоих направляющих сразу, отзеркаливая его для правой направляющей!\n" + 
            DescriptionCommentGuide)]
        [Category(Category_Visual)]
        public Thickness GuidesMargin
        {
            get => GetValue(GuidesMarginProperty);
            set => SetValue(GuidesMarginProperty, value);
        }
        #endregion

        #region GuidesPadding
        /// <summary>
        /// Данные свойства <see cref="GuidesPadding"/>
        /// </summary>
        public static readonly StyledProperty<Thickness> GuidesPaddingProperty =
            AvaloniaProperty.Register<IELButtonBase, Thickness>(nameof(GuidesPadding), defaultValue: new Thickness(2));

        /// <summary>
        /// Обработчик события изменения свойства <see cref="GuidesPadding"/>
        /// </summary>
        private static void GuidesPaddingHandler(IELButtonBase Element, AvaloniaPropertyChangedEventArgs Change)
        {
            Thickness NewValue = Change.GetNewValue<Thickness>();
            Element.Base_LeftGuideContainer.Padding = NewValue;
            Element.Base_RightGuideContainer.Padding =
                new Thickness(NewValue.Right, NewValue.Top, NewValue.Left, NewValue.Bottom);
        }

        /// <summary>
        /// Внутреннее смещение направляющих в кнопке
        /// </summary>
        [Description("Внутреннее смещение направляющих внутри собственного контейнера.\n" +
            "Смещение присваивается для обоих направляющих сразу, отзеркаливая его для правой направляющей!\n" +
            DescriptionCommentGuide)]
        [Category(Category_Visual)]
        public Thickness GuidesPadding
        {
            get => GetValue(GuidesPaddingProperty);
            set => SetValue(GuidesPaddingProperty, value);
        }
        #endregion

        #region GuidesStrokeThickness
        /// <summary>
        /// Данные свойства <see cref="GuidesStrokeThickness"/>
        /// </summary>
        public static readonly StyledProperty<double> GuidesStrokeThicknessProperty =
            AvaloniaProperty.Register<IELButtonBase, double>(nameof(GuidesStrokeThickness), defaultValue: 2d);

        /// <summary>
        /// Обработчик события изменения свойства <see cref="GuidesStrokeThickness"/>
        /// </summary>
        private static void GuidesStrokeThicknessHandler(IELButtonBase Element, AvaloniaPropertyChangedEventArgs Change)
        {
            double NewValue = Change.GetNewValue<double>();
            Element.Base_LeftGuideLine.StrokeThickness = NewValue;
            Element.Base_LeftGuidePolyLine.StrokeThickness = NewValue;

            Element.Base_RightGuideLine.StrokeThickness = NewValue;
            Element.Base_RightGuidePolyLine.StrokeThickness = NewValue;
        }

        /// <summary>
        /// Толщина границ направляющих в кнопке
        /// </summary>
        [Description("Толщина границ направляющих внутри собственного контейнера.\n" + DescriptionCommentGuide)]
        [Category(Category_Visual)]
        public double GuidesStrokeThickness
        {
            get => GetValue(GuidesStrokeThicknessProperty);
            set => SetValue(GuidesStrokeThicknessProperty, value);
        }
        #endregion

        #region GuidesOffsetMainLine
        /// <summary>
        /// Данные свойства <see cref="GuidesOffsetMainLine"/>
        /// </summary>
        public static readonly StyledProperty<double> GuidesOffsetMainLineProperty =
            AvaloniaProperty.Register<IELButtonBase, double>(nameof(GuidesOffsetMainLine), defaultValue: 3d);

        /// <summary>
        /// Обработчик события изменения свойства <see cref="GuidesOffsetMainLine"/>
        /// </summary>
        private static void GuidesOffsetMainLineHandler(IELButtonBase Element, AvaloniaPropertyChangedEventArgs Change)
        {
            double NewValue = Change.GetNewValue<double>();
            if (NewValue < 0d) throw new InvalidOperationException("Невозможно присвоить значение ниже нуля.");
            Element.UpdateGuideVisual();
        }

        /// <summary>
        /// Смещение размера главной линии относительно пересечения лепестков у направляющих
        /// </summary>
        [Description("Смещение размера главной линии относительно пересечения лепестков у направляющих внутри собственного контейнера.\n" +
            DescriptionCommentGuideChangeDouble)]
        [Category(Category_Visual)]
        public double GuidesOffsetMainLine
        {
            get => GetValue(GuidesOffsetMainLineProperty);
            set => SetValue(GuidesOffsetMainLineProperty, value);
        }
        #endregion

        #region GuidesOffsetPetalLines
        /// <summary>
        /// Данные свойства <see cref="GuidesOffsetPetalLines"/>
        /// </summary>
        public static readonly StyledProperty<double> GuidesOffsetPetalLinesProperty =
            AvaloniaProperty.Register<IELButtonBase, double>(nameof(GuidesOffsetPetalLines), defaultValue: 4d);

        /// <summary>
        /// Обработчик события изменения свойства <see cref="GuidesOffsetPetalLines"/>
        /// </summary>
        private static void GuidesOffsetPetalLinesHandler(IELButtonBase Element, AvaloniaPropertyChangedEventArgs Change)
        {
            double NewValue = Change.GetNewValue<double>();
            if (NewValue < 0d) throw new InvalidOperationException("Невозможно присвоить значение ниже нуля.");
            Element.UpdateGuideVisual();
        }

        /// <summary>
        /// Смещение пересечения лепестков линий направляющих
        /// </summary>
        [Description("Смещение пересечения лепестков линий направляющих внутри собственного контейнера.\n" +
            DescriptionCommentGuideChangeDouble)]
        [Category(Category_Visual)]
        public double GuidesOffsetPetalLines
        {
            get => GetValue(GuidesOffsetPetalLinesProperty);
            set => SetValue(GuidesOffsetPetalLinesProperty, value);
        }
        #endregion

        #region GuidesDistanceBetweenPetalLines
        /// <summary>
        /// Данные свойства <see cref="GuidesDistanceBetweenPetalLines"/>
        /// </summary>
        public static readonly StyledProperty<double> GuidesDistanceBetweenPetalLinesProperty =
            AvaloniaProperty.Register<IELButtonBase, double>(nameof(GuidesDistanceBetweenPetalLines), defaultValue: 8d);

        /// <summary>
        /// Обработчик события изменения свойства <see cref="GuidesDistanceBetweenPetalLines"/>
        /// </summary>
        private static void GuidesDistanceBetweenPetalLinesHandler(IELButtonBase Element, AvaloniaPropertyChangedEventArgs Change)
        {
            double NewValue = Change.GetNewValue<double>();
            if (NewValue < 0d) throw new InvalidOperationException("Невозможно присвоить значение ниже нуля.");
            Element.UpdateGuideVisual();
        }

        /// <summary>
        /// Расстояние между леместками у направляющих
        /// </summary>
        [Description("Расстояние между леместками у направляющих, внутри собственного контейнера.\n" +
            DescriptionCommentGuideChangeDouble)]
        [Category(Category_Visual)]
        public double GuidesDistanceBetweenPetalLines
        {
            get => GetValue(GuidesDistanceBetweenPetalLinesProperty);
            set => SetValue(GuidesDistanceBetweenPetalLinesProperty, value);
        }
        #endregion

        #region GuideVisual
        /// <summary>
        /// Данные свойства <see cref="GuideVisual"/>
        /// </summary>
        public static readonly StyledProperty<EnumVisualGuide> GuideVisualProperty =
            AvaloniaProperty.Register<IELButtonBase, EnumVisualGuide>(nameof(GuideVisual), defaultValue: EnumVisualGuide.Default);

        /// <summary>
        /// Обработчик события изменения свойства <see cref="GuideVisual"/>
        /// </summary>
        private static void GuideVisualHandler(IELButtonBase Element, AvaloniaPropertyChangedEventArgs Change)
        {
            EnumVisualGuide NewValue = Change.GetNewValue<EnumVisualGuide>();
            Element.Base_HeadGridContentButton.ColumnDefinitions[0].Width =
                new(0d, NewValue is EnumVisualGuide.LeftArrow or EnumVisualGuide.DuoArrow ?
                    GridUnitType.Auto : GridUnitType.Pixel);
            Element.Base_HeadGridContentButton.ColumnDefinitions[2].Width = new(0d,
                NewValue is EnumVisualGuide.RightArrow or EnumVisualGuide.DuoArrow ?
                GridUnitType.Auto : GridUnitType.Pixel);
            Element.VisualGuideChanged?.Invoke(Element, NewValue);
        }

        /// <summary>
        /// Состояние отображения направляющих кнопки
        /// </summary>
        [Description("Состояние отображения направляющих в элементе кнопки.\n" + DescriptionCommentGuide)]
        [Category(Category_Visual)]
        public EnumVisualGuide GuideVisual
        {
            get => GetValue(GuideVisualProperty);
            set => SetValue(GuideVisualProperty, value);
        }

        /// <summary>
        /// Событие изменения состояния отображения направляющих кнопки
        /// </summary>
        [Description("Событие изменение визуализации направляющих.\n" + DescriptionCommentGuide)]
        protected event EventHandler<EnumVisualGuide>? VisualGuideChanged;
        #endregion

        #region BorderThickness
        /// <summary>
        /// Расширенный обработчик события изменения свойства <see cref="IELContainerBase.BorderThickness"/>
        /// </summary>
        private static void BorderThicknessHandler(IELButtonBase Element, AvaloniaPropertyChangedEventArgs Change)
        {
            Thickness NewValue = Change.GetNewValue<Thickness>();
            Element.Base_BorderKeyVisible.BorderThickness = new(0d, NewValue.Top, NewValue.Right, 0d);
        }
        #endregion

        #region CornerRadius
        /// <summary>
        /// Расширенный обработчик события изменения свойства <see cref="IELContainerBase.CornerRadius"/>
        /// </summary>
        private static void CornerRadiusHandler(IELButtonBase Element, AvaloniaPropertyChangedEventArgs Change)
        {
            CornerRadius NewValue = Change.GetNewValue<CornerRadius>();
            Element.Base_BorderKeyVisible.CornerRadius = new(0d, NewValue.TopRight, 0d, NewValue.BottomRight);
        }
        #endregion

        #region IntervalHover
        /// <summary>
        /// Расширенный обработчик события изменения свойства <see cref="IELContainerBase.IntervalHover"/>
        /// </summary>
        private static void IntervalHoverHandler(IELButtonBase Element, AvaloniaPropertyChangedEventArgs Change)
        {
            TimeSpan NewValue = Change.GetNewValue<TimeSpan>();
            Element.SourceTimerMultiActivateHover.Interval = NewValue.TotalMilliseconds;
        }
        #endregion

        #region ContextMenu TODO: (контектное меню для IELPanelAction)
        ///// <summary>
        ///// Данные конкретного свойства
        ///// </summary>
        //public static readonly new DependencyProperty ContextMenuProperty =
        //    DependencyProperty.Register("ContextMenu", typeof(StackPanel), typeof(IELButtonBase),
        //        new());

        ///// <summary>
        ///// Отображаемый объект контекстного меню
        ///// </summary>
        //public new StackPanel? ContextMenu
        //{
        //    get => (StackPanel?)GetValue(ContextMenuProperty);
        //    set => SetValue(ContextMenuProperty, value);
        //}

        ///// <summary>
        ///// Объект события активации контекстного меню
        ///// </summary>
        //public new event EventHandler<StackPanel>? ContextMenuOpening;

        ///// <summary>
        ///// Объект события активации закрытия контекстного меню
        ///// </summary>
        //public new event EventHandler<StackPanel>? ContextMenuClosing;
        #endregion

        #endregion

        /// <summary>
        /// Статический конструктор для динамического связывания параметров
        /// </summary>
        static IELButtonBase()
        {
            MultiActivateKeyboardIntervalProperty.Changed.AddClassHandler<IELButtonBase>(MultiActivateKeyboardIntervalHandler);
            IsVisibleActivateKeyProperty.Changed.AddClassHandler<IELButtonBase>(IsVisibleActivateKeyHandler);
            ActivateKeyFontSizeProperty.Changed.AddClassHandler<IELButtonBase>(ActivateKeyFontSizeHandler);
            ActivateKeyProperty.Changed.AddClassHandler<IELButtonBase>(ActivateKeyHandler);
            ContentProperty.Changed.AddClassHandler<IELButtonBase>(ContentHandler);
            PaddingButtonContentProperty.Changed.AddClassHandler<IELButtonBase>(PaddingButtonContentHandler);
            GuidesCornerRadiusProperty.Changed.AddClassHandler<IELButtonBase>(GuidesCornerRadiusHandler);
            GuidesBorderThicknessProperty.Changed.AddClassHandler<IELButtonBase>(GuidesBorderThicknessHandler);
            GuidesMarginProperty.Changed.AddClassHandler<IELButtonBase>(GuidesMarginHandler);
            GuidesPaddingProperty.Changed.AddClassHandler<IELButtonBase>(GuidesPaddingHandler);
            GuidesStrokeThicknessProperty.Changed.AddClassHandler<IELButtonBase>(GuidesStrokeThicknessHandler);
            GuidesOffsetMainLineProperty.Changed.AddClassHandler<IELButtonBase>(GuidesOffsetMainLineHandler);
            GuidesOffsetPetalLinesProperty.Changed.AddClassHandler<IELButtonBase>(GuidesOffsetPetalLinesHandler);
            GuidesDistanceBetweenPetalLinesProperty.Changed.AddClassHandler<IELButtonBase>(GuidesDistanceBetweenPetalLinesHandler);
            GuideVisualProperty.Changed.AddClassHandler<IELButtonBase>(GuideVisualHandler);

            CornerRadiusProperty.Changed.AddClassHandler<IELButtonBase>(BorderThicknessHandler);
            CornerRadiusProperty.Changed.AddClassHandler<IELButtonBase>(CornerRadiusHandler);
            IntervalHoverProperty.Changed.AddClassHandler<IELButtonBase>(IntervalHoverHandler);
        }

        /// <summary>
        /// Инициализация базового класса визуализации кнопки IEL
        /// </summary>
        protected IELButtonBase() : base()
        {
            SourceTimerMultiActivate = new()
            {
                IsEnabled = false,
                Interval = MultiActivateKeyboardInterval,
            };
            SourceTimerMultiActivateHover = new()
            {
                Interval = IntervalHover.TotalMilliseconds,
                AutoReset = false
            };
            SourceTimerMultiActivateHover.Elapsed += (sender, e) =>
            {
                Dispatcher.Invoke(SourceTimerMultiActivate.Start);
            };

            SourceTimerMultiActivate.Tick += SourceTimerMultiActivateHandler;

            Base_ViewBoxButton = new()
            {
                Stretch = Stretch.Uniform,
                StretchDirection = StretchDirection.DownOnly,
                Focusable = false,
            };

            Base_HeadGridButton = new()
            {
                HorizontalAlignment = HorizontalAlignment.Stretch,
                VerticalAlignment = VerticalAlignment.Stretch,
                Focusable = false,
            };

            #region KeyBorderIndicator
            Base_RunTextKey = new(string.Empty);

            Base_TextBlockKeyVisible = new()
            {
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
                Foreground = SourceForeground.SourceBrush,
                Padding = new(2d),
                FontSize = ActivateKeyFontSize,
                Focusable = false,
                Inlines = [],
            };
            Base_TextBlockKeyVisible.Inlines.Add(Base_RunTextKey);

            Base_BorderKeyVisible = new()
            {
                HorizontalAlignment = HorizontalAlignment.Left,
                VerticalAlignment = VerticalAlignment.Bottom,
                BorderBrush = SourceBorderBrush.SourceBrush,
                Background = SourceBackground.SourceBrush,
                Margin = new(-8d, 0d, 0d, 0d),
                BorderThickness = new(0d, BorderThickness.Top, BorderThickness.Right, 0d),
                CornerRadius = new(0d, CornerRadius.TopRight, 0d, CornerRadius.BottomRight),
                Child = Base_TextBlockKeyVisible,
                Opacity = 0d,
                Focusable = false,
            };
            Base_BorderKeyVisible.SetValue(Panel.ZIndexProperty, 1);
            Base_HeadGridButton.Children.Add(Base_BorderKeyVisible);
            #endregion

            Base_HeadGridContentButton = new()
            {
                HorizontalAlignment = HorizontalAlignment.Stretch,
                VerticalAlignment = VerticalAlignment.Stretch,
                Focusable = false,
            };
            Base_ViewBoxButton.Child = Base_HeadGridButton;
            Base_HeadGridButton.Children.Add(Base_HeadGridContentButton);

            #region LeftGuide < |=|
            Base_LeftGuideContainer = new()
            {
                Margin = GuidesMargin,
                Padding = GuidesPadding,
                CornerRadius = GuidesCornerRadius,
                BorderThickness = GuidesBorderThickness,
                HorizontalAlignment = HorizontalAlignment.Stretch,
                VerticalAlignment = VerticalAlignment.Center,
                BorderBrush = SourceBorderBrush.SourceBrush,
                Focusable = false,
            };
            Base_LeftGuideGrid = new()
            {
                Margin = new(0d),
                HorizontalAlignment = HorizontalAlignment.Stretch,
                VerticalAlignment = VerticalAlignment.Stretch,
                Focusable = false,

            };

            #region <-
            Base_LeftGuideLine = new()
            {
                Margin = new(0d),
                StartPoint = new(0d, 0d),
                EndPoint = new(0d, 0d),
                StrokeThickness = GuidesStrokeThickness,
                HorizontalAlignment = HorizontalAlignment.Right,
                VerticalAlignment = VerticalAlignment.Center,
                Stretch = Stretch.None,
                Stroke = SourceBorderBrush.SourceBrush,
                StrokeLineCap = PenLineCap.Round,
                Focusable = false,
            };
            Base_LeftGuidePolyLine = new()
            {
                Margin = new(0d),
                StrokeThickness = GuidesStrokeThickness,
                HorizontalAlignment = HorizontalAlignment.Left,
                VerticalAlignment = VerticalAlignment.Center,
                Stretch = Stretch.None,
                Stroke = SourceBorderBrush.SourceBrush,
                StrokeLineCap = PenLineCap.Round,
                Focusable = false,
            };
            #endregion

            #endregion

            #region RightGuide |=| >
            Base_RightGuideContainer = new()
            {
                Margin = new(GuidesMargin.Right, GuidesMargin.Top, GuidesMargin.Left, GuidesMargin.Bottom),
                Padding = new(GuidesPadding.Right, GuidesPadding.Top, GuidesPadding.Left, GuidesPadding.Bottom),
                CornerRadius = GuidesCornerRadius,
                BorderThickness = GuidesBorderThickness,
                HorizontalAlignment = HorizontalAlignment.Stretch,
                VerticalAlignment = VerticalAlignment.Center,
                BorderBrush = SourceBorderBrush.SourceBrush,
                ClipToBounds = true,
                Focusable = false,
            };
            Base_RightGuideGrid = new()
            {
                Margin = new(0d),
                HorizontalAlignment = HorizontalAlignment.Stretch,
                VerticalAlignment = VerticalAlignment.Stretch,
                Focusable = false,
            };

            #region ->
            Base_RightGuideLine = new()
            {
                Margin = new(0d),
                StartPoint = new(0d, 0d),
                EndPoint = new(0d, 0d),
                StrokeThickness = GuidesStrokeThickness,
                HorizontalAlignment = HorizontalAlignment.Left,
                VerticalAlignment = VerticalAlignment.Center,
                Stretch = Stretch.None,
                Stroke = SourceBorderBrush.SourceBrush,
                StrokeLineCap = PenLineCap.Round,
                Focusable = false,
            };
            Base_RightGuidePolyLine = new()
            {
                Margin = new(3.5d, 0d, 0d, 0d),
                StrokeThickness = GuidesStrokeThickness,
                HorizontalAlignment = HorizontalAlignment.Right,
                VerticalAlignment = VerticalAlignment.Center,
                Stretch = Stretch.None,
                Stroke = SourceBorderBrush.SourceBrush,
                StrokeLineCap = PenLineCap.Round,
                Focusable = false,
            };
            #endregion

            #endregion

            Base_ButtonContentContainer = new()
            {
                Margin = PaddingButtonContent,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
                Focusable = false,
            };

            Base_HeadGridContentButton.ColumnDefinitions.Add(new() { Width = new(0d, GridUnitType.Pixel) });
            Base_HeadGridContentButton.ColumnDefinitions.Add(new() { Width = new(1d, GridUnitType.Star) });
            Base_HeadGridContentButton.ColumnDefinitions.Add(new() { Width = new(0d, GridUnitType.Pixel) });

            #region LeftGuide < |=|
            Base_LeftGuideContainer.Child = Base_LeftGuideGrid;

            #region <-
            Base_LeftGuideGrid.Children.Add(Base_LeftGuideLine);

            Base_LeftGuidePolyLine.Points.Add(new(0d, 0d));
            Base_LeftGuidePolyLine.Points.Add(new(0d, 0d));
            Base_LeftGuidePolyLine.Points.Add(new(0d, 0d));
            Base_LeftGuideGrid.Children.Add(Base_LeftGuidePolyLine);
            #endregion

            Grid.SetColumn(Base_LeftGuideContainer, 0);
            Base_HeadGridContentButton.Children.Add(Base_LeftGuideContainer);
            #endregion

            #region RightGuide |=| >
            Base_RightGuideContainer.Child = Base_RightGuideGrid;

            #region ->
            Base_RightGuideGrid.Children.Add(Base_RightGuideLine);

            Base_RightGuidePolyLine.Points.Add(new(0d, 0d));
            Base_RightGuidePolyLine.Points.Add(new(0d, 0d));
            Base_RightGuidePolyLine.Points.Add(new(0d, 0d));
            Base_RightGuideGrid.Children.Add(Base_RightGuidePolyLine);
            #endregion

            Grid.SetColumn(Base_RightGuideContainer, 2);
            Base_HeadGridContentButton.Children.Add(Base_RightGuideContainer);
            #endregion

            Grid.SetColumn(Base_ButtonContentContainer, 1);
            Base_HeadGridContentButton.Children.Add(Base_ButtonContentContainer);

            #region MouseActivate
            PointerPressed += (sender, e) =>
            {
                if (IsMultiActivateKeyboard && (SourceTimerMultiActivateHover.Enabled || SourceTimerMultiActivate.IsEnabled))
                {
                    SourceTimerMultiActivateHover.Stop();
                    SourceTimerMultiActivate.Stop();
                }
                PointerPoint SourcePoint = e.GetCurrentPoint(this);
                if (IsEnabled && IsEnabledActivateMouse &&
                (BasicActivate != null || AdditionalActivate != null) &&
                (SourcePoint.Properties.IsLeftButtonPressed || SourcePoint.Properties.IsRightButtonPressed))
                {
                    SetActiveSpecrum(SpectrumColor.Used);
                    SourceTimer.Stop();
                    _ = IsFocused;
                }
            };

            PointerReleased += (sender, e) =>
            {
                if (!IsEnabled) return;
                else if (e.InitialPressMouseButton is MouseButton.Left && BasicActivate != null && IsEnabledActivateMouse)
                {
                    SetActiveSpecrum(SpectrumColor.Select);
                    BasicActivate.Invoke(this, e);
                }
                else if (e.InitialPressMouseButton is MouseButton.Right && AdditionalActivate != null && IsEnabledActivateMouse)
                {
                    SetActiveSpecrum(SpectrumColor.Select);
                    AdditionalActivate.Invoke(this, e);
                }
            };
            #endregion

            #region KeyActivate
            AddHandler(InputElement.KeyDownEvent, OnKeyDown, Avalonia.Interactivity.RoutingStrategies.Tunnel);
            AddHandler(InputElement.KeyUpEvent, OnKeyUp, Avalonia.Interactivity.RoutingStrategies.Tunnel);
            #endregion

            GotFocus += (sender, e) =>
            {
                IsVisibleSetConst = IsVisibleActivateKey || ActivateKey == Key.None;
                if (!IsVisibleSetConst)
                    IsVisibleActivateKey = true;
                if (!IsEnter) SetActiveSpecrum(SpectrumColor.Select);
            };

            LostFocus += (sender, e) =>
            {
                if (!IsVisibleSetConst)
                    IsVisibleActivateKey = false;
                if (!IsEnter) SetActiveSpecrum(SpectrumColor.Default);
            };

            Base_BorderContainer.ClipToBounds = true;
            base.SetValue(IELContainerBase.ContentProperty, Base_ViewBoxButton);
            UpdateGuideVisual();
        }

        #region Events
        /// <summary>
        /// Переопределённое исполнение события
        /// </summary>
        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (IsKeyDown || (e.Key != Key.Enter && e.Key != ActivateKey)) return;
            else if (IsEnabled && IsEnabledActivateKeyboard &&
            ((BasicActivate != null && e.Key == Key.Enter) ||
            (AdditionalActivate != null && e.Key == ActivateKey)))
            {
                ActivateBasicEvent = e.Key == Key.Enter;
                SetActiveSpecrum(SpectrumColor.Used);
                SourceTimer.Stop();
                if (IsMultiActivateKeyboard)
                {
                    ActivateButton(e.Key);
                    SourceTimerMultiActivateHover.Start();
                }
            }
            IsKeyDown = true;
            base.OnKeyDown(e);
        }

        /// <summary>
        /// Переопределённое исполнение события
        /// </summary>
        protected override void OnKeyUp(KeyEventArgs e)
        {
            if (IsEnabled && IsEnabledActivateKeyboard && (e.Key == ActivateKey || e.Key == Key.Enter))
            {
                ActivateBasicEvent = null;
                SetActiveSpecrum(SpectrumColor.Select);
                if (IsMultiActivateKeyboard)
                {
                    SourceTimerMultiActivateHover.Stop();
                    SourceTimerMultiActivate.Stop();
                }
                else ActivateButton(e.Key);
            }
            IsKeyDown = false;
            base.OnKeyDown(e);
        }
        #endregion

        /// <summary>
        /// Активировать кнопку с помощью клавиши клавиатуры
        /// </summary>
        /// <param name="key">Нажатая клавиша для управления видом активации</param>
        /// <remarks>
        /// <see cref="Key.Enter"/> для базовой активации<br/>
        /// <see cref="ActivateKey"/> для дополнительной активации
        /// </remarks>
        private void ActivateButton(Key key)
        {
            if (BasicActivate != null && key == Key.Enter)
                BasicActivate.Invoke(this, EventArgs.Empty);
            else if (AdditionalActivate != null && key == ActivateKey)
                AdditionalActivate.Invoke(this, EventArgs.Empty);
        }

        /// <summary>
        /// Обновить отображение позиционирования обоих направляющих
        /// </summary>
        private void UpdateGuideVisual()
        {
            double CenterY = GuidesDistanceBetweenPetalLines / 2d;

            Base_LeftGuideLine.StartPoint = new(GuidesOffsetPetalLines + GuidesOffsetMainLine, 0d);
            Base_LeftGuidePolyLine.Points[0] = new(GuidesOffsetPetalLines, 0d);
            Base_LeftGuidePolyLine.Points[1] = new(0, CenterY);
            Base_LeftGuidePolyLine.Points[2] = new(GuidesOffsetPetalLines, GuidesDistanceBetweenPetalLines);

            Base_RightGuideLine.EndPoint = new(GuidesOffsetPetalLines + GuidesOffsetMainLine, 0d);
            Base_RightGuidePolyLine.Points[0] = new(0d, 0d);
            Base_RightGuidePolyLine.Points[1] = new(GuidesOffsetPetalLines, CenterY);
            Base_RightGuidePolyLine.Points[2] = new(0d, GuidesDistanceBetweenPetalLines);
        }
    }
}
