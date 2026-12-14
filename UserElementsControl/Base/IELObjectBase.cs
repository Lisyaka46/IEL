using Avalonia;
using Avalonia.Input;
using LibraryIEL.CORE.Debug;
using LibraryIEL.CORE.Debug.Segments;
using LibraryIEL.CORE.Themes.Data;
using LibraryIEL.CORE.Themes.Palettes;
using System.ComponentModel;

namespace LibraryIEL.UserElementsControl.Base
{
    /// <summary>
    /// <b>БАЗОВЫЙ КЛАСС</b><br/>
    /// UI-объект IEL
    /// </summary>
    public class IELObjectBase : AvaloniaObject, IDisposable, IInputElement
    {
        #region Static Data
        internal const string Category_Text = "Текст";
        internal const string Category_Qdata = "Q-логика";
        internal const string Category_Message = "Сводка";
        internal const string Category_Management = "Управление";
        internal const string Category_Visual = "Внешний вид";
        internal const string Category_Main = "Общие";
        #endregion

        #region Properties

        #region Palette
        /// <summary>
        /// Данные свойства <see cref="Palette"/>
        /// </summary>
        public static readonly StyledProperty<PaletteData> PaletteProperty =
            AvaloniaProperty.Register<IELObjectBase, PaletteData>(nameof(Palette));

        /// <summary>
        /// Обработчик события изменения свойства <see cref="Palette"/>
        /// </summary>
        private static void PaletteHandler(IELObjectBase Element, PaletteData NewValue)
        {
            Element.Background = NewValue.BackGroundData;
            Element.BorderBrush = NewValue.BorderGroundData;
            Element.Foreground = NewValue.ForeGroundData;
        }

        /// <summary>
        /// Данные спектра использования цветов
        /// </summary>
        [Description("Объект цветовой настройки всех видов отображения для Q-логики.\n" +
            "Реализует 3 состояния спектров цвета " +
            $"({nameof(Background)}, {nameof(BorderBrush)}, {nameof(Foreground)})\n" +
            "Спектры отвечают за наведение, нажатие и другие цветовые анимации.")]
        [Category(Category_Qdata)]
        public PaletteData Palette
        {
            get => GetValue(PaletteProperty);
            set => SetValue(PaletteProperty, value);
        }
        #endregion

        #region Background
        /// <summary>
        /// Объект настройки анимации отображения фона в объекте
        /// </summary>
        public PaletteSpectrum SourceBackground { get; } = new(QData.UnknownSpectrumBackGround);

        /// <summary>
        /// Объект настройки отображения фона 
        /// </summary>
        [Description("Объект цветовой настройки отображения фона объекта для Q-логики.\n" +
            "Реализует 4 спектра цветов, которые отвечают за наведение, нажатие и другие цветовые анимации.")]
        [Category(Category_Qdata)]
        public virtual QData Background
        {
            get => SourceBackground.GetData();
            set => SourceBackground.ChangeData(value, IsAnimatedSettingQ);
        }
        #endregion

        #region BorderBrush
        /// <summary>
        /// Объект настройки анимирования отображения границ в объекте
        /// </summary>
        public PaletteSpectrum SourceBorderBrush { get; } = new(QData.UnknownSpectrumBorderGround);

        /// <summary>
        /// Объект настройки отображения границ
        /// </summary>
        [Description("Объект цветовой настройки отображения границ объекта для Q-логики.\n" +
            "Реализует 4 спектра цветов, которые отвечают за наведение, нажатие и другие цветовые анимации.")]
        [Category(Category_Qdata)]
        public virtual QData BorderBrush
        {
            get => SourceBorderBrush.GetData();
            set => SourceBorderBrush.ChangeData(value, IsAnimatedSettingQ);
        }
        #endregion

        #region Foreground
        /// <summary>
        /// Объект настройки анимирования отображения текста в объекте
        /// </summary>
        public PaletteSpectrum SourceForeground { get; } = new(QData.UnknownSpectrumForeGround);


        /// <summary>
        /// Объект настройки отображения текста
        /// </summary>
        [Description("Объект цветовой настройки отображения текста для Q-логики.\n" +
            "Реализует 4 спектра цветов, которые отвечают за наведение, нажатие и другие цветовые анимации.")]
        [Category(Category_Qdata)]
        public virtual QData Foreground
        {
            get => SourceForeground.GetData();
            set => SourceForeground.ChangeData(value, IsAnimatedSettingQ);
        }
        #endregion

        #region IsEnabled
        /// <summary>
        /// Данные свойства <see cref="IsEnabled"/>
        /// </summary>
        public static readonly StyledProperty<bool> IsEnabledProperty =
            AvaloniaProperty.Register<IELObjectBase, bool>(nameof(AsyncTimeOut), defaultValue: true);

        /// <summary>
        /// Обработчик события изменения свойства <see cref="IsEnabled"/>
        /// </summary>
        private static void IsEnabledHandler(IELObjectBase Element, bool NewValue)
        {
            Element.SourceBackground.SetActiveSpecrum()
        }

        /// <summary>
        /// Выделенное время в миллисекундах выполнения событийных операций
        /// </summary>
        /// <remarks>
        /// <i>По умолчанию: 3000ms (3s)</i>
        /// </remarks>
        [Description(
            "Время в миллисекундах, которое выделяется на исполнение всех событийных операций\n" +
            "По умолчанию: 3000ms (3s)")]
        [Category(Category_Management)]
        public bool IsEnabled
        {
            get => GetValue(IsEnabledProperty);
            set => SetValue(IsEnabledProperty, value);
        }
        #endregion

