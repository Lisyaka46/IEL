using Avalonia.Media;
using System.ComponentModel;
using System.Globalization;

namespace LibraryIEL.CORE.Themes.Data
{
    /// <summary>
    /// Конвертер значений к типу <see cref="Color32"/>
    /// </summary>
    public class Color32Converter : TypeConverter
    {
        /// <summary>
        /// Узнать, можно ли конвертировать значение в ожидаемый тип
        /// </summary>
        public override bool CanConvertFrom(ITypeDescriptorContext? Context, Type SourceType)
            => SourceType == typeof(string) || base.CanConvertFrom(Context, SourceType);

        /// <summary>
        /// Конвертировать значение в ожидаемый тип
        /// </summary>
        public override object? ConvertFrom(ITypeDescriptorContext? Context, CultureInfo? Culture, object Value)
        {
            if (Value is string Str)
                return Color.Parse(Str);
            return base.ConvertFrom(Context, Culture, Value);
        }
    }
}
