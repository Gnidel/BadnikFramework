# How to add a new stage

The example game's stages are in `Games/Example game/Levels/`. Use
`EmptyStage.tscn` as a starting point and `TestStage.tscn` as a reference for
more advanced setup.

## 1. Prepare terrain

Create or import a terrain model into the project. For each mesh that needs
collision, open the model's Import settings, enable physics generation for the
mesh, and choose a trimesh collision shape where appropriate. Reimport the
model, then verify collision in the editor. Use simpler collision geometry
where possible for performance.

## 2. Create the stage scene

Duplicate `Games/Example game/Levels/EmptyStage/EmptyStage.tscn` and save the
new scene inside the project. Open it and add the terrain. The template
includes `StageData`, `PlayersManager`, a `Goal Ring`, and example items;
position the player manager and remove or reposition anything you do not need.

## 3. Configure `StageData`

Set `StageZoneName` and `StageActName` for the title card. Set `StageMusic` and
the stage's ranking settings as needed. Give `StageUniqueIdentifier` a unique,
stable value: this identifier is used for save data and must match wherever
the stage is referenced for unlocking or menu display.

## 4. Configure the `Goal Ring`

Set `NextLevel` to the next scene's resource path. In Godot, right-click the
target scene and choose **Copy Path** to get that path. The destination can be
another stage or a scene such as a menu or cutscene.

To unlock another stage when this one is completed, add that stage's
`StageUniqueIdentifier` to `StagesToUnlock`.

## 5. Add the stage to the example game's menu

Open `Games/Example game/Levels/MainMenu/main_menu.tscn`. Under `StagesData`,
add a child node with the `MainMenuStagesData` script and set:

- `StageUniqueIdentifier` to the same value as the stage's `StageData`.
- `ScenePath` to the stage scene's resource path.
- `StageName` and `ActName` to the labels to show in the menu.
- `UnlockedByDefault` if players should be able to select it from a new save.

Set the icon and other options if needed. If you change a stage identifier
later, update its menu entry and every unlock reference as well.

## 6. Optional: add map support

Instance `res://Prefabs/Menus/Map/map_system.tscn` in the stage. Assign a baked
map texture to `MapTerrain` and set `MapBorders` to the matching world-space
X/Z bounds. Add `MapUIIcon` instances for points of interest. Set `IsTracked`
on icons that should remain visible at the minimap edge when outside its
range. Set `FastTravelPoint` only for icons that should support fast travel.
For detailed map baking and configuration steps, see
[Map and minimap](Map%20and%20minimap.md).

## Further examples

Useful scene objects are often labeled `[Interactable]`, `[Enemy]`, or
`[Item]`. See `Games/Example game/Levels/TestLevel/TestStage.tscn` for examples
of map setup and other stage features.