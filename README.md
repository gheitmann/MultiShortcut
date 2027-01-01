# MultiShortcut for MediaPortal 1.39

## Original project

- Original repository: https://svn.code.sf.net/p/mp-plugins/code/trunk/plugins/MultiShortcut/
- Original author(s): kuerb, Framug
- Licence: GNU General Public License v2.0 (upstream file header).
- This repository is an unofficial MediaPortal 1.39 port maintained by the
  Mediaportal-Plugin-Team. All credit for the original work remains with its authors.

MultiShortcut adds buttons to the MediaPortal home screen that start external
programs, batch files or other media. Every copy of the DLL is an independent
shortcut with its own settings (caption, picture, program, arguments, before/after
commands, optional password/virtual keyboard prompt, stop player, restart MP).

This repository is an **unofficial port for MediaPortal 1.39 (x86 + x64)** of the
MultiShortcut plugin 2.7.0.0 (kuerb, Framug) from the MediaPortal plugins SVN
(`svn.code.sf.net/p/mp-plugins/code/trunk/plugins/MultiShortcut/`).

## Version and package

| Item | Value |
|---|---|
| Version | **2.7.0.0** (upstream source unchanged except one fix, see below) |
| Package | `dist/MultiShortcut-2.7.0.0-MP139.mpe1` - 4 payload files, 180 KB |
| Assembly | `MultiShortcut00.dll` - AnyCPU, .NET Framework 4.7.2 |
| Languages | `%Language%\MultiShortcut\strings_{de,en,fr}.xml` |
| Icon/plugin id | window id is assigned randomly and stored in `MediaPortal.xml` as `[MultiShortcut00] pluginid` |

Additional copies: duplicate `MultiShortcut00.dll` as `MultiShortcut01.dll`,
`MultiShortcut02.dll`, ... in `Plugins\Windows` and enable them in MediaPortal
Configuration. Each copy gets its own settings section and window ID.

## What the port changes

- **Bug fix (source change, `MultiShortcut.cs`)**: the constructor built the list of
  used window IDs by casting every GUI, non-GUI and wakeable plugin to
  `ISetupForm`. In MediaPortal 1.39 not every GUI plugin implements that interface,
  so the cast threw `InvalidCastException` and the plugin failed to load
  (`Exception while loading GUIWindows instances: MediaPortal.MultiShortcut.MultiShortcut`).
  The casts now use `as ISetupForm` with a null check.
- Rebuilt against the MediaPortal 1.39 assemblies, target framework .NET Framework
  4.7.2, `PlatformTarget` AnyCPU (one DLL for x86 and x64).
- First installer package for the plugin (the SVN tree has no `.xmp2`); built with
  `tools/build_template.py`, `MpeIndex` and `tools/package.py`.

## Verification

| Check | Result |
|---|---|
| Build x64 / x86 against 1.39 | Release build, 0 errors (MSBuild, Build Tools 18) |
| Client x64 | `PluginManager: '...\MultiShortcut00.dll' file version: 2.7.0.0`, `MultiShortcut00 MultiShortcut00.dll not found in Mediaportal.xml so adding it now`, End loading, no exception |
| Client x86 | same, 0 `SKIN: Missing`, no exception |
| Before the fix (x64) | `Exception while loading GUIWindows instances: MediaPortal.MultiShortcut.MultiShortcut` / `Exception while loading ISetupForm instances: ...` |
| Functional fixture x64 / x86 | `MultiShortcut.xml` (`MultiShortcut00`, plugin id 26001) starts `cmd.exe /C echo multishortcut-ok>multishortcut_marker.txt` from the client work directory; marker file exists with expected content in both clients |

Origin and licence: see `NOTICE.md`. The plugin is GPL-2.0-or-later (upstream
header: GNU General Public License version 2).

<!-- final-verification-screenshots -->
## Screenshots

Curated fullscreen screenshots from the MediaPortal 1.39 end-to-end verification (MultiShortcut, x64, 1920x1080, seeded test data):

| Skin | View | Screenshot |
| --- | --- | --- |
| Apollo | Interaction state | ![MultiShortcut - Apollo - Interaction state](docs/screenshots/x64-Apollo-interact-02.png) |
| Apollo | Main window | ![MultiShortcut - Apollo - Main window](docs/screenshots/x64-Apollo-main-01.png) |
| Ares | Interaction state | ![MultiShortcut - Ares - Interaction state](docs/screenshots/x64-Ares-interact-02.png) |
| Ares | Main window | ![MultiShortcut - Ares - Main window](docs/screenshots/x64-Ares-main-01.png) |
