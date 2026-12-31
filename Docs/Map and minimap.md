# Map and minimap

The map system is a scene that you instance in a stage. The example
`TestStage.tscn` shows a configured map, baked terrain texture, map bounds, and
several points of interest.

## Add the map system

1. Instance `res://Prefabs/Menus/Map/map_system.tscn` under the stage root.
2. Set `MapBorders` on its `MapUIControl` to the map's world-space X/Z bounds.
   The bounds should cover the same area as the map texture.
3. Assign the map texture to the `MapTerrain` TextureRect in the map system.

## Bake a terrain map

The map system includes a `MapBaker` editor tool. Select it in the scene tree
and configure:

- `AabbMin` and `AabbMax` to cover the terrain in world space.
- `TextureSize` for the output resolution. Match its width-to-height ratio to
  the X-span-to-Z-span of the AABB to avoid letterboxing.
- `OutputPath` to a PNG path inside the project, preferably beside the stage.

Use **Bake Map Texture** in the Inspector, then assign the generated PNG to
`MapTerrain`. Only objects on the baker's `CullMask` render layers are included;
adjust it if the terrain uses a different visual layer. Baking a heightmap is
optional and requires setting `HeightmapOutputPath`.

## Add points of interest

Add instances of `res://Prefabs/Menus/Map/map_ui_icon.tscn` to the stage and
configure their `Texture`, `Description`, and position.

- Set `IsTracked` if the icon should stay visible at the edge of the minimap
  when it is outside the minimap's visible radius.
- Set `FastTravelPoint` to a child marker node when the location should support
  fast travel. Leave it unset to keep the icon informational only.

For a hub stage gate, use the gate's `MapIcon` reference to associate its icon
with the gate. The hub example does this for its level entrances.

## Troubleshooting

- If the map or minimap is blank, confirm `MapTerrain` has a texture and
  `MapBorders` has non-zero X and Z sizes.
- If icons appear in the wrong location or scale, compare their world X/Z
  positions and bounds with the baked image. Both must describe the same area.
- If the bake is stretched or has empty bars, make the `TextureSize` ratio
  match the AABB's X/Z ratio.
