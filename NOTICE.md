# NOTICE

MultiShortcut for MediaPortal 1.39 is an unofficial community port of the
MultiShortcut plugin.

## Original project

- Name: MultiShortcut
- Source: MediaPortal plugins SVN, https://svn.code.sf.net/p/mp-plugins/code/trunk/plugins/MultiShortcut/
- Version: 2.7.0.0
- Authors: kuerb, Framug
- Licence: GNU General Public License, version 2 (upstream file header).

## Changes made for this port

1. `MultiShortcut.cs`: the ISetupForm casts in the constructor use `as ISetupForm`
   with a null check, so the plugin loads when a GUI plugin does not implement
   ISetupForm (MediaPortal 1.39).
2. Rebuilt against the MediaPortal 1.39 assemblies, .NET Framework 4.7.2,
   PlatformTarget AnyCPU.
3. New installer package (`tools/build_template.py`, `MpeIndex`, `tools/package.py`).

MediaPortal is a trademark of its respective owners. This port is not affiliated
with or endorsed by the MediaPortal team.
