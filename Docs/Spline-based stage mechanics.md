# Spline-based stage mechanics

Several stage systems use a `Path3D` and its `Curve3D`, but they use that
curve for different purposes. A grind rail follows it as a rail; an autorun or
2D path trigger constrains player movement to it; a Lost World gravity field
uses it to calculate the gravity direction. Start from the matching prefab
rather than treating these systems as interchangeable.

## Author curves with Badnik Framework Extras

The project enables `res://addons/badnikframeworkextras/plugin.cfg` by default.
If the tools are not visible, enable **BadnikFrameworkExtras** in the Godot
project's plugin settings. In the 3D editor, select a `Path3D` in the scene
tree; the **BF Curve tools** menu is available when a path is selected.

The menu provides:

- **Place Objects**: convert the selected path to a grind rail or autorun
  section; place rings; make spring, boost-pad, or dash-ring chains at 1x to 5x
  scale.
- **Generate Curve**: generate a loop or corkscrew curve.
- **Curve Operations**: flatten, reverse, resample, or simplify the curve.

These editor actions use Godot's undo history. Review the selected path and
generated children before saving. For grind rails, the editor settings include
whether to generate a visible rail mesh and its color; the hitbox is generated
separately.

## Grind rails

For a hand-authored rail, instance
`res://Prefabs/Interactables/[interactable]_grind_rail.tscn`. Alternatively,
create and shape a `Path3D`, select it, then use **BF Curve tools > Place
Objects > Convert to grind rail**.

The resulting `GrindRail` uses the curve as the rail centerline. Its generated
area and collision mesh detect the player and start grinding. If generated,
the visible mesh is only a visual guide; it is separate from the grind
hitbox. Keep the curve and collision geometry aligned, and test the full rail
at speed. Set `Loop` on the rail only when the player should wrap around its
ends.

The framework also has an invisible rail prefab at
`res://Prefabs/Interactables/[interactable]_grind_rail_invisible.tscn`. Use it
when the rail should have collision but no visible CSG rail mesh. It's useful
when you have visual rail mesh from the level itself.

## Automated path sections

To turn a path into a guided autorun section, select a `Path3D` and use
**BF Curve tools > Place Objects > Convert to autorun**. The tool adds a
spline trigger and a generated collision volume along the curve. When a
player enters, the trigger assigns that path to the player's spline movement.

The generated trigger starts with a `ReleaseOnDistanceFromPath` of 20. Adjust
it to suit the section and its curve; the player leaves spline movement after
moving farther away than the configured distance. `SpeedLimit` and its
minimum/maximum values can also be used to constrain speed. Add camera triggers
or gameplay objects separately where the section needs them.

For a reusable starting scene, instance
`res://Prefabs/Interactables/[interactable]_autorun_path.tscn`. An autorun
path does not automatically make the controls 2D; configure 2D mode
separately if that is part of the design.

## Lost World gravity fields

Instance `res://Prefabs/Triggers/[trigger]_lost_world_gravity_trigger.tscn`.
The trigger's `CollisionShape3D` defines the volume in which gravity applies;
its `Path` reference points to the child `Path3D` that defines the field's
shape. Adjust both the curve and the area shape to cover the intended space.

Choose the gravity `Mode` to control how gravity relates to the curve:

- `TOWARDS`: pull toward the nearest point on the curve.
- `AGAINST`: push away from the nearest point on the curve.
- `UPVECTOR`: use the curve's sampled up direction.
- `LAST_STEP`: use the player's most recent ground normal.
- `CONST_DIR`: use the `ConstDir` vector instead of the curve.

The curve is required for the first four modes; `CONST_DIR` uses `ConstDir`.
`IgnoreExit` controls whether leaving the area resets the player's gravity to
the default direction. Test entry, movement within the field, and exit,
especially where fields meet. `Games/Example game/Levels/TestLevel/TestStage.tscn`
and `Games/Example game/Levels/DiscoHill/DiscoHill2.tscn` show several modes.

## 2D paths and spline movement

There are two related but distinct tools:

- `Spline2DTrigger` assigns its `Path` to a player's spline movement. It can
  constrain movement to a curve, optionally turn on 2D controls with
  `TwoDimensionalMode`, and configure release and speed-limit behavior.
- `TwoDimensionalTrigger` changes the player's 2D control plane without
  assigning a movement path.

For a full 2D path section, use
`res://Prefabs/Triggers/[trigger]2d_path_trigger.tscn`. For a path that
constrains movement without necessarily enabling 2D controls, use
`[trigger]semi_2d_path_trigger.tscn`. The `No2DTrigger` prefab is an example of
ending a 2D section.

Tune the path curve and trigger collision shape together. `ReleaseOnJump` is
useful for paths that should end when the player jumps. Concave collision
shapes do not support `ReleaseOnExit`; for those shapes, use
`ReleaseOnDistanceFromPath` as the release condition instead. Use
`OnExitTrigger` when the player should hand off directly to another spline
trigger.

For examples combining a 2D path with a camera spline, see
`[trigger]semi_2d_path_trigger_with_camera.tscn` and
`Games/Example game/Levels/TestLevel/TestStage.tscn`. See
[Camera triggers](Camera%20triggers.md) for camera setup.
