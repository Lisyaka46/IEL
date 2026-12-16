using Avalonia;
using Avalonia.Media;

namespace LibraryIEL.CORE.Animation.Interpolator
{
    /// <summary>
    /// Преобразователь <see cref="double"/> значения
    /// </summary>
    internal sealed class DoubleInterpolator : InterpolatorBase<double>
    {
        /// <summary>
        /// Типизированное преобразование
        /// </summary>
        protected override double InterpolateTyped(double FromValue, double ToValue, double Progress)
            => FromValue + (ToValue - FromValue) * Progress;
    }

    /// <summary>
    /// Преобразователь <see cref="Thickness"/> значения
    /// </summary>
    internal sealed class ThicknessInterpolator : InterpolatorBase<Thickness>
    {
        /// <summary>
        /// Типизированное преобразование
        /// </summary>
        protected override Thickness InterpolateTyped(Thickness FromValue, Thickness ToValue, double Progress)
            => new(
                FromValue.Left + (ToValue.Left - FromValue.Left) * Progress,
                FromValue.Top + (ToValue.Top - FromValue.Top) * Progress,
                FromValue.Right + (ToValue.Right - FromValue.Right) * Progress,
                FromValue.Bottom + (ToValue.Bottom - FromValue.Bottom) * Progress);
    }

    /// <summary>
    /// Преобразователь <see cref="CornerRadius"/> значения
    /// </summary>
    internal sealed class CornerRadiusInterpolator : InterpolatorBase<CornerRadius>
    {
        /// <summary>
        /// Типизированное преобразование
        /// </summary>
        protected override CornerRadius InterpolateTyped(CornerRadius FromValue, CornerRadius ToValue, double Progress)
            => new(
                FromValue.TopLeft + (ToValue.TopLeft - FromValue.TopLeft) * Progress,
                FromValue.TopRight + (ToValue.TopRight - FromValue.TopRight) * Progress,
                FromValue.BottomRight + (ToValue.BottomRight - FromValue.BottomRight) * Progress,
                FromValue.BottomLeft + (ToValue.BottomLeft - FromValue.BottomLeft) * Progress);
    }

    /// <summary>
    /// Преобразователь <see cref="Color"/> значения
    /// </summary>
    internal sealed class ColorInterpolator : InterpolatorBase<Color>
    {
        /// <summary>
        /// Типизированное преобразование
        /// </summary>
        protected override Color InterpolateTyped(Color From, Color To, double Progress)
        {
            return Color.FromArgb(
                (byte)(From.A + (To.A - From.A) * Progress),
                (byte)(From.R + (To.R - From.R) * Progress),
                (byte)(From.G + (To.G - From.G) * Progress),
                (byte)(From.B + (To.B - From.B) * Progress)
                );
        }
    }

    /// <summary>
    /// Преобразователь <see cref="Rect"/> значения
    /// </summary>
    internal sealed class RectInterpolator : InterpolatorBase<Rect>
    {
        /// <summary>
        /// Типизированное преобразование
        /// </summary>
        protected override Rect InterpolateTyped(Rect FromValue, Rect ToValue, double Progress)
            => new(
                FromValue.X + (ToValue.Y - FromValue.Y) * Progress,
                FromValue.Y + (ToValue.Y - FromValue.Y) * Progress,
                FromValue.Width + (ToValue.Width - FromValue.Width) * Progress,
                FromValue.Height + (ToValue.Height - FromValue.Height) * Progress);
    }
}
