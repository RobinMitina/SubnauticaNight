## Сборка и запуск мода SubnauticaNight

Ниже описан типичный процесс для Windows с установленным **.NET SDK**, **BepInEx** и Subnautica (Steam/EGS).

---

### 1. Предварительные требования

- **.NET SDK 4.7.2+** (поддержка `net472`).
- Установленная **Subnautica**.
- Установленный **BepInEx** (версии для Mono, подходящей под вашу версию Subnautica).
- Желательно: установленный **Visual Studio** или **Rider**, либо возможность запускать `dotnet`/`msbuild` из консоли.

---

### 2. Подготовка ссылок на игровые сборки (если нужно)

Проект уже ссылается на NuGet‑пакеты `Lib.Harmony` и `Subnautica.Nautilus`.  
Если потребуется прямая ссылка на игровые библиотеки (например, `Assembly-CSharp.dll`), добавьте их в `.csproj` или через IDE как `Reference`, указав путь к:

- `Subnautica\Subnautica_Data\Managed\Assembly-CSharp.dll`
- при необходимости другие dll из `Managed`.

Для базовой логики (Harmony‑патчи, логирование целей) этого обычно не требуется, так как типы ищутся рефлексией.

---

### 3. Сборка мода

#### Вариант A: через Visual Studio / Rider

1. Откройте решение/проект `SubnauticaNight` в IDE.
2. Убедитесь, что конфигурация **Release** выбрана по умолчанию.
3. Соберите проект:
   - Visual Studio: `Build` → `Build Solution`.
4. Готовый файл мода появится в папке:
   - `SubnauticaNight\bin\Release\SubnauticaNight.dll`

#### Вариант B: через командную строку

1. Откройте PowerShell/командную строку в корне проекта:

   ```powershell
   cd c:\projects\SubnauticaNight
   ```

2. Запустите сборку:

   ```powershell
   dotnet build -c Release
   ```

3. После успешной сборки мод будет в:

   - `c:\projects\SubnauticaNight\bin\Release\SubnauticaNight.dll`

---

### 4. Установка мода в Subnautica

1. Найдите папку BepInEx для Subnautica, например:
   - Steam: `...\Steam\steamapps\common\Subnautica\BepInEx\plugins`
   - EGS/другие магазины — аналогичный путь до `BepInEx\plugins`.

2. Скопируйте файл:

   - `SubnauticaNight\bin\Release\SubnauticaNight.dll`

   в папку:

   - `...\Subnautica\BepInEx\plugins\`

3. При желании можно создать подпапку, например:

   - `...\Subnautica\BepInEx\plugins\SubnauticaNight\SubnauticaNight.dll`

---

### 5. Запуск игры и проверка работы

1. Запустите Subnautica обычным способом (через Steam/EGS).
2. При первом запуске с модом:
   - BepInEx создаст свои лог‑файлы в папке `BepInEx\logs`.
3. Проверьте файл логов (например, `LogOutput.log`), в нём должны появиться строки:
   - `Loading SubnauticaNight v1.0.0`
   - `SubnauticaNight loaded.`

Это значит, что плагин успешно загрузился.

---

### 6. Проверка логирования завершённых целей

После выполнения в игре каких‑либо сюжетных целей, которые проходят через `StoryGoalManager.OnGoalComplete(string key)`:

1. Откройте папку:
   - `...\Subnautica\BepInEx\plugins\`
2. Найдите файл:
   - `SubnauticaNight_CompletedGoals.txt`
3. Внутри должны появляться строки формата:

   ```text
   yyyy-MM-dd HH:mm:ss; key=<имя_цели>
   ```

Если файл не создаётся или пустой:

- Проверьте `BepInEx\logs\LogOutput.log` на наличие ошибок с текстом `StoryGoalManager type not found` или `Failed to write goal log`.
- Убедитесь, что `SubnauticaNight.dll` лежит именно в папке `BepInEx\plugins` и загружается без конфликтов с другими модами.

---

### 7. Обновление мода

1. Вносите изменения в проект `SubnauticaNight`.
2. Пересоберите в конфигурации **Release**.
3. Перезапишите старый `SubnauticaNight.dll` в `BepInEx\plugins` новым файлом.
4. Перезапустите игру, чтобы изменения вступили в силу.

---

### 7.1 Быстрое копирование мода скриптом PowerShell

В проекте есть скрипт `scripts/Copy-SubnauticaNight.ps1`, который копирует собранный `SubnauticaNight.dll` в папку плагинов BepInEx.

#### Запуск скрипта (с обходом политики выполнения)

По умолчанию Windows может блокировать прямой запуск `.ps1`:

```text
PSSecurityException: выполнение сценариев отключено в этой системе (about_Execution_Policies)
```

Чтобы запустить скрипт, **не меняя глобальную политику**, используйте команду:

```powershell
cd C:\projects\SubnauticaNight
powershell -ExecutionPolicy Bypass -File .\scripts\Copy-SubnauticaNight.ps1
```

Если игра установлена не в стандартный путь, передайте его явно:

```powershell
powershell -ExecutionPolicy Bypass -File .\scripts\Copy-SubnauticaNight.ps1 -GameDir "D:\Games\Subnautica"
```

`-ExecutionPolicy Bypass` действует только для данного запуска PowerShell и не изменяет системные настройки.

---

### 8. Решение ошибок NU1101 (BepInEx.Core, Subnautica.GameLibs)

Если при сборке появляются ошибки вида:

- `NU1101: Не удалось найти пакет BepInEx.Core`
- `NU1101: Не удалось найти пакет Subnautica.GameLibs`

то это означает, что NuGet не может найти необходимые пакеты на подключённых источниках.

#### 8.1 Включить источник nuget.org

1. В Visual Studio откройте:
   - `Tools` → `Options` → `NuGet Package Manager` → `Package Sources`.
2. Убедитесь, что источник `nuget.org` включён и активен.

#### 8.2 Добавить источник SpaceWarp (для BepInEx.Core)

Пакет `BepInEx.Core` публикуется на отдельном фиде.

1. В том же окне `Package Sources` нажмите `+`.
2. Задайте:
   - **Name**: `SpaceWarp` (или любое другое имя),
   - **Source**: `https://nuget.spacewarp.org/nuget`
3. Сохраните и убедитесь, что новый источник включён (галочка стоит).

#### 8.3 Включить предварительные версии

Некоторые пакеты (например, `Subnautica.GameLibs`, `Subnautica.Nautilus 1.0.0-pre.*`) помечены как *pre‑release*.

1. Откройте `Project` → `Manage NuGet Packages…`.
2. Во вкладках `Browse`/`Installed` включите флажок **Include prerelease**.
3. Нажмите `Restore` (или выполните в консоли):

   ```powershell
   dotnet restore
   ```

После этого сборка проекта должна выполняться без ошибок NU1101, связанных с поиском `BepInEx.Core` и `Subnautica.GameLibs`.

