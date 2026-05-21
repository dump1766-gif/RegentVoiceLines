# Regent Voice Lines (JP - Toono Ao)

Japanese voice lines for the Regent in Slay the Spire 2, performed by
voice actress **Toono Ao (遠野あお)**.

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

1. Drop the `Regent_Voice_Lines_v1.0.0/` folder (from the release archive)
   into your Slay the Spire 2 mods directory:

   ```
   <Slay the Spire 2>/mods/Regent_Voice_Lines_v1.0.0/
   ```

   On Windows, the default Steam install is:

   ```
   C:\Program Files (x86)\Steam\steamapps\common\Slay the Spire 2\mods\
   ```

2. Launch Slay the Spire 2 and click **Load Mods** when prompted.
3. Start a run with the Regent.

## Configuration

Open `voice_lines.json5` (any text editor — Notepad works) to tweak:

```json5
{
  "volumeDb": 0.0,            // Voice volume in dB. 0 = original, -6 ≈ half, +6 ≈ double.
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

- Built against Slay the Spire 2 patch v0.103.2.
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

Search for `CharacterVoiceLines` to see initialization and per-combat
diagnostics. Common messages:

| Message | What it means |
|---------|---------------|
| `Combat start: regent run = True.` | The mod detected a Regent run and will play voice lines. |
| `Combat start: regent run = False.` | You picked a non-Regent character; the mod will stay silent. |
| `Missing voice file: ...` | Path in `voice_lines.json5` does not exist. Check the filename. |
| `Only PCM WAV files are supported` | Re-export your WAV as PCM. |

If a clip never plays, double-check the path in `voice_lines.json5`
matches an actual file under `audio/`.

## Credits

- **Voice acting** — Toono Ao (遠野あお)
- **Mod programming** — DUMP

## Permissions

You are free to use this mod privately, edit your local copy, and
include the source in your own personal modifications.

**Please do not** re-upload the voice files or this mod (in whole or
in part) to Nexus Mods, the Steam Workshop, or any other platform
without permission. The voice recordings are the property of the voice
actress.
