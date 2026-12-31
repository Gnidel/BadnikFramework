# Stage progression

Stage names are for display. Progression and saved completion data use
`StageUniqueIdentifier`, so treat each identifier as a stable key.

## Connect a stage to the menu

In the example game's `main_menu.tscn`, add a child under `StagesData` with the
`MainMenuStagesData` script. Set:

- `StageUniqueIdentifier` to the same value as the scene's `StageData`.
- `ScenePath` to the stage scene's `res://` path.
- `StageName` and `ActName` to the labels shown in the menu.
- `UnlockedByDefault` if a new save should be able to select it immediately.

The menu entry also supports an icon, ranking options, red-ring display, and
stage style. See the existing entries in
`Games/Example game/Levels/MainMenu/main_menu.tscn`.

## Unlock a stage after completing another

Set the completing stage's Goal Ring `NextLevel` to the destination scene
path. Add the destination stage's identifier to the Goal Ring's
`StagesToUnlock` list. The destination identifier must exactly match its
`StageData` and menu entry.

Repeat this for each step in a linear sequence. For example, the Disco Hill
stages in the example game link their identifiers through their Goal Rings.

## Configure a hub stage gate

For an entrance in a hub, configure the gate's:

- `StageUniqueIdentifier` to the destination stage's identifier.
- `NextStagePath` to the destination scene path.
- `UnlockedByDefault` if the gate should be available on a new save.
- `MapIcon` if the entrance should appear as a point of interest on the map.

Stage gates can also be configured to require items. Check the `UnlockedWithItems`,
`RequiredItems`, and `ConsumeItems` properties when using that flow.

## Check the whole route

After changing identifiers or paths, verify all references together:

1. The source scene has a Goal Ring with the intended `NextLevel`.
2. Its `StagesToUnlock` includes the destination identifier, if completion
   should unlock that stage.
3. The destination's `StageData` and menu entry use the same identifier.
4. Any hub gate to that stage uses the same identifier and correct scene path.

Changing an identifier can disconnect existing saved progress from the stage.
If you rename one, update every menu entry, gate, and unlock reference.

For scene creation and `StageData` setup, see
[How to add a new stage](How%20to%20add%20a%20new%20stage.md).