        #region IsEnabledSettingQ
        /// <summary>
        /// Данные свойства <see cref="IsEnabledSettingQ"/>
        /// </summary>
        public static readonly StyledProperty<bool> IsEnabledSettingQProperty =
            AvaloniaProperty.Register<IELObjectBase, bool>(nameof(IsEnabledSettingQ), defaultValue: true);

        /// <summary>
        /// Обработчик события изменения свойства <see cref="IsEnabledSettingQProperty"/>
        /// </summary>
        private static void PaletteHandler(IELObjectBase Element, bool NewValue)
        {
            Element.SetActiveSpecrum(SpectrumColor.Default);
        }

        /// <summary>
        /// Состояние использования настроек Q
        /// </summary>
        [Description("Состояние активности Q-логики.\n" +
            "Отвечает за использование данной цветовой логики наведения, нажатия и других анимаций.\n" +
            "При отключённом состоянии объект продолжит функционировать, лишь будет отсутствовать визуальная цветовая анимация Q-логики.")]
        [Category(Category_Qdata)]
        public bool IsEnabledSettingQ
        {
            get => GetValue(IsEnabledSettingQProperty);
            set => SetValue(IsEnabledSettingQProperty, value);
        }
        #endregion

        #region IsAnimatedSettingQ
        /// <summary>
        /// Данные свойства <see cref="IsAnimatedSettingQ"/>
        /// </summary>
        public static readonly StyledProperty<bool> IsAnimatedSettingQProperty =
            AvaloniaProperty.Register<IELObjectBase, bool>(nameof(IsAnimatedSettingQ), defaultValue: true);

        /// <summary>
        /// Состояние анимирования настройки Q-логики
        /// </summary>
        /// <remarks>
        /// Данное свойство зависит от <see cref="IsEnabledSettingQ"/>, так как оно включает использование цветов
        /// </remarks>
        [Description("Состояние анимирования Q-логики.\n" +
            "Отвечает за плавтоне изменение цвета при наведении, нажатия и других визуальных цветовых анимаций.\n" +
            $"Этот параметр зависит от {nameof(IsEnabledSettingQ)}, который отвечает за активность данной настройки.")]
        [Category(Category_Qdata)]
        public bool IsAnimatedSettingQ
        {
            get => IsEnabledSettingQ && GetValue(IsAnimatedSettingQProperty);
            set
            {
                SourceBackground.SetActiveSpecrum(SpectrumColor.Default, true);
                SourceBorderBrush.SetActiveSpecrum(SpectrumColor.Default, true);
                SourceForeground.SetActiveSpecrum(SpectrumColor.Default, true);
                SetValue(IsAnimatedSettingQProperty, value);
            }
        }
        #endregion

        #region AsyncTimeOut
        /// <summary>
        /// Данные свойства <see cref="AsyncTimeOut"/>
        /// </summary>
        public static readonly StyledProperty<double> AsyncTimeOutProperty =
            AvaloniaProperty.Register<IELObjectBase, double>(nameof(AsyncTimeOut), defaultValue: 3000d);

        /// <summary>
        /// Выделенное время в миллисекундах выполнения событийных операций
        /// </summary>
        /// <remarks>
        /// <i>По умолчанию: 3000ms (3s)</i>
        /// </remarks>
        [Description(
            "Время в миллисекундах, которое выделяется на исполнение всех событийных операций\n" +
            "По умолчанию: 3000ms (3s)")]
        [Category(Category_Management)]
        public double AsyncTimeOut
        {
            get => GetValue(AsyncTimeOutProperty);
            set => SetValue(AsyncTimeOutProperty, value);
        }
        #endregion

        #endregion

        #region DebugContainer
#if DEBUG
        /// <summary>
        /// Контейнер диагностической информации
        /// </summary>
        public readonly DebugContainer Debug = new();

        /// <summary>
        /// Обновить отображаемую отладочную информацию
        /// </summary>
        internal virtual void DebugUpdateInfo()
        {
            Debug[nameof(IsEnabledSettingQ)].UpdateSegment(IsEnabledSettingQ);
            Debug[nameof(IsAnimatedSettingQ)].UpdateSegment(IsAnimatedSettingQ);
        }
#endif
        #endregion

        /// <summary>
        /// Инициализировать базовый элемент
        /// </summary>
        protected IELObjectBase()
        {
#if DEBUG
            Debug.Title = nameof(IELObjectBase);
            Debug.AddSegment(new SegmentBool(nameof(IsEnabledSettingQ)));
            Debug.AddSegment(new SegmentBool(nameof(IsAnimatedSettingQ)));
#endif
        }

        /// <summary>
        /// Активировать визуализацию спектра для всех Q сегментов
        /// </summary>
        /// <param name="Spectrum">Устанавливаемый спектр</param>
        public void SetActiveSpecrum(SpectrumColor Spectrum)
        {
            if (!IsEnabledSettingQ) return;
            SourceBackground.SetActiveSpecrum(Spectrum, IsAnimatedSettingQ);
            SourceBorderBrush.SetActiveSpecrum(Spectrum, IsAnimatedSettingQ);
            SourceForeground.SetActiveSpecrum(Spectrum, IsAnimatedSettingQ);
        }

        /// <summary>
        /// Очистить ресурсы объекта и закончить использование над ним
        /// </summary>
        public virtual void Dispose()
        {
            GC.SuppressFinalize(this);
        }
    }
}
