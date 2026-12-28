# Mesugaki Regent Voice Pack

Japanese voice acting mod for the Regent in *Slay the Spire 2*, performed
by voice actress **遠野あお**.

The Regent speaks in six combat moments: combat start, attacks, taking
damage, low HP, defeat, and victory.

## Download

The full mod (with the voice recordings) is released on the Steam Workshop:
**[Mesugaki Regent Voice Pack](https://steamcommunity.com/sharedfiles/filedetails/?id=3864401360)**

This Git repository contains the **source code only** — the voice
recordings are intentionally excluded. See the
[LICENSE](LICENSE) for details on what is and isn't covered.

## Source layout

```
RegentVoiceLines/             # repo root
├── RegentVoiceLines/         # mod source folder
│   ├── *.cs                  # C# source
│   ├── Patches/*.cs          # Harmony patches against STS2's Hook API
│   ├── MesugakiRegentVoicePack.csproj
│   ├── MesugakiRegentVoicePack.json   # STS2 mod manifest
│   ├── voice_lines.json5     # default config (volume, cooldowns, audio map)
│   ├── README.md             # end-user installation + configuration guide
│   ├── audio/                # voice clips (empty in this repo)
│   └── local.props.example   # build override template
├── LICENSE                   # MIT (code) + audio note
└── README.md                 # you are here
```

For end-user installation, configuration, and troubleshooting, read
[RegentVoiceLines/README.md](RegentVoiceLines/README.md).

For developer / build notes (Chinese), read
[README.zh-TW.md](README.zh-TW.md).

## Build

Requires **.NET 9 SDK** and a local copy of Slay the Spire 2.

```powershell
cd RegentVoiceLines
dotnet build -c Release
```

By default this deploys the built mod to
`C:\Program Files (x86)\Steam\steamapps\common\Slay the Spire 2\mods\Mesugaki_Regent_Voice_Pack_v<version>\`,
where `<version>` is the `<Version>` property in `MesugakiRegentVoicePack.csproj`.
To target a different install path, copy `local.props.example` to
`local.props` and edit `STS2GamePath` inside.

## Architecture in one paragraph

The mod patches Slay the Spire 2's official extension API
(`MegaCrit.Sts2.Core.Hooks.Hook`) for five events — combat start, damage
received, death, combat victory — plus `CardModel.OnPlayWrapper` for
attack card detection. Voice playback uses Godot's `AudioStreamPlayer`
attached to the scene tree via `CallDeferred` to stay on the main thread.
The mod identifies the Regent via `Player.Character.Id.Entry == "REGENT"`
on combat start and caches the result for the run, so non-Regent runs
stay completely silent.

## Credits

- **Voice acting** — 遠野あお ([X](https://x.com/tonoao0908))
  - Voice work inquiries: <https://voisuko.com/voice-actors/837>
- **Mod programming** — DUMP

## License

Source code: [MIT](LICENSE).

Voice recordings: property of 遠野あお, licensed only for use in the
official release of this mod. Excluded from this repository.

Streams and videos (including monetized ones) that use this mod are
welcome. A credit such as **CV: 遠野あお** in the description is
appreciated.
