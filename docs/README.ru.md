# Документация NaCBORUIDesigner

[English](README.md) · [Главный README](../README.ru.md) · [Лицензия (MIT)](../LICENSE)

У английской и русской версий документа общее базовое имя: `<stem>.md` (EN) и `<stem>.ru.md` (RU). Правила жанров, закрытого списка `<zone>` и именования — в [`agents/documentation.md`](../agents/documentation.md).

## Живые руководства (`readme_*`)

- **Архитектура Core и интеграция SPLA/MCP:** [RU](readme_core.ru.md) · [EN](readme_core.md)
- **Контракт перетаскивания и выбора (Drag/Drop):** [RU](readme_interaction.ru.md) · [EN](readme_interaction.md)
- **Обязательные принципы интерфейса:** [RU](readme_ui_principles.ru.md) · [EN](readme_ui_principles.md)

## Архитектурные решения (`adr/`)

Неизменяемые записи о принятых решениях и отвергнутых альтернативах:
- [`ADR_20261217_docs_genres-and-naming`](adr/ADR_20261217_docs_genres-and-naming.ru.md) · [EN](adr/ADR_20261217_docs_genres-and-naming.md)

## Планы (`plans/`), идеи (`ideas/`) и ревью (`reviews/`)

Датированные записи в `docs/plans/`, `docs/ideas/` и `docs/reviews/` используют формат `GENRE_YYYYMMDD_<zone>_<short-name>.md` + `.ru.md` (зоны: `abstractions`, `core`, `app`, `build`, `docs`). Активных или исторических планов, идей и ревью в этом репозитории пока нет.

## Правила для агентов (`agents/`, только EN)

- [`documentation.md`](../agents/documentation.md) · [`architecture.md`](../agents/architecture.md) · [`ui-principles.md`](../agents/ui-principles.md) · [`localization.md`](../agents/localization.md) · [`authoring.md`](../agents/authoring.md) · [`packaging.md`](../agents/packaging.md)
