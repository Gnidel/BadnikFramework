# Getting started

## Requirements

This is a Godot 4 .NET (C#) project. Use a Godot .NET editor compatible with the
Godot .NET SDK version in `SonicBadnikFramework.csproj`, and install the .NET
SDKs required by that project.

## Open and run the example game

1. Open the repository's `project.godot` file with the Godot .NET editor.
2. Let Godot finish importing project resources and building the C# project.
   If the build does not start automatically, use the editor's Build command.
3. Run the project from the editor. Its configured main scene is the example
   game's entry point.

The example game and its scenes are under `Games/Example game/`. To create a
stage, follow [How to add a new stage](How%20to%20add%20a%20new%20stage.md).

## Project notes

- Keep project resources and new content inside the repository so Godot can
  resolve them by `res://` paths.
- Review [LICENCE.md](../LICENCE.md) before redistributing or reusing assets.
  In particular, its note about Sega assets applies.

  
# Note on generated files

## Shader precompilation manifest

When the shader precompilation screen is run from Godot's editor, it scans
resources and regenerates a material manifest automatically. It makes the shader
precompilation faster in runtime because scanning could be skipped.
