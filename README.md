# Bing Image for MediaPortal 1.39

## Original project

- Original repository: https://www.team-mediaportal.com/extensions/plugins/pictures/bing-images
- Original author(s): Micropolis
- Licence: No licence information was published in the original extension listing; the MediaPortal 1.39 port is released under GNU GPL v3 (see LICENSE).
- This repository is an unofficial MediaPortal 1.39 port maintained by the
  Mediaportal-Plugin-Team. All credit for the original work remains with its authors.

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
3. Use a skin that provides `BingImage.xml` (Backdrop, Titan and the other
   maintained MediaPortal 1.39 skins do; see `SKINNING.md`).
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
`dist\BingImage-1.0.8-AnyCPU.zip`.

## Notes

- The Bing endpoint is not an officially documented API. If Microsoft changes
  it, only `BingImageDownloader.LoadFeed()` needs an update.
- Bing provides at most eight entries per request; older days are not
  available through this endpoint.
- The plugin does not set the Windows wallpaper; it shows and archives images.

## Licence

GNU GPL v3. See `LICENSE`.

<!-- final-verification-screenshots -->
## Screenshots

Curated fullscreen screenshots from the MediaPortal 1.39 end-to-end verification (BingImage, x64, 1920x1080, seeded test data):

| Skin | View | Screenshot |
| --- | --- | --- |
| Apollo | Interaction state | ![BingImage - Apollo - Interaction state](docs/screenshots/x64-Apollo-interact-02.png) |
| Apollo | Main window | ![BingImage - Apollo - Main window](docs/screenshots/x64-Apollo-main-01.png) |
| Ares | Interaction state | ![BingImage - Ares - Interaction state](docs/screenshots/x64-Ares-interact-02.png) |
| Ares | Main window | ![BingImage - Ares - Main window](docs/screenshots/x64-Ares-main-01.png) |
