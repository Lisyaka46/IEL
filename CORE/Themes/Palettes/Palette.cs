using Avalonia.Animation;
using Avalonia.Animation.Easings;
using LibraryIEL.CORE.Themes.Data;

namespace LibraryIEL.CORE.Themes.Palettes
{
    /// <summary>
    /// Главный класс управления данными обработки состояний цвета
    /// </summary>
    public static class Palette
    {
        /// <summary>
        /// Получить исключение параметра из-за несоответствия размера массива
        /// </summary>
        /// <param name="ExpectedLength">Ожидаемый результат</param>
        /// <param name="ObtainedLength">Полученный результат</param>
        /// <param name="NameArgument"></param>
        /// <returns></returns>
        internal static ArgumentException ExceptionArrayLength(byte ObtainedLength, byte ExpectedLength, string NameArgument) =>
            new($"Размер массива данных не совпадает с ожидаемым: \"Пол.{ObtainedLength} -> {ExpectedLength}\"", NameArgument);

        /// <summary>
        /// Получить объект данных спектра палитры
        /// </summary>
        /// <param name="BG">Данные для отображения фона</param>
        /// <param name="BB">Данные для отображения границ</param>
        /// <param name="FG">Данные для отображения текста</param>
        public static PaletteData GetPaletteData(QData BG, QData BB, QData FG)
        {
            byte[] Data = new byte[PaletteData.CountBytes];
            byte Offset = 0;
            Buffer.BlockCopy(BG, 0, Data, Offset, QData.CountBytes);
            Offset += QData.CountBytes;
            Buffer.BlockCopy(BB, 0, Data, Offset, QData.CountBytes);
            Offset += QData.CountBytes;
            Buffer.BlockCopy(FG, 0, Data, Offset, QData.CountBytes);
            return new(Data);
        }
    }
}
