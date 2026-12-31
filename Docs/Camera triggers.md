# Camera triggers

Camera triggers are `Area3D` nodes with the `CameraTrigger` script. When a
player enters the area, the trigger applies its camera parameters. Start from
`res://Prefabs/Triggers/[trigger]_camera_trigger.tscn`, then size and position
its `CollisionShape3D` to cover the intended transition.

## Choose camera parameters

Assign a `CameraParams` resource to the trigger's `Params` property. The
resource determines the camera mode:

- `FreeCameraParams`: return to the normal player-follow camera.
- `ConstantCameraParams`: use a fixed direction. Configure its rotation;
  optionally modify the direction with player speed or snap to it immediately.
- `PointCameraParams`: reference a `Node3D` using `CameraPoint`, then choose
  `STRICT`, `LOOK_FROM`, or `LOOK_AT`.
- `SplineCameraParams`: reference a `Path3D` using `CameraPath3D`, then choose
  `STRICT_3D`, `SPLINE_DIR_3D`, or `SPLINE_2D`.

For a spline camera, the `CameraPath3D` NodePath is resolved relative to the
trigger node. Keep the path in the trigger scene or set a valid relative
NodePath to the stage's camera path.

## Configure transitions

- `EnterLerpTime` blends into the selected camera mode on entry.
- `FreeOnExit` returns to the free camera when the player exits the area.
- `ExitLerpTime` controls that return blend and applies only with
  `FreeOnExit`.
- `OnExitTrigger` hands off to another camera trigger when the player exits.
  Use this to sequence camera regions or return to a specific camera setup.
- `CardinalDirectionBias` adjusts the camera's directional bias.

`FreeOnExit` does not work with concave collision shapes. Use a box or another
supported shape if leaving the trigger should release the camera automatically.
Check the shape's size and collision coverage so the player enters and exits
the intended regions.

## Use spline camera tools

The [spline-based stage mechanics guide](Spline-based%20stage%20mechanics.md)
explains the **BF Curve tools** editor menu. Create and shape a `Path3D` there,
then assign it to `SplineCameraParams.CameraPath3D`. The same curve can also
serve a gameplay path, but keep camera behavior configured on its own
`CameraTrigger` and parameter resource.

`Games/Example game/Levels/TestLevel/TestStage.tscn` demonstrates point,
constant, and spline camera resources. The 2D section in
`Games/Example game/Levels/DiscoHill/DiscoHill2.tscn` shows camera triggers
used to transition through a section and its exits.
