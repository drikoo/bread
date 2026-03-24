---
name: bread-uxml-uss
description: Unity UI Toolkit (UXML/USS) workflows for the Bread project at C:/Users/Camoc/Desktop/bread/bread. Use when creating or editing UXML/USS under Assets/UI or Assets/Resources/UI, wiring elements to C# controllers (TitleController, LuckyMachineController), or adjusting shared templates/styles without breaking existing name hooks.
---

# Bread UXML/USS

## Overview
Project-specific helper for Unity UI Toolkit files. Use this skill whenever updating layout, styling, templates, or UI-element names in the Bread project so existing C# queries keep working.

## Quick start
- Open the relevant UXML in `Assets/UI` or `Assets/Resources/UI`; keep the schema hint intact.
- Link or adjust USS via `<Style src="project://database/Assets/UI/<file>.uss" />` (or the matching Resources path).
- Before renaming anything, load `references/ui-map.md` to see the names/classes that scripts already rely on.
- Prefer class selectors for styling; reserve `name` for elements that C# needs to query.

## Guardrails (do these before committing a change)
- Do not rename IDs/names listed in `references/ui-map.md` without updating the matching C# (`TitleController`, `LuckyMachineController`, etc.).
- Preserve template wiring: `TopBar`, `ArmorSlot`, `TeamListItem`, `FoodLabelItem` are instantiated via `<ui:Template>` + `<ui:Instance>`.
- Keep resource URIs in `project://database/...` form, including `?fileID=...#tag` fragments when present.
- Maintain the shared pixel font on top-level containers when adding new screens.

## Layout edits (UXML)
- Set `flex-direction` explicitly on new containers; the project relies on flex layouts for rows/columns.
- Use `name` for runtime lookups (`root.Q`) and `class` for styling. Avoid inline `style` unless it is a one-off override.
- When adding a new section to Title, follow the existing pattern: wrap in a named `VisualElement`, default it to `display: none` in USS, and toggle with `style.display` in the controller.
- Reuse existing templates instead of duplicating markup: `<ui:Template name="TopBar" ...>` then `<ui:Instance template="TopBar" name="<context>-topbar" />`.

## Styling (USS)
- Keep selectors tight: prefer `.class` or `VisualElement.class` over element IDs where possible.
- Use the shared font declaration on high-level containers: `-unity-font-definition: url("project://database/Assets/UI/fusion-pixel-10px-monospaced-zh_hans.otf");`.
- For images/textures, use `background-image: url("project://database/Assets/Texture/<file>.png?...")` and set `-unity-background-scale-mode` / `background-size` as needed.
- Hover/disabled states: follow existing patterns (`.spin-button:hover`, `.spin-button:disabled`) to keep behavior consistent.
- Unity UI Toolkit does not support `gap` or `font-weight`; avoid them in all USS. Use margins/padding and default font weight instead.
- Rectangular elements should stay square-cornered with no borders—remove `border-*` unless a specific visual is required and already used elsewhere.

## Show/hide behavior
- Title screens switch via `style.display = DisplayStyle.None/Flex`; ensure new sections start hidden in USS (`display: none`) and are unhidden via code.
- If adding buttons that navigate between sections, wire them in the controller and stop ongoing effects (`LuckyMachineController.StopSpinning()` pattern).

## References
- `references/ui-map.md`: names/classes that scripts depend on, template locations, resource URI patterns. Load this before structural or naming changes.
