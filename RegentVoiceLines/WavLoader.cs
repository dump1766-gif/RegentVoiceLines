using Godot;

namespace MesugakiRegentVoicePack;

internal static class WavLoader
{
    private const ushort FormatPcm = 1;
    private const ushort FormatFloat = 3;
    private const ushort FormatExtensible = 0xFFFE;

    public static AudioStreamWav? Load(string path, byte[] bytes)
    {
        try
        {
            return LoadInternal(path, bytes);
        }
        catch (Exception ex)
        {
            VoiceLineLog.Error($"Failed to load WAV file {path}", ex);
            return null;
        }
    }

    private static AudioStreamWav? LoadInternal(string path, byte[] bytes)
    {
        using var reader = new BinaryReader(new MemoryStream(bytes, writable: false));

        if (new string(reader.ReadChars(4)) != "RIFF")
        {
            VoiceLineLog.Warn($"Unsupported WAV file, missing RIFF header: {path}");
            return null;
        }
        reader.ReadUInt32();

        if (new string(reader.ReadChars(4)) != "WAVE")
        {
            VoiceLineLog.Warn($"Unsupported WAV file, missing WAVE header: {path}");
            return null;
        }

        ushort audioFormat = 0;
        ushort channels = 0;
        uint sampleRate = 0;
        ushort bitsPerSample = 0;
        byte[]? data = null;

        while (reader.BaseStream.Position + 8 <= reader.BaseStream.Length)
        {
            var chunkId = new string(reader.ReadChars(4));
            var chunkSize = reader.ReadUInt32();
            var chunkStart = reader.BaseStream.Position;

            switch (chunkId)
            {
                case "fmt ":
                    audioFormat = reader.ReadUInt16();
                    channels = reader.ReadUInt16();
                    sampleRate = reader.ReadUInt32();
                    reader.ReadUInt32();
                    reader.ReadUInt16();
                    bitsPerSample = reader.ReadUInt16();

                    if (audioFormat == FormatExtensible && chunkSize >= 40)
                    {
                        reader.ReadUInt16();
                        reader.ReadUInt16();
                        reader.ReadUInt32();
                        audioFormat = reader.ReadUInt16();
                    }
                    break;
                case "data":
                    data = reader.ReadBytes((int)chunkSize);
                    break;
            }

            var nextChunk = chunkStart + chunkSize;
            if (chunkSize % 2 != 0) nextChunk++;
            if (nextChunk > reader.BaseStream.Length) break;
            reader.BaseStream.Position = nextChunk;
        }

        if (data == null)
        {
            VoiceLineLog.Warn($"WAV file has no data chunk: {path}");
            return null;
        }

        switch (audioFormat)
        {
            case FormatPcm:
                switch (bitsPerSample)
                {
                    case 8:
                    case 16:
                        break;
                    case 24:
                        data = Pcm24To16(data);
                        bitsPerSample = 16;
                        break;
                    case 32:
                        data = Pcm32IntTo16(data);
                        bitsPerSample = 16;
                        break;
                    default:
                        VoiceLineLog.Warn($"Unsupported PCM bit depth {bitsPerSample}: {path}");
                        return null;
                }
                break;
            case FormatFloat:
                if (bitsPerSample == 32)
                {
                    data = Float32To16(data);
                    bitsPerSample = 16;
                }
                else if (bitsPerSample == 64)
                {
                    data = Float64To16(data);
                    bitsPerSample = 16;
                }
                else
                {
                    VoiceLineLog.Warn($"Unsupported float bit depth {bitsPerSample}: {path}");
                    return null;
                }
                break;
            default:
                VoiceLineLog.Warn($"Unsupported WAV format code 0x{audioFormat:X4}: {path}. Convert to 16-bit PCM or 32-bit float, or use .mp3.");
                return null;
        }

        return new AudioStreamWav
        {
            Data = data,
            Format = bitsPerSample == 16 ? AudioStreamWav.FormatEnum.Format16Bits : AudioStreamWav.FormatEnum.Format8Bits,
            MixRate = (int)sampleRate,
            Stereo = channels == 2
        };
    }

    private static byte[] Pcm24To16(byte[] src)
    {
        var samples = src.Length / 3;
        var dst = new byte[samples * 2];
        for (var s = 0; s < samples; s++)
        {
            dst[s * 2] = src[s * 3 + 1];
            dst[s * 2 + 1] = src[s * 3 + 2];
        }
        return dst;
    }

    private static byte[] Pcm32IntTo16(byte[] src)
    {
        var samples = src.Length / 4;
        var dst = new byte[samples * 2];
        for (var s = 0; s < samples; s++)
        {
            dst[s * 2] = src[s * 4 + 2];
            dst[s * 2 + 1] = src[s * 4 + 3];
        }
        return dst;
    }

    private static byte[] Float32To16(byte[] src)
    {
        var samples = src.Length / 4;
        var dst = new byte[samples * 2];
        for (var s = 0; s < samples; s++)
        {
            var f = BitConverter.ToSingle(src, s * 4);
            var clamped = Math.Clamp(f, -1f, 1f);
            var i = (short)Math.Round(clamped * 32767f);
            dst[s * 2] = (byte)(i & 0xFF);
            dst[s * 2 + 1] = (byte)((i >> 8) & 0xFF);
        }
        return dst;
    }

    private static byte[] Float64To16(byte[] src)
    {
        var samples = src.Length / 8;
        var dst = new byte[samples * 2];
        for (var s = 0; s < samples; s++)
        {
            var f = BitConverter.ToDouble(src, s * 8);
            var clamped = Math.Clamp(f, -1.0, 1.0);
            var i = (short)Math.Round(clamped * 32767.0);
            dst[s * 2] = (byte)(i & 0xFF);
            dst[s * 2 + 1] = (byte)((i >> 8) & 0xFF);
        }
        return dst;
    }
}
