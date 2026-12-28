# Mesugaki Regent Voice Pack

為《Slay the Spire 2》儲君（Regent）加入由日本聲優 **遠野あお** 配音的
日文語音 MOD。

## 觸發時機

| 事件 | 時機 |
|------|------|
| `enterBattle` | 進入戰鬥 |
| `attack` | 打出攻擊牌 |
| `hurt` | 角色被未擋住的攻擊扣血 |
| `nearDeath` | 同 hurt，但 HP 剩 25% 以下 |
| `death` | HP 歸零（陣亡） |
| `winBattle` | 戰鬥勝利 |

每個事件有多個音檔，隨機抽一個播，**不會連續抽到同一個**。

## 開發背景

這份 README 是給 maintainer / 開發者看的。
玩家面向的英文使用說明在 [`RegentVoiceLines/README.md`](RegentVoiceLines/README.md)。
正式版（含語音）發布在 Steam 工作坊：[Mesugaki Regent Voice Pack](https://steamcommunity.com/sharedfiles/filedetails/?id=3864401360)。

- MOD id／dll 名稱：`MesugakiRegentVoicePack`（上架後不要再改）
- 遊戲內／工作坊顯示名稱：Mesugaki Regent Voice Pack

## 架構

採用 STS2 官方 `MegaCrit.Sts2.Core.Hooks.Hook` 事件 API：

| Hook | 對應事件 |
|------|----------|
| `Hook.BeforeCombatStart(IRunState, CombatState?)` | enterBattle |
| `Hook.AfterDamageReceived(... Creature target, DamageResult result ...)` | hurt / nearDeath / death |
| `Hook.AfterDeath(... Creature creature ...)` | death |
| `Hook.AfterCombatVictory(... CombatRoom)` | winBattle |
| `CardModel.OnPlayWrapper`（instance method patch） | attack |

角色識別走 `Player.Character.Id.Entry == "REGENT"`（在 `BeforeCombatStart` 時
判定一次並快取在 `_isRegentRun`）；玩家本人偵測走 `Creature.IsPlayer` +
`LocalContext.IsMe(creature)`。

## 編譯與部署

需要 `.NET 9 SDK` 與本機 Slay the Spire 2 安裝。

```powershell
cd RegentVoiceLines
dotnet build -c Release
```

CSProj 預設會 deploy 到 `C:\Program Files (x86)\Steam\steamapps\common\Slay the Spire 2\mods\Mesugaki_Regent_Voice_Pack_v<version>\`，
版本號取自 csproj 裡的 `<Version>` 屬性。
要指定不同的遊戲路徑，把 `RegentVoiceLines/local.props.example` 複製成
`RegentVoiceLines/local.props` 並改裡面的 `STS2GamePath`。

## 信用 / 授權

- 配音：**遠野あお**（[X](https://x.com/tonoao0908)）
  - 配音工作委託：<https://voisuko.com/voice-actors/837>
- MOD 開發：DUMP
- 配音版權歸聲優所有，禁止任何形式的重上傳或二次散布，也禁止用於 AI 訓練或語音合成。
- 實況與影片（含有收益的頻道）可以使用本 MOD，歡迎在說明欄標註「CV：遠野あお」。
