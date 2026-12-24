# Skinning BingImage

The plugin loads `GUIGraphicsContext.Skin + "\BingImage.xml"`. Every skin needs
that file; the plugin DLL itself is skin-independent.

## Layout ownership

The plugin package ships only `BingImage.dll`; it installs no `%Skin%` files.
The `BingImage.xml` layouts and their media are maintained by the skin
projects. Backdrop, Titan, Apollo and the other maintained MediaPortal 1.39
skins carry a layout.

## Window ID

`3356`

## Controls

- `3` `image` – the Bing photo (full screen)
- `4` `textbox` – title
- `5` `textboxscrollup` – copyright/source text
- `6` `image` – info panel (hidden until INFO)
- `7` `label` – status line (market/date/index)

## Customising

1. Start from the `BingImage.xml` of a maintained skin project (or write a
   layout that follows the control contract above).
2. Adjust positions, fonts and textures.
3. Keep the control IDs and types unchanged.
4. Do not rename the plugin window.
