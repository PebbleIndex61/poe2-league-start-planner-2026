# Developer Notes

## Scope

PoE 2 League Start Planner is a read-only planner for the first hours of a new league.
It covers the starter build browser and the act checklist, and it stops there.
Endgame maps, boss strategies and crafting plans are outside the scope of this tool.

## Build browser

The build browser lists community starter builds for Shadow, Duelist and the older
classes. Each entry stores the class, the playstyle, the complexity, the budget,
the key gems and a short note.

Builds are stored in `BuildBrowser.GetBuilds()`. The class filter is built from the
class names in the list, so a new class appears in the filter without extra code.

## Leveling checklist

`LevelingGuide.GetChecklist(buildName)` returns the act checklist for a build.
The default checklist follows the usual league start flow:

- Act 1: first gems from the early quests and the level 4 support gem from the vendor.
- Act 2: key vendors for movement and aura gems, plus a resistance ring.
- Act 3: main skill switch, resistance cap and a passive tree check.

The notes in the checklist are community data. They describe the common route, not
a fixed route that every player must follow.

## Updating after a patch

1. Read the patch notes for gem, vendor and quest changes.
2. Update the affected entry in `BuildBrowser.GetBuilds()`.
3. Update the act steps in `LevelingGuide.GetChecklist()` when the route changes.
4. Add the change to `CHANGELOG.md`.
5. Keep the `TODO` markers in place for builds that still need a full checklist.

## Limitations

The planner does not replace Path of Building. It has no damage numbers, no passive
tree import, no item crafting and no trade price lookup. Patch changes can move a gem
or a vendor, and a build that was strong at release can fall out of favour later.
Use the planner as a reference for the first acts, then switch to a full build tool.

## Data policy

The repository ships no API keys, no account names and no personal data.
The planner never reads game memory and never connects to a game service.
