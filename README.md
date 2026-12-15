# RB3toCON

`RB3toCON` quickly converts [Rock Band 3 Song Package file](https://github.com/ruggeryiury/rockshelf/blob/main/docs/FILES.md#rock-band-3-song-package-file) (a song package file type created for [Rockshelf](https://github.com/ruggeryiury/rockshelf)) to a more common Xbox 360 CON file.

## Usage

```bash
RB3toCON.exe <RB3FilePath> <CONFilePath>
```

```
-n --package-name                  | (OPTIONAL)
String                             | The package title displayed on the CON file.

-d --package-desc                  | (OPTIONAL)
String                             | The package description displayed on the CON file.

-i --package-img                   | (OPTIONAL)
File (path)                        | The path to a custom package image to be displayed on the Xbox dashboard.

POSITIONAL ARGUMENTS
RB3FilePath                        | (REQUIRED)
File (path)                        | The Rock Band 3 Song Package file to be converted.

CONFilePath                        | (OPTIONAL)
File (path)                        | The destination path of the converted Xbox 360 CON file.
```
