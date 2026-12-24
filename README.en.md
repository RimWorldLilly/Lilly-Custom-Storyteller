# Lilly Custom Storyteller

A custom incident scheduler for RimWorld 1.7.

## Implemented
- Add incidents by IncidentDef defName in Mod Options
- Initial delay, repeat interval and repeat count (0 means unlimited)
- Minimum days since settlement and minimum free colonist count
- Save per-save successful run count and next fire tick
- Reset schedule progress

Add a schedule in Mod Options and enter an IncidentDef defName such as `RaidEnemy`. Events target the first player-home map and must pass the incident worker's normal execution checks.

## Limitations
This initial version does not yet provide generic XML editing for all StorytellerDef/StorytellerCompProperties, arbitrary C# property editing, nested condition groups, probability curves or preset import/export. In-game validation remains necessary.