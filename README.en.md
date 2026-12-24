# Lilly Custom Storyteller

A RimWorld 1.7 custom storyteller and incident scheduler.

## Features
- Create a separate custom StorytellerDef based on an existing storyteller.
- Show the clone in the new-game storyteller selection screen.
- Edit the clone's display label and visibility.
- Clone the source storyteller's component object graph so edits can be isolated.
- Schedule IncidentDef events with start delay, interval, repeat count, and settlement conditions.
- Persist per-save incident schedule progress.

## Create a custom storyteller
Open Mod Options, choose **Clone existing storyteller**, and select a source storyteller. The mod registers a separate StorytellerDef based on that source. Change the clone's label or whether it appears in the storyteller selection screen. Select it when starting a new game.

Profiles are stored in Mod Settings and registered into DefDatabase at game startup. The source Def is not modified.

## Current limitations
- The clone creation foundation is implemented; the generic editor for all StorytellerCompProperties fields is still pending.
- Some XML values require dedicated UI or implementation, especially complex objects, custom types, and settings whose behavior is implemented in code.
- Existing saves are not automatically switched to the clone. Select the clone when starting a new game.
- In-game RimWorld 1.7 load, selection, and save/load tests remain necessary.


## Storyteller settings editor
The profile editor discovers scalar fields on the cloned StorytellerDef and its StorytellerCompProperties. It currently supports booleans, integer/floating-point values, strings, enums, and Def references. Overrides are saved per profile and reapplied when the clone is registered. Lists, curves, nested objects, condition builders, advanced MTB/chance controls, and presets remain planned work.
