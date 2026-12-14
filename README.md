# Venba: русификатор RTLC TEAM

Неофициальная русская локализация **Venba** для Steam на Windows. Включает диалоги, интерфейс, рецепты и текстуры. В этой папке находятся исходники версии **1.7.5 r6**, а не установщик.

- [Русификатор на Boosty RTLC Team](https://boosty.to/rtlc)
- [Venba в Steam](https://store.steampowered.com/app/1491670/Venba/)

## Установка для игроков

Скачайте готовый `RTLC.Venba.RussianTranslate.zip` из поста о Venba на Boosty. Распакуйте содержимое рядом с `Venba.exe` и запустите игру через Steam. BepInEx уже есть в архиве. Если перевод уже установлен, не оставляйте в `BepInEx\plugins` две копии плагина.

## Сборка из исходников

Понадобятся установленная Steam-версия Venba, [BepInEx 5.4.23.6 для Windows x86](https://github.com/BepInEx/BepInEx/releases/tag/v5.4.23.6) и .NET SDK с MSBuild (сборка проверена на .NET SDK 11.0.101). Unity Editor не нужен. Сборка берёт зависимости из установки игры, поэтому игровые DLL в репозиторий не входят.

Из папки с исходниками в PowerShell:

```powershell
$GameDir = 'D:\SteamLibrary\steamapps\common\Venba' # Укажите свой путь
dotnet msbuild .\RTLC.Venba.RussianTranslate.csproj /t:Build /p:Configuration=Release "/p:GameDir=$GameDir"
```

Если BepInEx находится не в папке игры, передайте также `"/p:BepInExCore=ПУТЬ_К_BepInEx\core"`. Готовая DLL появится в `bin\Release`. Чтобы проверить сборку, закройте игру, сделайте резервную копию установленного плагина и замените его в `BepInEx\plugins`. Архив с Boosty для проверки исходников не нужен.

## Где править перевод

- `Russian.xml` — диалоги и интерфейс.
- `IngredientLabels.xml` — подписи ингредиентов.
- `Sprites/Localized/` — PNG, которые встраиваются в DLL. При замене сохраняйте имя и размер изображения.
- `Fonts/` — используемые кириллические шрифты.
- `BookPageInsets.cs` — восстановление размеров неполных страниц кулинарной книги.

При сообщении об ошибке укажите главу или экран и по возможности приложите скриншот. Venba создана Visai Games. Русификатор не является официальным продуктом студии.