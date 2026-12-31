# HSON imports

## What is HSON?
The Hedgehog Set Object Notation Format ("HSON") is a custom JSON-based file format designed collaboratively by Darío, Radfordhound, ĐeäTh, Skyth, and Sajid to represent object placement in a "universal" (non-game/editor-specific) way. 

More details: [HSON reference](https://hedgedocs.com/wiki/HSON_Format)


## Plugin

The HSON Import editor plugin is included in `addons/hson_import/`. Enable
**HSON Import** under **Project > Project Settings > Plugins** before using its
custom node. The project's current plugin list does not enable it by default.
If `HsonImportNode` is missing after enabling the plugin, build the C# project
and reopen the scene.

HSON import creates Godot instances from layout data; it does not supply the
stage's terrain models or collision. The included demo notes that you still
need to add collision, set the `PlayersManager` start position, configure
`StageData`, and set the Goal Ring's next scene.

## Import a layout

1. Add an `HsonImportNode` to the scene.
2. Set `Output` to a dedicated `Node3D` where imported objects should be
   created. Keep unrelated hand-authored nodes outside this output.
3. Add one or more `.hson` project paths to `SourceFilePaths`, one path per
   line, and/or paste JSON into `SourceJson`. If both are provided, all sources
   are combined in one import.
4. Configure `Mapping` from lowercase HSON object types to prefab `res://`
   paths, and `PathMapping` from lowercase HSON path types to prefab paths.
   The included demo scene has mappings for common objects, `gr_path` (grind rails), and
   `obj_path` (other paths like autorun paths).
5. Review the import options and click **Import HSON** in the Inspector.

`ImportObjects` and `ImportPaths` control which categories are imported.
`ImportParenting`, `ImportScale`, and `SkipExcludedObjects` are enabled by
default. `HedgehogEngineCorrections` applies the importer's supported
Hedgehog Engine adjustments. Unmapped object and path types do not produce
prefab instances, so add mappings for the types you need.

**Import clears all children under `Output` before reading the sources.**
Use a dedicated output node and save or duplicate the scene before importing
again. **Clear Output** also removes the output node's children without
reimporting.

For the addon's full usage notes and a working mapping example, see
[`addons/hson_import/README.md`](../addons/hson_import/README.md) and
[`addons/hson_import/demo/HsonImportDemo.tscn`](../addons/hson_import/demo/HsonImportDemo.tscn).
