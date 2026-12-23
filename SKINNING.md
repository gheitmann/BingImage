# Skinning BingImage

The plugin loads `GUIGraphicsContext.Skin + "\BingImage.xml"`. Every skin needs
that file; the plugin DLL itself is skin-independent.

## Installation strategy

The MPE1 installs:

- polished files for **Backdrop**, **Titan** and **Apollo**
- per-skin layouts for all 26 selectable MediaPortal 1.39 skins
  (`Skins\<skin>\BingImage.xml`, scaled from the generic layout to the skin
  reference resolution; existing skin-local files on DefaultWideHD, LCARS,
  PureVisionHD and Avalon are never overwritten)
- a **generic fallback** via `GenericSkinFile` into every other installed skin
- generic media assets `BingImage_panel.png` and `BingImage_focus.png` into
  every supported skin

The generic fallback uses `font12`; if a skin does not define it, MediaPortal
falls back to its built-in debug font. The fallback files are installed with
`NeverOverwrite`, so skin-specific files always win.

## Window ID

`3356`

## Controls

- `3` `image` – the Bing photo (full screen)
- `4` `textbox` – title
- `5` `textboxscrollup` – copyright/source text
- `6` `image` – info panel (hidden until INFO)
- `7` `label` – status line (market/date/index)

## Customising

1. Copy `Skins\Generic\BingImage.xml` into your skin folder as `BingImage.xml`.
2. Adjust positions, fonts and textures.
3. Keep the control IDs and types unchanged.
4. Do not rename the plugin window.

The generic XML references `BingImage_panel.png` and `BingImage_focus.png`; either
copy them from `Skins\Generic\Media` into the skin's `Media` folder or replace
the textures with skin-native ones.
