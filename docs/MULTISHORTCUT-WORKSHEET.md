# MultiShortcut 2.7.0.0 — Port-Worksheet (MediaPortal 1.39)

## Quelle

| | |
|---|---|
| Quelle | `svn.code.sf.net/p/mp-plugins/code/trunk/plugins/MultiShortcut/` (lokale Kopie `C:\OpenCode\mp-sources\MultiShortcut`) |
| Version | 2.7.0.0 (kuerb, Framug), GPL-2.0-or-later |
| Installer | keiner vorhanden (kein `.xmp2`) → eigener Template-Bau |

## Befund und Fix

1. Build x64/x86: 0 Fehler, `MultiShortcut00.dll` AnyCPU, 203.264 B.
2. Laufzeittest x64: DLL laedt (`file version 2.7.0.0`), danach
   `Exception while loading GUIWindows instances: MediaPortal.MultiShortcut.MultiShortcut` (TargetInvocationException).
3. Ursache im Konstruktor: `lst.Add(((ISetupForm)o).GetWindowId())` fuer alle
   `PluginManager.GUIPlugins`/`NonGUIPlugins`/`WakeablePlugins`; in 1.39 ist nicht
   jedes GUI-Plugin ein `ISetupForm` → `InvalidCastException`.
4. Fix: `ISetupForm form = o as ISetupForm; if (form != null) ...` (3 Schleifen).
5. Rebuild, Test x64 + x86: `not found in Mediaportal.xml so adding it now`, `End loading`, keine Exception.

## Paket

4 Dateien (MultiShortcut00.dll, 3 Sprachdateien), 180.077 B, SHA-256
`fd876485010bf506cce6f85bf8a38f863e3cc5edc299a8273f0573a9c46a86c4`.
Sections: Welcome Screen, Install Section (InstallFiles), Setup Complete;
aus dem Trakt-Template extrahiert und bereinigt (`packaging/sections.xml`).
