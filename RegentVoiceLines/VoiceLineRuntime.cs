using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Runs;

namespace MesugakiRegentVoicePack;

internal static class VoiceLineRuntime
{
    private static readonly Random Rng = new();
    private static readonly object Sync = new();
    private static readonly Dictionary<string, DateTimeOffset> LastPlayedByEvent = new(StringComparer.OrdinalIgnoreCase);
    private static readonly Dictionary<string, string> LastPathByEvent = new(StringComparer.OrdinalIgnoreCase);
    private static DateTimeOffset _lastPlayed = DateTimeOffset.MinValue;
    private static bool _isRegentRun;
    private static bool _deathPlayed;

    public static VoiceLineConfig Config { get; private set; } = new();

    public static void Initialize()
    {
        Config = VoiceLineConfig.Load();
        VoiceLineLog.Info($"Loaded {VoiceLineConfig.FileName}.");
    }

    public static void OnCardPlayed(CardModel card)
    {
        if (!Config.Enabled || !_isRegentRun) return;

        try
        {
            if (card.Type != CardType.Attack) return;

            var owner = card.Owner;
            if (owner == null || !LocalContext.IsMe(owner)) return;
            if (!IsTargetCharacter(owner)) return;
        }
        catch (Exception ex)
        {
            VoiceLineLog.Warn($"OnCardPlayed inspection failed: {ex.Message}");
            return;
        }

        Play("attack");
    }

    public static void OnDamageReceived(Creature target, DamageResult result)
    {
        if (!Config.Enabled || !_isRegentRun) return;

        try
        {
            if (!target.IsPlayer || !LocalContext.IsMe(target)) return;
            if (result.UnblockedDamage <= 0) return;

            var currentHp = target.CurrentHp;
            var maxHp = target.MaxHp;

            if (currentHp <= 0)
            {
                PlayDeathOnce();
                return;
            }

            if (maxHp > 0 && currentHp / (double)maxHp <= Config.NearDeathHpRatio)
            {
                Play("nearDeath");
                return;
            }

            Play("hurt");
        }
        catch (Exception ex)
        {
            VoiceLineLog.Warn($"OnDamageReceived failed: {ex.Message}");
        }
    }

    public static void OnDeath(Creature creature)
    {
        if (!Config.Enabled || !_isRegentRun) return;

        try
        {
            if (!creature.IsPlayer || !LocalContext.IsMe(creature)) return;
            PlayDeathOnce();
        }
        catch (Exception ex)
        {
            VoiceLineLog.Warn($"OnDeath failed: {ex.Message}");
        }
    }

    public static bool ShouldMuteOriginalDeathSound(Player player)
    {
        if (!Config.Enabled || !Config.MuteOriginalDeathSound) return false;
        if (VoiceVolume.IsMuted) return false;

        try
        {
            // Other players' deaths have no voice line here, so they keep the game's sound.
            if (!LocalContext.IsMe(player) || !IsTargetCharacter(player)) return false;
            if (Config.LinesFor("death").Count == 0) return false;

            VoiceLineLog.Info("Muted the game's own death sound.");
            return true;
        }
        catch (Exception ex)
        {
            VoiceLineLog.Warn($"ShouldMuteOriginalDeathSound failed: {ex.Message}");
            return false;
        }
    }

    public static void OnCombatStart(IRunState runState)
    {
        if (!Config.Enabled) return;

        try
        {
            _isRegentRun = DetectRegentRun(runState);
            _deathPlayed = false;
            VoiceLineLog.Info($"Combat start: regent run = {_isRegentRun}.");
            if (_isRegentRun)
            {
                Play("enterBattle");
            }
        }
        catch (Exception ex)
        {
            VoiceLineLog.Warn($"OnCombatStart failed: {ex.Message}");
        }
    }

    public static void OnCombatVictory(IRunState runState)
    {
        if (!Config.Enabled || !_isRegentRun) return;
        Play("winBattle");
    }

    // Lets the player hear the new volume after moving the slider.
    public static void PlayPreview()
    {
        if (!Config.Enabled) return;

        var lines = Config.LinesFor("enterBattle").Where(path => !string.IsNullOrWhiteSpace(path)).ToList();
        if (lines.Count > 0)
        {
            VoiceLinePlayer.PlayAudio(lines[Rng.Next(lines.Count)], preview: true);
        }
    }

    private static bool DetectRegentRun(IRunState runState)
    {
        try
        {
            var me = LocalContext.GetMe(runState.Players);
            if (me == null) return false;
            return IsTargetCharacter(me);
        }
        catch
        {
            return false;
        }
    }

    private static bool IsTargetCharacter(Player player)
    {
        var characterId = player.Character?.Id.Entry;
        if (string.IsNullOrEmpty(characterId)) return false;
        foreach (var target in Config.TargetCharacterIds)
        {
            if (string.Equals(target, characterId, StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }
        }
        return false;
    }

    private static void PlayDeathOnce()
    {
        lock (Sync)
        {
            if (_deathPlayed) return;
            _deathPlayed = true;
        }
        Play("death", ignoreCooldown: true);
    }

    private static void Play(string eventName, bool ignoreCooldown = false)
    {
        string relativePath;
        lock (Sync)
        {
            if (!ignoreCooldown && IsCoolingDown(eventName)) return;

            var candidates = Config.LinesFor(eventName)
                .Where(path => !string.IsNullOrWhiteSpace(path))
                .ToList();
            if (candidates.Count == 0) return;

            string? picked = null;
            if (candidates.Count > 1 && LastPathByEvent.TryGetValue(eventName, out var lastPath))
            {
                var pool = candidates
                    .Where(c => !string.Equals(c, lastPath, StringComparison.OrdinalIgnoreCase))
                    .ToList();
                if (pool.Count > 0)
                {
                    picked = pool[Rng.Next(pool.Count)];
                }
            }
            relativePath = picked ?? candidates[Rng.Next(candidates.Count)];

            var now = DateTimeOffset.UtcNow;
            _lastPlayed = now;
            LastPlayedByEvent[eventName] = now;
            LastPathByEvent[eventName] = relativePath;
        }

        VoiceLinePlayer.PlayAudio(relativePath);
    }

    private static bool IsCoolingDown(string eventName)
    {
        var now = DateTimeOffset.UtcNow;
        if ((now - _lastPlayed).TotalSeconds < Config.GlobalCooldownSeconds)
        {
            return true;
        }

        return LastPlayedByEvent.TryGetValue(eventName, out var lastPlayed)
            && (now - lastPlayed).TotalSeconds < Config.CooldownFor(eventName);
    }
}
