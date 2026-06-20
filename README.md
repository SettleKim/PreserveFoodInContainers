# Preserve Food In Containers

MelonLoader mod for **The Long Dark** that keeps **ruined (0%) food** inside containers instead of letting the game delete it. Tools, flares, sewing kits, and other non-food items still despawn at 0% like vanilla.

Inspired by [PreserveContainerItems](https://github.com/moosemeat817/PreserveContainerItems), but only food is preserved.

## Requirements

- The Long Dark (tested on 2.55)
- [MelonLoader](https://melonwiki.xyz/) 0.7.x

Do **not** run this alongside `PreserveContainerItems.dll` — both patch the same despawn hooks and will conflict.

## Install

1. Build the project (see below) or copy `PreserveFoodInContainers.dll` into your game `Mods` folder.
2. Remove or disable `PreserveContainerItems.dll` if present.

## Build

1. Install [.NET 6 SDK](https://dotnet.microsoft.com/download/dotnet/6.0).
2. Set `<GameDir>` in `PreserveFoodInContainers.csproj` to your TLD install path if it differs from the default Steam location.
3. From this folder:

```bash
dotnet build -c Release
```

Output: `bin/PreserveFoodInContainers.dll`

## What it does / does not do

| Behavior | This mod |
|----------|----------|
| Ruined **food** stays in opened containers | Yes |
| Ruined tools / meds / other gear despawn | Yes (vanilla) |
| Spawn loot that rolled 0% before first open | No (still filtered by vanilla) |

## License

MIT
