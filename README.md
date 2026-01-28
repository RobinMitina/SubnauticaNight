# SubnauticaNight

Мод для игры **Subnautica** на базе [BepInEx](https://docs.bepinex.dev/) и [Nautilus](https://subnauticamodding.github.io/Nautilus/).

## Требования

- [.NET SDK](https://dotnet.microsoft.com/download) (последняя версия)
- Subnautica с установленными **BepInEx** и **Nautilus**

Рекомендуется использовать [Subnautica BepInEx Pack](https://www.nexusmods.com/subnautica/mods/1108) и [Nautilus](https://www.nexusmods.com/subnautica/mods/1262) из Nexus Mods.

## Сборка

```powershell
dotnet restore
dotnet build -c Release
```

Собранный `SubnauticaNight.dll` будет в `bin\Release\`.

Если `dotnet restore` выдаёт ошибку об отсутствии источников NuGet, выполните:
```powershell
dotnet nuget add source https://api.nuget.org/v3/index.json -n nuget.org
```

## Установка

Скопируйте `SubnauticaNight.dll` (и зависимости, если не используются из Nautilus/BepInEx) в папку:

```
<Папка Subnautica>\BepInEx\plugins\
```

Перезапустите игру.

## Структура проекта

- `Plugin.cs` — точка входа мода, атрибуты `[BepInPlugin]` и `[BepInDependency]`
- `PluginInfo.cs` — GUID, имя и версия плагина
- `SubnauticaNight.csproj` — проект с пакетами Nautilus, Lib.Harmony и целевым `net472`

## Дальнейшая разработка

- Добавляйте Harmony-патчи через классы с `[HarmonyPatch]`
- Используйте [Nautilus API](https://subnauticamodding.github.io/Nautilus/) для своих предметов, спрайтов, конфигов и т.д.
- Логи пишите через `Plugin.Logger`

## Лицензия

Уточните лицензию при публикации мода.
