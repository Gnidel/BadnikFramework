# Adding a character

The character select menu chooses a `PlayerController` scene from the
`CharacterPrefabs` list. Start from the closest existing player prefab rather
than building one from an empty scene; its physics, UI, hitboxes, cameras, and
action nodes are wired together.

Useful references:

- `SonicAssets/Prefabs/Player/player_sonic.tscn`
- `SonicAssets/Prefabs/Player/player_tails.tscn`
- `SonicAssets/Prefabs/Player/player_shadow.tscn`
- `Games/Example game/Levels/MainMenu/main_menu.tscn`

## 1. Create normal and super model scenes

Create a model scene for the normal form and a super form. Each model scene
should use `PlayerSkinController` and have its `AnimationTree` and
`AnimationPlayer` references configured. The animation tree must provide the
states and parameters expected by `PlayerSkinController` and the actions you
enable.

Configure other `PlayerSkinController` references as appropriate, such as the
model meshes, spin and spin-dash meshes, head camera focus, effects, and
character-specific animation actions. The `Models` array lists visual model
nodes that should hide while the spin-ball meshes are visible.

The forms do not have to use separate imported model scenes. Sonic uses
separate normal and super model scenes; Tails and Shadow instance the same
model scene for both forms and customize the super instance. See
`SonicAssets/Models/Sonic/sonic_model.tscn`,
`SonicAssets/Models/Sonic/sonic_super_model.tscn`,
`SonicAssets/Models/Tails/tails_model.tscn`, and
`SonicAssets/Models/Shadow/Shadow_model.tscn`.

## 2. Create the main player prefab

Duplicate the closest complete scene from `SonicAssets/Prefabs/Player/` and
save a new player scene in your game's content folder. Keep the
`PlayerController` root and the established hierarchy, especially
`PlayerControl`, `Input`, `Damage`, `NpcControl`, `Inventory`, and
`PlayerControl/Actions`. These components and their node paths are used by
other framework systems.

On the root `PlayerController`, set:

- `CharacterName` to the character's stable display/save name.
- `CharacterSwapIcon` to the icon used when switching characters in-game.
- `CharacterThemeColor` to the character's UI color.
- `PlayerSkinController` to the normal-form model's `PlayerSkinController`.

Check the copied scene's references to `PlayerInput`, `PlayerInventory`,
`PlayerDamage`, `NpcPartnerControl`, and `RayCast`, and adjust movement and
physics values for the new character.

Instance the normal and super model scenes under the player root. Wire each
model's `PlayerController` and any action, audio, or effect references to this
player. Start with the normal model visible and the super model hidden.

## 3. Configure actions and super transformation

Keep the `PlayerControl/Actions` node and its `PlayerActions` script. The
existing player prefabs show how to configure common actions such as
`ActionJump`, `ActionRoll`, `ActionDash`, `ActionHoming`, `ActionCombat`, and
`ActionGrind`. Other actions, such as boost, quick step, stomp, skate, and gun,
depend on the character's move set.

For each action you use, set its exported `Player`, action-to-action,
animation, hitbox, audio, and effect references. Do not copy node paths
unchanged if you renamed or rearranged their target nodes.

For super transformation, configure the `ActionSuperTransformation` node:

- Set `NormalSkin` and `SuperSkin` to the two model controllers.
- Set the transformation sound and audio players.
- Set `TransformationCameraPathFollow`, `TransformationCameraPoint`, and
  `TransformationCameraLookAt` to nodes in the prefab's transformation camera
  setup.
- Tune `SpeedMultiplier`, `Flying`, `TransformationDuration`, and
  `SwitchModelsAtTransformationTime` for the character.

Ensure both skins have compatible animation-tree state machines: the
transformation action uses the normal skin's playback state machine for the
super skin. If an action implements `IActionUsingHitbox`, include it in the
player's `HitboxControl.ActionsUsingHitbox` list so the shared hitbox is
enabled while that action needs it.

## 4. Add the character to the menu

Open `Games/Example game/Levels/MainMenu/main_menu.tscn`. Add the new player
scene as a packed-scene resource, then append matching entries to the
`CharacterSelector` arrays:

- `CharacterNames`
- `CharacterPrefabs`
- `CharacterIcons`
- `CharacterThemeColors`

Keep the entries at the same index in all four arrays. The name should match
the new prefab's `CharacterName`; the prefab, menu icon, and theme color should
belong to that same character. The menu icon (`CharacterIcons`) is separate
from the in-game swap icon (`CharacterSwapIcon`).

If a stage uses `PlayersManager` without the character-select flow, also add
the prefab to `DefaultPlayablePlayers` in
`SonicAssets/Prefabs/Player/PlayersManager.tscn`. Keep
`DefaultPlayerIdentifiers` aligned with the playable-player list.

## 5. Test the character

Build the C# project and run the example game. Select the new character and
check that it spawns correctly, has the intended menu and swap icons, responds
to input, and plays its core movement animations. Test every configured
action, hitbox-driven attacks, character swapping, and both normal-to-super
and super-to-normal transformation. Also test a stage launched directly if
you added the player to `DefaultPlayablePlayers`.
