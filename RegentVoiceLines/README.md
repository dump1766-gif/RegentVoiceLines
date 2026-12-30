# Mesugaki Regent Voice Pack

Japanese voice lines for the Regent in Slay the Spire 2, performed by
voice actress **遠野あお**.

The mod triggers her voice at six key moments in combat:

| Event | Trigger |
|-------|---------|
| `enterBattle` | Combat starts |
| `attack` | You play an Attack card |
| `hurt` | You take unblocked damage |
| `nearDeath` | Same as `hurt` but your HP is at or below 25% |
| `death` | Your HP drops to 0 (Regent dies) |
| `winBattle` | Combat ends in victory |

Each event picks a random clip from its pool, and the same clip never
plays twice in a row.

## Installation

1. Click **Subscribe** on the mod's Steam Workshop page. Steam
   downloads and installs it automatically.
2. Launch Slay the Spire 2 and click **Load Mods** when prompted.
3. Start a run with the Regent.

## Volume

Open **Settings > Sound** in the game and move the **Regent Voice Volume**
slider, right below the SFX volume. Releasing the slider plays a sample
line. The default is 50%. At 0% the voice is off and the game's own Regent
death sound plays again. The change applies right away and is kept
when the mod updates.

The voice also follows the game's master volume, but not the SFX volume.

## Advanced configuration

Open `voice_lines.json5` in the mod folder (any text editor — Notepad works) to tweak:

```json5
{
  "volumeDb": -12.0,          // Starting voice volume in dB (-12 = slider at 50%, -4 ≈ 80%, 0 = 100%, the original recording). Once you move the in-game slider, the slider wins.
  "muteOriginalDeathSound": true,  // Mute the game's own Regent death sound so it does not overlap the voice line.
  "nearDeathHpRatio": 0.25,   // HP fraction at or below which "nearDeath" fires instead of "hurt".
  "globalCooldownSeconds": 0.45,
  "eventCooldownSeconds": {
    "attack":      2.0,
    "hurt":        1.5,
    "nearDeath":   6.0,
    "death":       0.0,
    "enterBattle": 5.0,
    "winBattle":   5.0
  },
  "lines": {
    "attack":      ["audio/attack_01.wav", "audio/attack_02.wav", ...],
    "hurt":        ["audio/hurt_01.wav", ...],
    "nearDeath":   ["audio/near_death_01.wav", ...],
    "death":       ["audio/death_01.wav", ...],
    "enterBattle": ["audio/enter_battle_01.wav", ...],
    "winBattle":   ["audio/win_battle_01.wav", ...]
  }
}
```

You must restart the game after editing `voice_lines.json5`.

Steam Workshop mods are stored under your Steam library, in
`steamapps\workshop\content\2868840\<Workshop item ID>\`. The item ID is
the number at the end of the Workshop page's URL. Steam may overwrite
your changes when the mod updates, so keep a copy of any edited files.

### Replacing or adding clips

Drop your own `.wav` or `.mp3` files into the `audio/` folder, then list
them under the matching event in `voice_lines.json5`. You can add as
many clips per event as you want — the mod picks one at random each time
the event fires.

Supported audio formats:

- **WAV** — 8 / 16 / 24 / 32-bit PCM, or 32-bit IEEE float. Any sample
  rate; mono or stereo.
- **MP3** — any standard bitrate.

## Compatibility

- Tested with Slay the Spire 2 v0.111.1 (default branch) and v0.115.0 (public beta).
- Single-character only (Regent). Other characters get no voice lines.
- Uses the official `MegaCrit.Sts2.Core.Hooks.Hook` event API, so it
  should be stable across minor STS2 patches and play nicely with other
  mods.
- Does **not** depend on any voice framework — drop in and go.

## Troubleshooting

The log file is at:

```
%APPDATA%\SlayTheSpire2\logs\godot.log
```

Search for `MesugakiRegentVoicePack` to see initialization and per-combat
diagnostics. Common messages:

| Message | What it means |
|---------|---------------|
| `Combat start: regent run = True.` | The mod detected a Regent run and will play voice lines. |
| `Combat start: regent run = False.` | You picked a non-Regent character; the mod will stay silent. |
| `Missing voice file: ...` | Path in `voice_lines.json5` does not exist. Check the filename. |
| `Could not add the voice volume slider: ...` | The game's settings page changed. Voice lines still play; please report it. |
| `Only PCM WAV files are supported` | Re-export your WAV as PCM. |

If a clip never plays, double-check the path in `voice_lines.json5`
matches an actual file under `audio/`.

## Credits

- **Voice acting** — 遠野あお ([X](https://x.com/tonoao0908))
  - Voice work inquiries: <https://voisuko.com/voice-actors/837>
- **Mod programming** — DUMP

## Permissions

You are free to use this mod privately, edit your local copy, and
include the source in your own personal modifications.

**Please do not** re-upload the voice files or this mod (in whole or
in part) to the Steam Workshop or any other platform without
permission. The voice recordings are the property of 遠野あお.
Extracting them, reusing them elsewhere, and using them for AI training
or voice synthesis are not allowed.

Streams and videos (including monetized ones) that use this mod are
welcome. A credit such as **CV: 遠野あお** in the description is
appreciated.
