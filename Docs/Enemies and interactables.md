# Enemies and interactables

Start from an existing prefab whenever possible. Prefabs already contain the
scripts, collision objects, signal connections, and visual resources expected
by their behavior.

## Place and tune an existing object

1. Browse `SonicAssets/Prefabs/Enemies/` for an enemy or
   `SonicAssets/Prefabs/Interactables/` for an interactable.
   Reusable generic triggers and interactables are also in `Prefabs/`.
2. Instance the prefab in the stage and position it.
3. Adjust its exported properties on the instance in the Inspector.
4. Run the stage and test collision, damage, and behavior in context.

Object names commonly use tags such as `[enemy]`, `[Interactable]`, and
`[Item]`. The tag is a naming convention to make stage trees easier to scan.

## Create a new enemy from a prefab

Duplicate the closest matching enemy scene into a suitable project content
folder, then customize the copy. Avoid editing a shared prefab when a change
should apply to only one stage or game.

The enemy root commonly uses `EnemyControl`. Its node references and combat
components must match the new scene tree. Check the existing scene's
`RigidBody`, `MeshInstance`, `Hitbox`, `Hurtbox`, and `HomingTarget`
assignments; enemies with scripted behavior may also use an
`EnemyBehaviorManager`. Preserve and adapt its collision shapes, layers,
masks, and signal connections when replacing parts.

When adjusting exported health or damage properties, test both successful
hits and defeat behavior. Check that homing targets, hitboxes, death effects,
and any behavior scripts still reference valid nodes.

## Create a new interactable

Look for a prefab with similar activation behavior first. For example,
`[interactable]_spring_red.tscn` uses an area, collision shape, and a connected
`body_entered` signal. Triggers are grouped under `Prefabs/Triggers/`.

If creating a new scene, make its activation condition explicit and verify
that its collision layer and mask detect the intended bodies. For a scripted
area, check the signal connection and target method. Add a homing target only
when the object should be targetable by a homing attack.

## Test in the stage

Use `Games/Example game/Levels/TestLevel/TestStage.tscn` as a feature reference.
Test the object with the player, at different approach angles, and after
restarting the scene. Check the remote scene tree and debugger for missing
node references or script errors.
