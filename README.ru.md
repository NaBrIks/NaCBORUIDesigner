# NaCBORUIDesigner

[English](README.md) · [Документация](docs/README.ru.md) · [Архитектура Core](docs/readme_core.ru.md) · [Контракт Drag/Drop](docs/readme_interaction.ru.md) · [Принципы UI](docs/readme_ui_principles.ru.md) · [MIT](LICENSE)

**Визуальный и ИИ-ассистируемый редактор интерфейсов для целей [NaCBORUIforLVGL](https://github.com/NaBrIks/NaCBORUIforLVGL) на Windows и Android с .NET 11 SDK плагинов для предметных контролов, палитр и инструментов.** Построен на .NET 11 MAUI Blazor Hybrid поверх библиотек `SPLA` (диалоги и MCP) и общих кодеков `NaCBORUI.Codecs`.

## Возможности и режимы работы

| Возможность | Что предоставляет |
| --- | --- |
| **Три рабочих пространства** | Режимы `Easy`, `Editor` и `Studio` поверх одной сессии (`DesignerSession`). В `Studio` живой экран LVGL расположен по центру, а панели инструментов стыкуются по краям (`Left`, `Right`, `Top`, `Bottom`, `Floating`). |
| **Визуальное редактирование и привязки** | Структурированное редактирование экранов, стилей, биндингов и свойств на основе опубликованного каталога компонентов и данных устройства с явным разделением предпросмотра (`Preview`) и сохранения (`Save`). |
| **Единый Drag/Drop и выбор кнопками** | Реестр `DesignerDragRegistry` обеспечивает как перетаскивание мышью, так и доступную последовательность «выбрать и применить» от каталога данных к промпту и параметрам виджетов. |
| **Живой кадр LVGL и диагностика** | Отображает реальный фреймбуфер цели (HTTP-пакеты или WebSocket `LVF2`), поддерживает опциональный удалённый ввод в нативных координатах и постоянную матрицу `LayoutDiagnostics` (переключатели и цвета рамок/заливки по уровням, режим `G/F`, толщина `px`, непрозрачность `α`). |
| **Раздельные настройки модели и устройств** | Вкладка `Settings -> Model` хранит глобальные параметры OpenAI-совместимых провайдеров / OpenRouter и API-ключ в системном `SecureStorage`; вкладка `Settings -> Devices` ведёт именованный каталог профилей подключения (`DirectApi`, `NativeMcp`, `ProxyMcp`, `UsbPreview`) без перезаписи ключей и активного кадра. |
| **Двуязычный интерфейс** | Мгновенное переключение `EN` / `RU` через `UiText` без сброса черновиков, истории чата, подключения или диагностики. |

## Режимы подключения к цели

| Режим (`DesignerConnectionMode`) | Транспорт и путь компиляции | Особенности |
| --- | --- | --- |
| **`DirectApi`** *(по умолчанию)* | Выполняет JS-кодеки `NaCBORUI.Codecs` локально внутри `BlazorWebView` (Node.js в рантайме не нужен) и отправляет компактный CBOR по HTTP/WS (`http://127.0.0.1:5300` или плата `http://192.0.2.10`). | Убирает разбор JSON-схем с микроконтроллера. Рекомендуемый режим для ESP32 и Windows-проигрывателя. |
| **`NativeMcp`** *(опционально)* | Подключается через `SPLA.Mcp.Client` напрямую к встроенному в прошивку или проигрыватель MCP-эндпоинту на базе `NaWServer`. | Требует сборки цели со включённым MCP; фоновые процессы не запускаются. |
| **`ProxyMcp`** *(опционально)* | Подключается через `SPLA.Mcp.Client` к явно указанному внешнему Streamable HTTP MCP-эндпоинту. | Выбирается только явно; Designer никогда не стартует прокси сам и не переключается молча. |
| **`UsbPreview`** *(Windows)* | Прямой вывод кадров и диагностика по последовательному USB-порту (`System.IO.Ports`) для компактных плат вроде LilyGO T-Display-S3. | Доступен в Windows-сборке (`net11.0-windows10.0.19041.0`). |

## Архитектура плагинов и профили экранов

Пакет `NaCBORUI.Designer.Abstractions` строго отделяет геометрию дисплея от предметных расширений:

- **Независимые пресеты дисплея (`DisplayTargetPreset`):** задают разрешение, формат пикселей (`Rgb565` / `Rgb888`) и минимальный размер зоны касания для офлайн-проектирования (например `800×480`, `480×320`, `320×170`, `1024×600`) без привязки к конкретной прошивке.
- **Продуктовые плагины (`IDesignerPlugin`):** внешние сборки расширяют Designer без пересборки базового приложения:
  - `GetSystemPromptAddendum()` — добавляет предметные инструкции на английском к системному промпту ИИ-ассистента.
  - `GetControlPresets()` — добавляет составные заготовки узлов в палитру Studio (`PluginPresetsPanel`).
  - `GetWorkspaceTabs()` — встраивает пользовательские Razor-вкладки (`<DynamicComponent />`) в правую панель `Easy`/`Editor` и док-панели `Studio`.
  - `CreatePluginToolHost()` — подключает предметные инструменты `IToolHost` к общему каталогу инструментов сессии (`CompositeDesignerToolHost`).

На Windows-десктопе `DesignerPluginLoader` динамически загружает `*.DesignerPlugin.dll` в изолированные `AssemblyLoadContext` из каталогов:
1. переменная окружения `NACBORUI_DESIGNER_PLUGINS_DIR` (разделитель путей ОС),
2. `<AppBase>\plugins`,
3. `%LOCALAPPDATA%\NaCBORUIDesigner\plugins`.

На мобильных платформах (`Android`) и в собственных хостах реализации `IDesignerPlugin` регистрируются статически через DI (`MauiProgram`).

## Быстрый старт

### Требования

- **.NET 11 SDK** (`11.0.100`, закреплён в [global.json](global.json)) с рабочими нагрузками MAUI (`maui-windows` и/или `maui-android`).
- Настроенные источники NuGet для `SPLA.*` (`0.2.9`), `NaCBORUI.Codecs` (`0.1.0`) и стандартных пакетов `NuGet.org` (см. [Directory.Packages.props](Directory.Packages.props)). Node.js и Vite для сборки или запуска Designer **не требуются**.
- Для сборки под Android: Android SDK (инструменты сборки API 37) и JDK 21.

### Сборка и запуск на Windows

```powershell
# Собрать Windows-версию (при отсутствии exe) и запустить приложение
.\RunDesigner.cmd

# Принудительно пересобрать перед запуском
.\RunDesigner.cmd --build

# Запустить со встроенным loopback MCP-сервером на порту 5303
.\RunDesigner.cmd --mcp 5303
```

Или вызвать скрипт сборки напрямую:

```powershell
.\build.ps1 -Target Windows
```

### Сборка и установка на Android

```powershell
.\build.ps1 -Target AndroidEmulator -AndroidSdkDirectory '<Android SDK>' -JavaSdkDirectory '<JDK 21>'
.\build.ps1 -Target AndroidPhone -AndroidSdkDirectory '<Android SDK>' -JavaSdkDirectory '<JDK 21>'

# Установить последний собранный arm64 APK на явно выбранное устройство ADB
.\install-phone.ps1 -Serial '<adb-serial>'
```

Отладочный APK включает управляемые сборки (`EmbedAssembliesIntoApk=true`) и подписан ключом разработки, а не релизным сертификатом магазина.

### Запуск тестов

```powershell
dotnet run --project tests\NaCBORUI.Designer.Core.Tests\NaCBORUI.Designer.Core.Tests.csproj
dotnet run --project tests\NaCBORUI.Designer.Interaction.Tests\NaCBORUI.Designer.Interaction.Tests.csproj
node --test tests\NaCBORUI.Designer.Interaction.Tests\drag-transport.test.mjs
```

Для read-only проверки живого MCP-хоста (`tools/list`, `get_project_status`, `get_display_frame`) передайте `--live <mcp-url>` проекту `NaCBORUI.Designer.Core.Tests`.

### Упаковка NuGet-пакетов SDK

Авторы плагинов подключают `NaCBORUI.Designer.Abstractions` и `NaCBORUI.Designer.Core` как NuGet-пакеты:

```powershell
.\PackNuGet.ps1 -OutputDir '<local-nuget-feed>'
```

## Опциональный Loopback MCP для внешних агентов (Windows)

Переменная окружения `NACBORUI_DESIGNER_MCP_PORT` (например `5303`; порт `443` запрещён) или ключ `--mcp 5303` у `RunDesigner.cmd` запускают `DesignerExternalMcpServer` после подключения цели в режиме `DirectApi`.

- Работает внутри процесса на чистом C# поверх `SPLA.Mcp.McpHttpServer` (Streamable HTTP по адресу `http://127.0.0.1:5303/mcp`, лимит тела по умолчанию 16 МиБ).
- Использует текущую `DesignerSession`, JS-кодеки `BlazorWebView`, инструменты загруженных плагинов `IDesignerPlugin` и права активного подключения.
- Публикует `get_authoring_instructions` и инструменты авторинга/диагностики цели; вызовы сериализуются с чатом и отклоняются при смене цели до переподключения.

Пример конфигурации клиента (`mcp_config.json`):

```json
{
  "mcpServers": {
    "nacborui_designer": {
      "serverUrl": "http://127.0.0.1:5303/mcp"
    }
  }
}
```

## Структура репозитория

- `src/NaCBORUI.Designer.Abstractions` — контракты `DisplayTargetPreset` и `IDesignerPlugin` без привязки к железу.
- `src/NaCBORUI.Designer.Core` — переносимое ядро `net11.0` (`DesignerSession`, `DesignerExternalMcpServer`, `DesignerPluginLoader`, `CompositeDesignerToolHost`, логика редактирования и Drag/Drop).
- `src/NaCBORUI.Designer.App` — приложение MAUI Blazor Hybrid (`net11.0-windows10.0.19041.0` и `net11.0-android`).
- `tests/` — тесты ядра, взаимодействия и транспорта перетаскивания.
- `agents/` и `docs/` — англоязычные правила для агентов (`agents/`) и двуязычная документация, ADR и живые руководства ([`docs/README.ru.md`](docs/README.ru.md)).
- `RunDesigner.cmd`, `build.ps1`, `install-phone.ps1`, `PackNuGet.ps1` — скрипты сборки, запуска, установки и публикации пакетов.

Код распространяется по лицензии [MIT](LICENSE).
