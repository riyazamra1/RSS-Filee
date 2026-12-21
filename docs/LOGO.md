# RSS Project logo and application icons

**Product:** RSS Project  
**Publisher:** Razeen Smart Solution

The RSS Project artwork is maintained as a small set of source and platform assets:

| File | Purpose |
|---|---|
| `src/Filee.App/Assets/Icons/rss-project.svg` | Editable vector source of the black-and-gold RSS Project mark. |
| `src/Filee.App/Assets/Icons/rss-project.png` | Raster mark used by the About page, Setup animation, tray and Linux launcher package. |
| `src/Filee.App/Assets/Icons/rss-project.ico` | Windows application and installer icon. |
| Generated `Filee.app/Contents/Resources/rss-project.icns` | macOS application icon created by the portable package builder. |

The vector source is the visual reference. If its proportions, colours or lettering change, update the PNG, ICO and ICNS exports together. Keep the artwork square, with clear space around the gold ring, and do not stretch it to fit a non-square container.

`src/Filee.App/Assets/Icons` is embedded into the app. Keep only runtime assets there. `build/build-portable.ps1` creates the macOS iconset and disk image from the RSS Project artwork. `installer/macos/dmg/background.png` is the matching dark-and-gold disk-image background.

The Setup welcome, progress and uninstall screens use `src/Filee.Setup/Controls/DonutLogo.cs`, which loads the same RSS Project PNG and animates its entrance. It should not contain a separate, independently maintained logo drawing.
