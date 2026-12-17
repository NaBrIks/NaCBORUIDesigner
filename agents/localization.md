# NaCBORUIDesigner Localization Rules

> **Authoritative (`STOP`):** Governs all UI text, `.resx` resources, status strings, and prompt languages in `src/NaCBORUI.Designer.App/` and `src/NaCBORUI.Designer.Core/`.

1. **Bilingual `EN` / `RU` UI via `.resx` (`Services/UiText.cs`):**
   - `UiText` reads the selected language from `Preferences` (`nacborui.designer.language`, defaulting to `"ru"`) and switches between `"en"` and `"ru"`.
   - Localized UI strings live in `src/NaCBORUI.Designer.App/Resources/Strings.resx` (English values) and `src/NaCBORUI.Designer.App/Resources/Strings.ru.resx` (Russian values), accessed via `T["..."]`, `T.Format(...)`, and `T.Status(...)`.
2. **Resource key parity:**
   - Keep `Strings.resx` and `Strings.ru.resx` synchronized whenever adding, renaming, or removing UI labels, tooltips, diagnostics, or user-facing error/status strings.
   - Do not introduce new hardcoded user-facing prose in Razor components without `.resx` entries.
3. **Passive language switching:**
   - Changing the language in `Settings -> Language` (`SettingsPanel.razor`) updates `UiText` immediately without resetting drafts, attachments, chat history, active device connection, target project edits, or `LayoutDiagnostics` state.
4. **Preserve user data & external identifiers:**
   - Never translate user-authored screen/node/connection names, catalog paths, tool names, binding expressions, or raw device/protocol error payloads.
5. **LLM prompts stay English:**
   - Shared authoring instructions (`NaCBORUIAuthoringPrompts.ReadCombinedEnglishPrompts()`) and plugin addenda (`IDesignerPlugin.GetSystemPromptAddendum()`) remain English so model tool-calling and `get_authoring_instructions` match the target contract across languages.
