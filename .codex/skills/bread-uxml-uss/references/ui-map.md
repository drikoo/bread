# Bread UI Toolkit notes

## Paths
- Runtime UXML/USS live in `Assets/UI`; shared templates sit alongside their USS.
- Resources-loaded UI is in `Assets/Resources/UI` (e.g., `FoodLabelItem`).
- Keep the schema hint: `xsi:noNamespaceSchemaLocation="../../UIElementsSchema/UIElements.xsd"`.
- Shared pixel font: `project://database/Assets/UI/fusion-pixel-10px-monospaced-zh_hans.otf`.

## Templates
- `TopBar` (`TopBar.uxml`/`TopBar.uss`): names `backBtn`, `title`, `pointsLabel`; template instances `topbar-newGame`, `topbar-team`, `topbar-lucky`.
- `ArmorSlot` (`ArmorSlot.uxml`): classes `armor-slot`, `armor-slot-image`, `armor-slot-name`, `armor-slot-close`.
- `TeamListItem` (`TeamListItem.uxml`): names `team-image`, `team-name`; class `member-list-item`.
- `FoodLabelItem` (`Assets/Resources/UI/FoodLabelItem.uxml`): names `foodLabelName`, `foodLabelIcon`, `foodLabelDesc`; root name `foodLabelItem`; class `food-label-item`.

## Name hooks used by scripts
- Main sections toggled in `TitleController`: `mainTitle`, `stageSelect`, `team-manage`, `luckyMachine`.
- Buttons: `newGameBtn`, `teamManageBtn`, `quitBtn`, `goToLuckyDraw`, `backBtn` (inside each `TopBar`).
- Top bar labels read as `title`; keep these names inside `TopBar`.
- Team/manage data bindings: `characterName`, `characterJob`, `attrAP`, `attrHP`, `attrSP`, `attrAttack`, `attrAgile`, `attrDefense`, `attrLuck`.
- Lists and containers: class `sidebar-scroll` (ScrollView), `armor-list` container with children class `armor-slot`; close buttons class `armor-slot-close`.
- Lucky machine root: `lucky-machine` VisualElement.

## Patterns to preserve
- Sections are shown/hidden via `style.display`; default hidden sections use `display: none` in USS (see `Title.uss`).
- Resource URIs use `project://database/...` with optional `?fileID=...#tag`; keep this form for textures and fonts.
- Prefer classes for styling; use `name` only when a script must query an element.
- Flex layouts dominate; set `flex-direction` explicitly on new containers to avoid surprises.
