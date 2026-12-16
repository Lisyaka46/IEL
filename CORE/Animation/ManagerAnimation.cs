using Avalonia;
using Avalonia.Animation;
using Avalonia.Animation.Easings;
using Avalonia.Media;
using Avalonia.Styling;
using LibraryIEL.CORE.Animation.Interpolator;
using AvaloniaAnimation = Avalonia.Animation.Animation;

namespace LibraryIEL.CORE.Animation
{
    /// <summary>
    /// Класс менеджера анимаций
    /// </summary>
    public static class ManagerAnimation
    {
        /// <summary>
        /// Словарь запущенных анимирований
        /// </summary>
        private static readonly Dictionary<AvaloniaProperty, AnimationAccess> ExecutesAnimation = [];

        /// <summary>
        /// Объект вычисления прогресса анимирования
        /// </summary>
        public static Easing EasingFunction { get; set; } = new LinearEasing();

        /// <summary>
        /// Состояние использования анимирования через менеджер анимаций.<br/>
        /// При отключении, отключает сам менеджер анимаций, из за чего всё анимирование сводится к установке сразу конечного значения
        /// </summary>
        public static bool IsEnabled { get; set; } = false;

        /// <summary>
        /// Статический коструктор менеджера анимаций
        /// </summary>
        static ManagerAnimation()
        {
            AvaloniaAnimation.RegisterCustomAnimator<double, DoubleInterpolator>();
            AvaloniaAnimation.RegisterCustomAnimator<Color, ColorInterpolator>();
            AvaloniaAnimation.RegisterCustomAnimator<Thickness, ThicknessInterpolator>();
            AvaloniaAnimation.RegisterCustomAnimator<CornerRadius, CornerRadiusInterpolator>();
            AvaloniaAnimation.RegisterCustomAnimator<Rect, RectInterpolator>();
        }

        /// <summary>
        /// Анимировать учитывая начальное и конечное значение
        /// </summary>
        /// <param name="Element">Анимируемый элемент</param>
        /// <param name="PropertySet">Анимироваемое свойство</param>
        /// <param name="ValueFrom">Начальное значение</param>
        /// <param name="ValueTo">Конечное значение</param>
        /// <param name="Duration">Длительность анимации</param>
        public static async void AnimateTakingZeroFromTo<T1, T2>(T1 Element,
            StyledProperty<T2> PropertySet, T2? ValueFrom, T2 ValueTo, TimeSpan Duration)
            where T1 : Animatable where T2 : struct
        {
            if (!IsEnabled)
            {
                Element.SetValue(PropertySet, ValueTo);
                return;
            }
            else if (Element.IsAnimating(PropertySet))
            {
                if (ExecutesAnimation.TryGetValue(PropertySet, out AnimationAccess? Access))
                {
                    await Access.Stop();
                    Access.Dispose();
                    ExecutesAnimation.Remove(PropertySet);
                }
                else throw new InvalidOperationException(
                        "Невозможно принудительно завершить анимирование данного свойства для объекта,\n" +
                        "так как она была запущена не через менеджер");
            }
            AvaloniaAnimation SourceAnimation = new()
            {
                Duration = Duration,
                Easing = EasingFunction,
            };
            if (ValueFrom is not null)
            {
                SourceAnimation.Children.Add(new()
                {
                    Cue = new Cue(0.0),
                    Setters = { new Setter(PropertySet, ValueFrom) }
                });
            }
            SourceAnimation.Children.Add(new()
            {
                Cue = new Cue(1.0),
                Setters = { new Setter(PropertySet, ValueTo) }
            });
            CancellationTokenSource SourceToken = new();
            Task AnimationProcess = SourceAnimation.RunAsync(Element, SourceToken.Token);
            ExecutesAnimation.Add(PropertySet, new(AnimationProcess, SourceToken));
        }

        /// <summary>
        /// Анимировать учитывая только конечное значение
        /// </summary>
        /// <param name="Element">Анимируемый элемент</param>
        /// <param name="PropertySet">Анимироваемое свойство</param>
        /// <param name="ValueTo">Конечное значение</param>
        /// <param name="Duration">Длительность анимации</param>
        public static async void AnimateTakingZeroTo<T1, T2>(T1 Element,
            StyledProperty<T2> PropertySet, T2 ValueTo, TimeSpan Duration) where T1 : Animatable where T2 : struct =>
                AnimateTakingZeroFromTo(Element, PropertySet, new Nullable<T2>(), ValueTo, Duration);
    }
}
