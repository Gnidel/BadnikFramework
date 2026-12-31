# Controls and input

The [README](../README.md) lists the default keyboard/mouse and Xbox-style
gamepad controls.

## Remap controls in the game

Use the controls settings in the game's options menu to rebind supported
keyboard, mouse, and joypad inputs. Restore-default controls are available
there as well. The settings are saved per user in `user://options.json`; this
is runtime user data, not a project file to commit.
Mobile touch controls are not configured through that keyboard/gamepad remapping screen.

## Change defaults in the project

Default keyboard, mouse, and joypad mappings are defined in
`Scripts/Ui/OptionsMenu.cs`. The `PlayerInput` class creates per-device
joypad actions for up to 16 controllers and adds the default mouse actions.
When changing defaults, keep the action identifiers consistent across the
input defaults, player input handling, and options UI.

Project-wide UI actions such as `ui_accept` and `ui_cancel` are in the
`[input]` section of `project.godot`. They can also be edited in the Godot settings. 
They are separate from the gameplay bindings in the options menu.

## Verify a binding change

1. Test the binding for every supported input type.
2. Confirm the options UI displays the intended binding and can restore it.
3. Test two-player or split-screen input if the change affects device-specific
   actions.
4. Check on a touch device if the change affects mobile input behavior.

