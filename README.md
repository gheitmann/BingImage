# Bing Image for MediaPortal 1.39

A small AnyCPU MediaPortal 1 window plugin that shows the current Bing image
of the day, lets you browse the last eight days, switch the Bing region and
archive the image with its metadata.

This is a clean-room implementation. It does not use or redistribute the
protected Micropolis `BingImage` binaries; the data comes from Bing's public
homepage image endpoint. The original protected-binary analysis is in
[`docs/BINGIMAGE-ANYCPU.md`](docs/BINGIMAGE-ANYCPU.md).

```
https://www.bing.com/HPImageArchive.aspx?format=js&idx=0&n=8&mkt=de-DE
```

## Features

- Full-screen daily Bing image
- Left/right: previous/next of the last eight days
- INFO: show/hide title and copyright
- REC: archive the current image
- MENU: choose the Bing region
- Archive writes `<yyyyMMdd>_<market>.jpg` plus a `.txt` file with date, market,
  title, copyright, image URL and source link
- AnyCPU, no third-party binaries
- Settings are stored in `MediaPortal.xml` under the `BingImage` section

Regions: `de-DE`, `en-US`, `en-GB`, `en-AU`, `en-CA`, `fr-FR`, `ja-JP`,
`zh-CN`.

## Install

The release page provides an MPE1 (recommended) and a ZIP for manual installation.


1. Close MediaPortal.
2. Copy `Plugins\Windows\BingImage.dll` to
   `<MediaPortal>\plugins\windows\BingImage.dll`.
3. Copy `Skins\Backdrop\BingImage.xml` to
   `<MediaPortal>\skin\Backdrop\BingImage.xml` (or use the per-skin layout in
   `Skins\<skin>\` for any of the 26 selectable 1.39 skins).
4. Start MediaPortal, enable **Bing Image** in the plugins list and start it
   from the home menu or the plugins menu.
5. Open the plugin setup to choose the region, archive folder and whether the
   title/copyright should be visible on start.

The archive folder defaults to `Pictures\Bing Image`.

## Build

Requirements: Windows, .NET Framework 4.x, MediaPortal 1.39 installed.

```powershell
.\build.ps1 -MediaPortalPath "C:\Program Files\Team MediaPortal\MediaPortal"
```

The script compiles `BingImage.dll` as AnyCPU and creates
`dist\BingImage-1.0.7-AnyCPU.zip`. Per-skin layouts for all 26 selectable 1.39
skins are generated with `python tools\generate_skins.py`.

## Notes

- The Bing endpoint is not an officially documented API. If Microsoft changes
  it, only `BingImageDownloader.LoadFeed()` needs an update.
- Bing provides at most eight entries per request; older days are not
  available through this endpoint.
- The plugin does not set the Windows wallpaper; it shows and archives images.

## Licence

GNU GPL v3. See `LICENSE`.
