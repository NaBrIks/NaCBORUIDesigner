# Ядро Designer на базе SPLA

[English](readme_core.md) · [Документация](README.ru.md)

Модуль `NaCBORUI.Designer.Core` (`net11.0`) объединяет готовые NuGet-пакеты `SPLA.*`, `NaCBORUI.Codecs` и `Markdig`. Он не содержит собственного транспорта HTTP/SSE/OpenAI, JSON-RPC-клиента, декодера вызовов инструментов или цикла агента. Внешние библиотеки подключаются через `<PackageReference>` в [`Directory.Packages.props`](../Directory.Packages.props); исходники движка в этот репозиторий не копируются.

## Композиция SPLA и границы ответственности

- **Диалог и оркестрация:** `DesignerSession` использует `Conversation`, `ConversationOrchestrator`, `LlmPipelineBlueprint` / `ProviderClientResolver`, `OpenAiCompatibleClient` и `OpenRouterProvider` из `SPLA`, а также `McpServerSession` / `HttpTransport` и `McpProxyTool`.
- **Адаптация инструментов (`McpToolHostAdapter`, `DirectDesignerToolHost`, `CompositeDesignerToolHost`):** публикует полный обнаруженный каталог инструментов цели вместе с инструментами `IToolHost` от загруженных плагинов `IDesignerPlugin`. Вторая фильтрация пространств имён или белый список инструментов здесь не ведутся; имена источников следуют стандартным префиксам SPLA, `ToolModeFilter` применяет режим `Edit`, а сама цель контролирует права доступа.
- **Отсутствие побочных служб Runtime:** клиент не поднимает файловые/shell-инструменты SPLA Runtime, блокировки проектов, ASP.NET-хост или зависимость от Windows DPAPI.
- **История, вложения и промпты:**
  - `DesignerSession` хранит текущий диалог в памяти внутри `Conversation` SPLA; межсессионный архив чатов не сохраняется.
  - Изображения передаются через нативные data URL `ImageAttachment` в SPLA. Картинки из ответов инструментов декодируются SPLA по политике `ToolImagesMode.Last`; пользовательские референсы сохраняются в истории. Бинарные документы и аудио не подменяются изображениями.
  - Базовые инструкции авторинга на английском считываются из `NaCBORUIAuthoringPrompts.ReadCombinedEnglishPrompts()` в пакете `NaCBORUI.Codecs` и при наличии дополняются через `IDesignerPlugin.GetSystemPromptAddendum()`.
- **Очередь, отмена и редактирование секретов:**
  - `DesignerSession.Queue` использует `ChatInbox` из SPLA (`MaxPendingPrompts = 8`, лимит URL изображений `MaxPendingImageUrlCharacters = 16 МиБ` символов). Отмена прерывает активный запрос SPLA, ставит автопробуждение очереди на паузу (`QueuePaused`) с сохранением ожидающих пользовательских сообщений и усекает незавершённый шаг через `TruncateTo`; уже выполненные на устройстве операции автоматически не откатываются.
  - `NewChat()` очищает только локальную историю и очередь, не заменяя и не сохраняя проект на устройстве.
  - UI читает `Messages`, `PendingMessages`, `LiveText`, `LiveReasoning`, `Status`, `IsBusy`, `LastError`, `Log`, `Tools`, `Usage` и `Preview`. Событие `Changed` может приходить из рабочего потока, поэтому оболочка MAUI переводит обновление интерфейса на диспетчер UI.
  - `Options.ApiKey` хранится только в памяти (оболочка сохраняет его в системном `SecureStorage`) и маскируется в `LastError` и `Log`. Журнал содержит имена инструментов и краткие итоги без base64-кадров и секретов.

## Режимы подключения, редактирование, плагины и Loopback MCP

- **Режимы подключения (`DesignerConnectionMode`):**
  - `DirectApi` *(по умолчанию)*: запускает JS-кодеки `NaCBORUI.Codecs` внутри внедрённого `IDesignerDirectBridge` (`BrowserToolsBridge`) и обменивается компактным CBOR по HTTP/WS.
  - `NativeMcp` и `ProxyMcp`: подключаются через Streamable HTTP MCP-клиент SPLA (`McpServerSession`) к явному `/mcp` URL цели или прокси без запуска фоновых процессов.
  - `UsbPreview` *(Windows)*: прямой последовательный USB-канал (`COM*`) поверх `IDesignerDirectBridge` для компактных устройств вроде LilyGO T-Display-S3.
- **Структурированное редактирование и каталог данных:** `DesignerProjectDocument`, `DesignerPropertyCatalog`, `DesignerSession.Editing`, `DesignerSession.DataCatalog` и `DesignerSession.LayoutDebug` реализуют явные операции чтения, проверки, предпросмотра и сохранения (last-writer-wins по текущей ревизии цели), постраничное чтение источников/полей каталога и диагностику разметки без механизмов слияния и блокировок.
- **Плагины (`DesignerPluginLoader`, `DesignerPluginRegistry`):** на десктопе Windows `DesignerPluginLoader` сканирует `*.DesignerPlugin.dll` в изолированных `AssemblyLoadContext` из `NACBORUI_DESIGNER_PLUGINS_DIR`, `<AppBase>\plugins` и `%LOCALAPPDATA%\NaCBORUIDesigner\plugins`, разделяя контрактные сборки хоста. На Android и в собственных хостах плагины `IDesignerPlugin` регистрируются статически через DI.
- **Опциональный внешний MCP-эндпоинт (Windows):** при заданной переменной `NACBORUI_DESIGNER_MCP_PORT` (порт `443` запрещён) и активном подключении `DirectApi` запускается `DesignerExternalMcpServer` (`SPLA.Mcp.McpHttpServer`, чистый C# на `http://127.0.0.1:<port>/mcp`). Он публикует `get_authoring_instructions`, инструменты `DirectApi` и инструменты плагинов, сериализуется с чатом и отклоняет вызовы после смены цели.

## Сборка и проверка

Из корня репозитория:

```powershell
dotnet run --project tests\NaCBORUI.Designer.Core.Tests\NaCBORUI.Designer.Core.Tests.csproj
```

Выходные файлы сборки автоматически направляются через [`Directory.Build.props`](../Directory.Build.props) в `..\local\builds\NaCBORUIDesigner` (если рядом существует каталог `..\local`) либо в `.artifacts\` внутри репозитория.

- Тестовый проект использует `HttpMessageHandler` в памяти и встроенный loopback-тест `DesignerExternalMcpServer` для проверки реального кода HTTP/MCP/OpenAI из SPLA, каталога моделей, мультимодальной сериализации, циклов инструментов, очереди FIFO / Stop / Resume, учёта токенов, снимков редактирования, расширений плагинов и маскирования API-ключа.
- `NaCBORUI.Designer.Core` ориентирован на переносимый `net11.0`. Успешная компиляция под Windows не доказывает работу Android AOT/trimming и физического подключения — их проверяет проект [`NaCBORUI.Designer.App`](../src/NaCBORUI.Designer.App/NaCBORUI.Designer.App.csproj).
- Для явно запрошенной read-only проверки запущенного MCP-хоста передайте `--live <actual-mcp-url>`: выполняются только обнаружение каталога, `get_project_status`, `get_ui_reference` и `get_display_frame`, без вызовов LLM и изменений цели.
