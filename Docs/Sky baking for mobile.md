# Sky baking for mobile

Sky baking is intended for **mobile optimization**: it creates a static
panorama version of a scene's sky for mobile devices, while the game can keep
using a higher-quality sky on desktop. The example stages use
`SkyMaterialForMobile` to choose between these variants at runtime.

The Sky Baker editor plugin is included in `addons/sky_baker/`. Enable
**Sky Baker** under **Project > Project Settings > Plugins** before adding its
custom node. The project's current plugin list does not enable it by default.
If `SkyBaker` is missing after enabling the plugin, build the C# project and
reopen the scene.

## Bake a mobile sky

1. In a scene with a `WorldEnvironment` and a `Sky` resource, add a `SkyBaker`
   node. Set `SourceWorldEnvironmentPath` if the intended environment is not
   the one the tool would find automatically.
2. Set `CapturePosition` to the location from which the sky should be captured.
   Adjust `CaptureNear` and `CaptureFar` so nearby stage geometry is excluded
   while the intended sky and distant background remain visible. Set `FaceSize`
   to control the resolution of each of the six captures.
3. Set `TextureOutputPath`, `MaterialOutputPath`, and `SkyOutputPath` to
   project paths, then click **Bake Sky Texture and Material** in the
   Inspector. The tool writes an equirectangular PNG, a panorama material, and
   a `Sky` resource that uses the material.
4. Assign the generated `Sky` resource to the `MobileSky` property of a
   `SkyMaterialForMobile` node under the `WorldEnvironment`. Assign the
   desktop-quality sky to `HqSky`. At runtime, Android and iOS use `MobileSky`;
   other platforms use `HqSky`. `ForceMobileVariant` can be used to preview the
   mobile sky on another platform.

`ApplyMaterialToWorldEnvironment` optionally applies the generated `Sky`
resource to the source environment immediately; the editor action is undoable.
Leave it off when keeping separate mobile and desktop variants. Check the
result on a mobile device for seams, unwanted captured geometry, and suitable
visual quality.

The included [Sky Baker README](../addons/sky_baker/README.md) documents the
capture behavior and output resources. For a stage example, see
`Games/Example game/Levels/Hub/HubStage.tscn`.
