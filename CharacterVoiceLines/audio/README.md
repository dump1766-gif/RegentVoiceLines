# audio/

This folder holds the voice clips played by the mod.

The official release of **Regent Voice Lines (JP - Toono Ao)** includes
voice recordings by Toono Ao (遠野あお). Those recordings are **not**
distributed via this Git repository — they are licensed for use in the
released mod only. To get the full mod with the original voice files,
please download the release from Nexus Mods.

## Using your own audio

1. Drop your `.wav` or `.mp3` files into this folder. Supported WAV
   formats: 8 / 16 / 24 / 32-bit PCM, or 32-bit IEEE float, any common
   sample rate, mono or stereo.
2. Edit `../voice_lines.json5` and add the filenames under the matching
   event in `"lines"`. Each event accepts any number of clips.
3. Restart Slay the Spire 2.

The `.gitignore` at the repository root excludes `*.wav`, `*.mp3`,
`*.ogg`, and `*.flac` inside any `audio/` folder, so audio files you
drop here will not be staged for commit by accident.
