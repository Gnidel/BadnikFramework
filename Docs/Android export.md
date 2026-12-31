# Android export

The repository includes an Android export preset in `export_presets.cfg`.
Android builds use the Android target framework configured in
`SonicBadnikFramework.csproj`; the desktop target is different. Use a matching
Godot .NET editor and install the .NET SDK required by the project.

## Prepare the export toolchain

1. Install the export templates matching the Godot editor version.
2. Install and configure the Android SDK and Java/JDK required by that Godot
   version. Set their paths in the editor's Android export settings.
3. Confirm the editor recognizes the Android build tools before exporting.

Godot's Android requirements can change between editor releases; use the
documentation for the editor version used by this project when installing or
configuring these tools.

## Configure and export

1. Open **Project > Export** and select the Android preset.
2. Set a unique `Package/Unique Name` for the app. Review the app name,
   version code, version name, launcher icons, supported architectures, and
   export destination.
3. Configure signing credentials for a release build. Do not commit signing
   keys or passwords to the repository.
4. Export a debug build first and install it on a device for testing.

The checked-in preset has project-specific package metadata and an output path
that may not suit your machine or product. Configure these values for your own
build rather than assuming the preset is ready for store distribution.

## Test mobile behavior

Test on a physical device after a successful export. Check touch controls,
screen layout, resume/pause behavior, performance, and any scenes that use
large textures or expensive effects. Review graphics settings and content for
the target device rather than relying only on desktop testing.

The example game includes Android-oriented controls and optimization helpers;
see [Using the example game](Using%20the%20example%20game.md).
