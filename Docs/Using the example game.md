# Using the example game

The repository contains both shared framework code and a complete example
game. The example demonstrates how stages, menus, hubs, and gameplay systems
are assembled; it is also the best source of working scene examples.

## Where to look

- `Games/Example game/Levels/`: example stages, hub, menu, and special stages.
- `Games/Example game/Levels/EmptyStage/EmptyStage.tscn`: minimal stage
  starting point.
- `Games/Example game/Levels/TestLevel/TestStage.tscn`: map and feature
  demonstrations.
- `Scripts/`: shared framework systems and gameplay scripts.
- `Prefabs/`: reusable generic UI, trigger, and interactable scenes.
- `SonicAssets/`: framework Sonic-themed prefabs and assets. Review the
  repository's asset restrictions and license notes before reuse or
  redistribution.

## Adapt it for a game

1. Open and run the project as described in
   [Getting started](Getting%20started.md).
2. Duplicate the empty stage into a suitable project folder and build on the
   copy. See [How to add a new stage](How%20to%20add%20a%20new%20stage.md).
3. Add the stage to the menu and progression as described in
   [Stage progression](Stage%20progression.md).
4. Keep game-specific scenes and assets organized separately from shared
   scripts and reusable framework prefabs. For example, add another folder
   under `Games/` for your own game content.
5. Before removing example scenes or assets, check for references from the
   configured main scene, menu, and other scenes. Godot scenes refer to
   resources by project paths, so moving or deleting a referenced file can
   break those scenes.

The example project may contain Sonic-related assets. The README and
`LICENCE.md` describe restrictions; remove or replace assets that you are not
permitted to use in your own project.
