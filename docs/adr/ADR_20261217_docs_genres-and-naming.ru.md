# ADR_20261217_docs: Жанры документации, правила именования и двуязычие

[English](ADR_20261217_docs_genres-and-naming.md)

Статус: **принято**

В контексте выделения `NaCBORUIDesigner` из `NaCBORUIforLVGL` с разрозненной документацией внутри `src/` (`Core/README.md`, `App/Interaction/README*.md`, `App/docs/ui-principles.md`, `App/AGENTS.md`, `App/REQUIREMENTS.md`) и непарными языковыми файлами мы решили принять **единый стандарт документации `NaBrIks`** (`agents/documentation.md`) с закрытым списком из пяти зон, чтобы роль, актуальность и двуязычие каждого документа были однозначны по его папке и имени.

## Контекст

После выделения `NaCBORUIDesigner` в самостоятельный репозиторий (`f60757d`, 2026-12-11) документация оставалась распределена по подкаталогам `src/` без единых каталогов `agents/` и `docs/`:
- `src/NaCBORUI.Designer.Core/README.md` существовал только на английском и содержал устаревшие до-выделенческие формулировки (про «встроенные ссылкой» промпты и `ProjectReference`-граф артефактов).
- `src/NaCBORUI.Designer.App/Interaction/README.md` и `README.ru.md` содержали битые пути до выделения (`../../Interaction.Tests/...` и `tools/designer/Interaction.Tests`).
- `src/NaCBORUI.Designer.App/docs/ui-principles.md` хранился только на русском внутри `src/`.
- `src/NaCBORUI.Designer.App/AGENTS.md` и `REQUIREMENTS.md` дублировали корневые инструкции и ссылались на отсутствовавшие в корне правила приёмки авторинга, а `AGENTS.md` упоминал прежнее имя `NaSDeck` вместо `NaFlexDeck`.
- В репозитории отсутствовали каталог `agents/`, индекс `docs/README(.ru).md` и журнал решений `docs/adr/`.

Организация `NaBrIks` приняла общий стандарт документации публичных репозиториев (`.github/docs/documentation-standard.ru.md`), разделяющий агентские правила (`agents/*.md`, только на английском) и двуязычную документацию для людей (`docs/`).

## Решение

1. **Разделение документов по времени жизни (жанрам) одновременно папкой и префиксом ([`agents/documentation.md`](../../agents/documentation.md)):**
   - `agents/*.md` — обязательные правила для агентов, совпадающие с текущим кодом `.NET 11` (**только на английском**).
   - `docs/adr/ADR_YYYYMMDD_<zone>_<short-name>(.ru).md` — **неизменяемые** записи архитектурных решений; при изменении решения создаётся новый `ADR_`, а в старом добавляется одна строка `Заменено на ADR_...`.
   - `docs/plans/PLAN_YYYYMMDD_<zone>_<short-name>(.ru).md` — рабочие планы со статусом (`в работе` / `закрыт`).
   - `docs/ideas/IDEA_YYYYMMDD_<zone>_<short-name>(.ru).md` — ранние идеи и заметки.
   - `docs/reviews/REVIEW_YYYYMMDD_<zone>_<short-name>(.ru).md` — **неизменяемые** аудиты и срезы проверок.
   - `docs/readme_<topic>(.ru).md` — живые руководства пользователя и разработчика с индексом в `docs/README(.ru).md`.
   - При коллизии за один день добавляется суффикс `-2`, `-3` (`YYYYMMDD-2`) с проверкой по `git log --all`. Слово `DESIGN` в именах файлов и жанрах не используется.
2. **Закрытый список зон (`<zone>`):** `abstractions`, `core`, `app`, `build`, `docs`.
3. **Перенос разрозненной документации из `src/` через `git mv`:**
   - Перенос `src/NaCBORUI.Designer.Core/README.md` → [`docs/readme_core.md`](../readme_core.md) (в паре с [`readme_core.ru.md`](../readme_core.ru.md)).
   - Перенос `src/NaCBORUI.Designer.App/Interaction/README*.md` → [`docs/readme_interaction.md`](../readme_interaction.md) + [`.ru.md`](../readme_interaction.ru.md).
   - Перенос `src/NaCBORUI.Designer.App/docs/ui-principles.md` → [`docs/readme_ui_principles.ru.md`](../readme_ui_principles.ru.md) (в паре с [`readme_ui_principles.md`](../readme_ui_principles.md)).
   - Перенос действующих правил из `src/NaCBORUI.Designer.App/AGENTS.md` и `REQUIREMENTS.md` в корневой `agents/` (включая правила приёмки авторинга в `agents/authoring.md`), замена упоминаний `NaSDeck` на `NaFlexDeck` в документации и удаление дублей внутри `src/`.
4. **Обязательное двуязычие и публичная гигиена:** каждый документ в `docs/` имеет пару `<stem>.md` (EN) и `<stem>.ru.md` (RU) со взаимными ссылками в шапке. В документации запрещены локальные пути разработчика, реальные аппаратные ID, топология сети и учётные данные.

## Последствия

- Агенты и разработчики работают с единым англоязычным сводом правил в `agents/` и двуязычным деревом руководств и ADR в `docs/` с сохранением истории `git mv`.
- Все внутренние ссылки ведут к реальным файлам внутри репозитория без до-выделенческих путей `NaCBORUIforLVGL`.
- **Цена:** при добавлении или обновлении документации в `docs/` необходимо синхронно поддерживать версии `.md` и `.ru.md` и проверять коллизии дат по `git log --all`.

## Отвергнутые варианты

- **Оставить вложенные `README.md`, `AGENTS.md`, `REQUIREMENTS.md` и одноязычный `docs/` внутри `src/`:** отвергнуто — руководства остаются разбросаны по подпроектам без языкового паритета и расходятся со стандартом `NaBrIks`.
- **Ввести дробный список из 7 зон (`plugins`, `interaction`, `mcp`, ...):** отвергнуто в пользу пяти зон по проектам решения (`abstractions`, `core`, `app`, `build`, `docs`), чтобы выбор зоны при создании ADR, планов и ревью был однозначен.
- **Оставить файлы-заглушки по старым путям в `src/`:** отвергнуто — заглушки дублируют навигацию и устаревают, тогда как корневые `README(.ru).md` и `docs/README(.ru).md` прямо ссылаются на `docs/readme_*`.
