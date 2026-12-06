# Bing Image: AnyCPU blocker

> **Resolution:** the protected Micropolis binary was not patched. This
> repository contains a clean-room AnyCPU implementation; see `README.md`.
> This note is background on why the original binary could not be reused.

The Bing Image v1.5.0 package from the Micropolis thread contains six managed
assemblies. Five of them are marked x86 (`32BITREQUIRED`):

| Assembly | Machine | CorFlags |
| --- | --- | --- |
| `BingImage.dll` | I386 | ILOnly, Required32Bit |
| `BingImage.Core.dll` | I386 | ILOnly, Required32Bit |
| `Micropolis.CMCore.dll` | I386 | ILOnly, Required32Bit |
| `Micropolis.MPCore.dll` | I386 | ILOnly, Required32Bit |
| `Micropolis.UICore.dll` | I386 | ILOnly, Required32Bit |
| `Micropolis.OSCore.dll` | I386 | ILOnly (AnyCPU) |

## What was tried

Clearing `Required32Bit`/`Preferred32Bit` in the CLI header and keeping
`ILOnly` makes the assemblies load as MSIL in a 64-bit process. The patched
files pass `Assembly.LoadFrom` in 64-bit PowerShell and expose the expected
types.

In the x64 MediaPortal test client, however, `BingImage.Plugin` fails during
type initialisation:

```
Exception while loading GUIWindows instances: BingImage.Plugin
Der Typeninitialisierer für "<Module>" hat eine Ausnahme verursacht.
  InnerException: System.OverflowException
  Die Arraydimensionen haben den unterstützten Bereich überschritten.
```

The assemblies are obfuscated/protected (type names are blank or punctuation
only, and a module initializer allocates data assuming 32-bit). A flag-only
conversion is therefore not stable. No patched Bing Image build was published.

## Required next step

A reliable x64 build needs the original source or an unprotected AnyCPU build
from Micropolis. The legal permission for the open-source project is in place,
but the binaries are still protected. Do not distribute a flag-patched build.
