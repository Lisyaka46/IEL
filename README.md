# Interface Elements Library <picture><source media="(prefers-color-scheme: dark)" srcset="Resources/GitHub/LogoDark.svg"><source media="(prefers-color-scheme: light)" srcset="Resources/GitHub/LogoLight.svg"><img src="Resources/GitHub/LogoLight.svg" alt="Logo" height="30" width="30"></picture>
[![License](https://img.shields.io/badge/License-Apache%202.0-blue.svg)](https://opensource.org/licenses/Apache-2.0) [![NuGet Version](https://img.shields.io/nuget/v/IEL.svg?style=flat&label=NuGet)](https://www.nuget.org/packages/IEL/) <br>
[![Подписаться на канал](https://img.shields.io/badge/Telegram-Lisyaka46_channel-2CA5E0?style=for-the-badge&logo=telegram)](https://t.me/LibraryesLisyakaChannel) <br>
Библиотека предоставляет переопределённые пользовательские объекты интерфейса со своей логикой и функциями. <br>
Является библиотекой, которая предоставляет лишь данные и примитивное управление над функциями интерфейса.

## Иирархия наследования
Базовые классы представляют такую структуру: **IELObjectBase <- IELContainerBase <- IELButtonBase**<br>
#### `IELObjectBase`
Это общий объект интерфейса, переопределяющий цветовую палитру, реализуя Q-логику.<br>
Также сам объект UI, наследованный от базового класса `IELObjectBase` имеет доступ к полям класса `PaletteSpectrum`, в котором можно выделять отдельный спектр, направлять отображение, изменять данные<br>
#### `IELContainerBase`
Базовый класс контейнерного элемента интерфейса. Такие объекты обязательно будут находиться в контейнере, показывающий поведение Q-логики при наведении.<br>
Данный объект не реализует поведение Q-логики при нажатии.<br>
#### `IELButtonBase`
Базовый класс нажимаемого/кнопочного элемента. Представляет собой контейнер с направляющими, указывающими на визуальный стиль объекта.<br>
Реализуется возможность активации с помощью мыши и клавиатуры.

## Какие объекты предоставляет библиотека
В библиотеке присутствуют элементы интерфейса, такие как:
+ `IELButtonText`/`IELButtonImage`: Данные объекты представляют собой элементы интерфейса - кнопки<br>
реализованы от базового класса `IELButtonBase`, который предоставляет наследование для видов кнопок с настраиваемым содержимым _(Текстом, изображением и т.д)_<br>
+ `IELBlockInfo`: Объект, отображающий текст.
+ `IELTextBox`: Объект, реализующий стандартный `TextBox`, меняя визуальную часть, создавая единый интерфейс.<br>
В нём поддерживается выделение и однострочная запись с помощью клавиатуры<br>
+ `IELCheckBox`: Объект, позваляющий фиксировать логические параметры через параметр `IsChecked`, поддерживает текстуры, анимирование и управление с помощью событий.<br>
+ `IELBlockMessage`: Объект, который показывает сообщение. Может быть примагничен к объекту показывающее сообщение, находясь в глобальном контейнере. Может примагничиваться только к элементам, реализующим интерфейс `IIELObjectUsingMessage`
+ `IELContentController`: Объект, отображающий содержимое внутри себя, предоставляя переключение между контейнерами. Содержимое может являться объектом `Page`, либо любым другим элементом интерфейса
+ `IELPanelAction` _*Не рабочий объект 1.1.2+*_: Объект, похожий на `IELContentController`, за исключением что предоставляется возможность управления кнопками с помощью клавиш, без участия выши внутри содержимого контейнера<br>
_Для этого элемента рекомендуется использовать контейнер типа `Page`_
+ _И другие объекты..._

## Как работает персонализация объектов (Q-логика)
Персонализация в IEL представлена несколькими структурами и может наследоваться другими библиотеками для реализации хранения или использования<br>
+ Структура `Color32` хранит массив байт для корректной обработки данных внутри использования цветов, может быть переконвертирована в структуру `Color` от _System.Windows.Media_
+ Структура `QData` представляет обёртку над данными от `Color32`. Хранит в себе 4 цвета, отвечающие за своё состояние отображения объекта UI
+ Структура `PaletteData` является также обёрткой на уровень выше, где данные представляются 3-мя спектрами отдельных `QData`: Фон объекта, границы и текст.<br>

Также через `PaletteSpectrum` можно получить объект `SolidColorBrush` для подключения его к стороннему объекту в пользовательском элементе интерфейса<br>
Изменение данных происходит внутри `PaletteSpectrum`, этот класс нельзя и не нужно создавать отдельно<br>
Он является управляемой единицей для элемента интерфейса, изменять данные для него можно с помощью `PaletteData` для всего объекта и `QData` для одного из спектров<br>
Доступ к смектрам осуществляется с помощью переопределённых свойств _Background, BorderBrush, Foreground_<br>
Через свойство `Palette` можно изменять данные отображения польностью<br>
<br>
Такая персонализация поддерживает создание словарей ресурсов палитры и динамическое переключение между разными элементами спектров цвета.<br>
Для примера выведен код создания 1 элемента спектра палитры для красного цвета. Реализована активация фона, границ элемента и его цвета текста<br>

```
<ResourceDictionary
    xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
    xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
    xmlns:Palette="clr-namespace:LibraryIEL.CORE.Themes.Palettes;assembly=LibraryIEL"
    xmlns:Data="clr-namespace:LibraryIEL.CORE.Themes.Data;assembly=LibraryIEL">

    <Palette:PaletteData x:Key="Red">
        <Palette:PaletteData.BackGroundData>
            <Data:QData Default="#FFE63244" Select="#FFF98893" Used="#FFFFC7B2" NotEnabled="#FFBF0013"/>
        </Palette:PaletteData.BackGroundData>
        <Palette:PaletteData.BorderGroundData>
            <Data:QData Default="#FF4A080F" Select="#FF4E2227" Used="#FF7C2931" NotEnabled="#FF92000F"/>
        </Palette:PaletteData.BorderGroundData>
        <Palette:PaletteData.ForeGroundData>
            <Data:QData Default="#FFF8BEC4" Select="#FF4E3D3F" Used="#FF846D4F" NotEnabled="#FFFA5A6A"/>
        </Palette:PaletteData.ForeGroundData>
    </Palette:PaletteData>
</ResourceDictionary>
```
