using System;
using System.Linq;
using SaturnData.Content.Items;
using SaturnData.Content.Items.Attributes;

namespace SaturnData.Content.Cosmetics;

public enum SystemSoundType
{
    None,
    
    AlertBad,
    AlertGood,
    
    Login,
    
    LoginCardSuccess,
    LoginCardError,
    
    CycleMode,
    CycleFolder,
    CycleSong,
    CycleOption,
    
    SelectOk,
    SelectBack,
    SelectDenied,
    SelectDecide,
    SelectPreviewSong,
    SelectStartSong,
    SelectStartSongAlt,
    
    FavoriteAdd,
    FavoriteRemove,
    
    LevelUpCount,
    LevelUpCountEnd,
    
    GateCount,
    GateCountEnd,
    
    ItemGet,
    StageUpClear,
    
    ResultScoreCount,
    ResultScoreCountEnd,
    ResultRateBad,
    ResultRateGood,
    
    RhythmGameReady,
    RhythmGameFail,
    RhythmGameClear,
    RhythmGameSpecialClear,
    
    TimerWarning,
    TextboxAppear,
    WindmillSwitch,
}

/// <summary>
/// A set of menu sound effects to play on UI interactions.
/// </summary>
public class SystemSound : CosmeticItem
{
    /// <summary>
    /// The creator of the <see cref="SystemSound"/> pack.
    /// </summary>
    [SctLineBreak]
    [SctKey("ARTIST", 6)]
    public string Artist { get; set; } = "";
    
    /// <summary>
    /// The local filepath of the "alert (bad)" audio file, relative to the <see cref="ContentItem.AbsoluteSourcePath">AbsoluteSourcePath</see>.
    /// </summary>
    [SctLineBreak]
    [SctKey("ALERT_BAD", 10)]
    public string AudioAlertBadPath { get; set; } = "";
    
    /// <summary>
    /// The local filepath of the "alert (good)" audio file, relative to the <see cref="ContentItem.AbsoluteSourcePath">AbsoluteSourcePath</see>.
    /// </summary>
    [SctKey("ALERT_GOOD", 10)]
    public string AudioAlertGoodPath { get; set; } = "";
    
    /// <summary>
    /// The local filepath of the "login" audio file, relative to the <see cref="ContentItem.AbsoluteSourcePath">AbsoluteSourcePath</see>.
    /// </summary>
    [SctLineBreak]
    [SctKey("LOGIN", 18)]
    public string AudioLoginPath { get; set; } = "";

    /// <summary>
    /// The local filepath of the "login card success" audio file, relative to the <see cref="ContentItem.AbsoluteSourcePath">AbsoluteSourcePath</see>.
    /// </summary>
    [SctKey("LOGIN_CARD_SUCCESS", 18)]
    public string AudioLoginCardSuccessPath { get; set; } = "";

    /// <summary>
    /// The local filepath of the "login card error" audio file, relative to the <see cref="ContentItem.AbsoluteSourcePath">AbsoluteSourcePath</see>.
    /// </summary>
    [SctKey("LOGIN_CARD_ERROR", 18)]
    public string AudioLoginCardErrorPath { get; set; } = "";

    /// <summary>
    /// The local filepath of the "cycle mode" audio file, relative to the <see cref="ContentItem.AbsoluteSourcePath">AbsoluteSourcePath</see>.
    /// </summary>
    [SctLineBreak]
    [SctKey("CYCLE_MODE", 12)]
    public string AudioCycleModePath { get; set; } = "";
    
    /// <summary>
    /// The local filepath of the "cycle folder" audio file, relative to the <see cref="ContentItem.AbsoluteSourcePath">AbsoluteSourcePath</see>.
    /// </summary>
    [SctKey("CYCLE_FOLDER", 12)]
    public string AudioCycleFolderPath { get; set; } = "";
    
    /// <summary>
    /// The local filepath of the "cycle song" audio file, relative to the <see cref="ContentItem.AbsoluteSourcePath">AbsoluteSourcePath</see>.
    /// </summary>
    [SctKey("CYCLE_SONG", 12)]
    public string AudioCycleSongPath { get; set; } = "";
    
    /// <summary>
    /// The local filepath of the "cycle option" audio file, relative to the <see cref="ContentItem.AbsoluteSourcePath">AbsoluteSourcePath</see>.
    /// </summary>
    [SctKey("CYCLE_OPTION", 12)]
    public string AudioCycleOptionPath { get; set; } = "";
    
    /// <summary>
    /// The local filepath of the "select ok" audio file, relative to the <see cref="ContentItem.AbsoluteSourcePath">AbsoluteSourcePath</see>.
    /// </summary>
    [SctLineBreak]
    [SctKey("SELECT_OK", 21)]
    public string AudioSelectOkPath { get; set; } = "";
    
    /// <summary>
    /// The local filepath of the "select back" audio file, relative to the <see cref="ContentItem.AbsoluteSourcePath">AbsoluteSourcePath</see>.
    /// </summary>
    [SctKey("SELECT_BACK", 21)]
    public string AudioSelectBackPath { get; set; } = "";
    
    /// <summary>
    /// The local filepath of the "select denied" audio file, relative to the <see cref="ContentItem.AbsoluteSourcePath">AbsoluteSourcePath</see>.
    /// </summary>
    [SctKey("SELECT_DENIED", 21)]
    public string AudioSelectDeniedPath { get; set; } = "";
    
    /// <summary>
    /// The local filepath of the "select decide" audio file, relative to the <see cref="ContentItem.AbsoluteSourcePath">AbsoluteSourcePath</see>.
    /// </summary>
    [SctKey("SELECT_DECIDE", 21)]
    public string AudioSelectDecidePath { get; set; } = "";
    
    /// <summary>
    /// The local filepath of the "select preview song" audio file, relative to the <see cref="ContentItem.AbsoluteSourcePath">AbsoluteSourcePath</see>.
    /// </summary>
    [SctKey("SELECT_PREVIEW_SONG", 21)]
    public string AudioSelectPreviewSongPath { get; set; } = "";
    
    /// <summary>
    /// The local filepath of the "select start song" audio file, relative to the <see cref="ContentItem.AbsoluteSourcePath">AbsoluteSourcePath</see>.
    /// </summary>
    [SctKey("SELECT_START_SONG", 21)]
    public string AudioSelectStartSongPath { get; set; } = "";
    
    /// <summary>
    /// The local filepath of the "select start song alt" audio file, relative to the <see cref="ContentItem.AbsoluteSourcePath">AbsoluteSourcePath</see>.
    /// </summary>
    [SctKey("SELECT_START_SONG_ALT", 21)]
    public string AudioSelectStartSongAltPath { get; set; } = "";
    
    /// <summary>
    /// The local filepath of the "favorite add" audio file, relative to the <see cref="ContentItem.AbsoluteSourcePath">AbsoluteSourcePath</see>.
    /// </summary>
    [SctLineBreak]
    [SctKey("FAVORITE_ADD", 15)]
    public string AudioFavoriteAddPath { get; set; } = "";
    
    /// <summary>
    /// The local filepath of the "favorite remove" audio file, relative to the <see cref="ContentItem.AbsoluteSourcePath">AbsoluteSourcePath</see>.
    /// </summary>
    [SctKey("FAVORITE_REMOVE", 15)]
    public string AudioFavoriteRemovePath { get; set; } = "";
    
    /// <summary>
    /// The local filepath of the "level up count" audio file, relative to the <see cref="ContentItem.AbsoluteSourcePath">AbsoluteSourcePath</see>.
    /// </summary>
    [SctLineBreak]
    [SctKey("LEVELUP_COUNT", 17)]
    public string AudioLevelUpCountPath { get; set; } = "";
    
    /// <summary>
    /// The local filepath of the "level up count end" audio file, relative to the <see cref="ContentItem.AbsoluteSourcePath">AbsoluteSourcePath</see>.
    /// </summary>
    [SctKey("LEVELUP_COUNT_END", 17)]
    public string AudioLevelUpCountEndPath { get; set; } = "";
    
    /// <summary>
    /// The local filepath of the "gate count" audio file, relative to the <see cref="ContentItem.AbsoluteSourcePath">AbsoluteSourcePath</see>.
    /// </summary>
    [SctLineBreak]
    [SctKey("GATE_COUNT", 14)]
    public string AudioGateCountPath { get; set; } = "";
    
    /// <summary>
    /// The local filepath of the "gate count end" audio file, relative to the <see cref="ContentItem.AbsoluteSourcePath">AbsoluteSourcePath</see>.
    /// </summary>
    [SctKey("GATE_COUNT_END", 14)]
    public string AudioGateCountEndPath { get; set; } = "";
    
    /// <summary>
    /// The local filepath of the "item get" audio file, relative to the <see cref="ContentItem.AbsoluteSourcePath">AbsoluteSourcePath</see>.
    /// </summary>
    [SctLineBreak]
    [SctKey("ITEM_GET", 13)]
    public string AudioItemGetPath { get; set; } = "";
    
    /// <summary>
    /// The local filepath of the "stage-up clear" audio file, relative to the <see cref="ContentItem.AbsoluteSourcePath">AbsoluteSourcePath</see>.
    /// </summary>
    [SctKey("STAGEUP_CLEAR", 13)]
    public string AudioStageUpClearPath { get; set; } = "";
    
    /// <summary>
    /// The local filepath of the "score count" audio file, relative to the <see cref="ContentItem.AbsoluteSourcePath">AbsoluteSourcePath</see>.
    /// </summary>
    [SctLineBreak]
    [SctKey("RESULT_SCORE_COUNT", 22)]
    public string AudioResultScoreCountPath { get; set; } = "";
    
    /// <summary>
    /// The local filepath of the "score count end" audio file, relative to the <see cref="ContentItem.AbsoluteSourcePath">AbsoluteSourcePath</see>.
    /// </summary>
    [SctKey("RESULT_SCORE_COUNT_END", 22)]
    public string AudioResultScoreCountEndPath { get; set; } = "";
    
    /// <summary>
    /// The local filepath of the "rate bad" audio file, relative to the <see cref="ContentItem.AbsoluteSourcePath">AbsoluteSourcePath</see>.
    /// </summary>
    [SctKey("RESULT_RATE_BAD", 22)]
    public string AudioResultRateBadPath { get; set; } = "";
    
    /// <summary>
    /// The local filepath of the "rate good" audio file, relative to the <see cref="ContentItem.AbsoluteSourcePath">AbsoluteSourcePath</see>.
    /// </summary>
    [SctKey("RESULT_RATE_GOOD", 22)]
    public string AudioResultRateGoodPath { get; set; } = "";
    
    /// <summary>
    /// The local filepath of the "ready" audio file, relative to the <see cref="ContentItem.AbsoluteSourcePath">AbsoluteSourcePath</see>.
    /// </summary>
    [SctLineBreak]
    [SctKey("RHYTHM_GAME_READY", 25)]
    public string AudioRhythmGameReadyPath { get; set; } = "";
    
    /// <summary>
    /// The local filepath of the "fail" audio file, relative to the <see cref="ContentItem.AbsoluteSourcePath">AbsoluteSourcePath</see>.
    /// </summary>
    [SctKey("RHYTHM_GAME_FAIL", 25)]
    public string AudioRhythmGameFailPath { get; set; } = "";
    
    /// <summary>
    /// The local filepath of the "clear" audio file, relative to the <see cref="ContentItem.AbsoluteSourcePath">AbsoluteSourcePath</see>.
    /// </summary>
    [SctKey("RHYTHM_GAME_CLEAR", 25)]
    public string AudioRhythmGameClearPath { get; set; } = "";
    
    /// <summary>
    /// The local filepath of the "special clear" audio file, relative to the <see cref="ContentItem.AbsoluteSourcePath">AbsoluteSourcePath</see>.
    /// </summary>
    [SctKey("RHYTHM_GAME_SPECIAL_CLEAR", 25)]
    public string AudioRhythmGameSpecialClearPath { get; set; } = "";
    
    /// <summary>
    /// The local filepath of the "timer warning" audio file, relative to the <see cref="ContentItem.AbsoluteSourcePath">AbsoluteSourcePath</see>.
    /// </summary>
    [SctLineBreak]
    [SctKey("TIMER_WARNING", 15)]
    public string AudioTimerWarningPath { get; set; } = "";
    
    /// <summary>
    /// The local filepath of the "textbox appear" audio file, relative to the <see cref="ContentItem.AbsoluteSourcePath">AbsoluteSourcePath</see>.
    /// </summary>
    [SctKey("TEXTBOX_APPEAR", 15)]
    public string AudioTextboxAppearPath { get; set; } = "";
    
    /// <summary>
    /// The local filepath of the "windmill switch" audio file, relative to the <see cref="ContentItem.AbsoluteSourcePath">AbsoluteSourcePath</see>.
    /// </summary>
    [SctKey("WINDMILL_SWITCH", 15)]
    public string AudioWindmillSwitchPath { get; set; } = "";
    
    /// <summary>
    /// Gets the absolute path of the sound with the specified <see cref="SystemSoundType"/>.
    /// </summary>
    public string this[SystemSoundType systemSoundType]
    {
        get
        {
            return systemSoundType switch
            {
                SystemSoundType.None => "",
                SystemSoundType.Login => AbsolutePath(AudioLoginPath),
                SystemSoundType.AlertBad => AbsolutePath(AudioAlertBadPath),
                SystemSoundType.AlertGood => AbsolutePath(AudioAlertGoodPath),
                SystemSoundType.LoginCardSuccess => AbsolutePath(AudioLoginCardSuccessPath),
                SystemSoundType.LoginCardError => AbsolutePath(AudioLoginCardErrorPath),
                SystemSoundType.CycleMode => AbsolutePath(AudioCycleModePath),
                SystemSoundType.CycleFolder => AbsolutePath(AudioCycleFolderPath),
                SystemSoundType.CycleSong => AbsolutePath(AudioCycleSongPath),
                SystemSoundType.CycleOption => AbsolutePath(AudioCycleOptionPath),
                SystemSoundType.SelectOk => AbsolutePath(AudioSelectOkPath),
                SystemSoundType.SelectBack => AbsolutePath(AudioSelectBackPath),
                SystemSoundType.SelectDenied => AbsolutePath(AudioSelectDeniedPath),
                SystemSoundType.SelectDecide => AbsolutePath(AudioSelectDecidePath),
                SystemSoundType.SelectPreviewSong => AbsolutePath(AudioSelectPreviewSongPath),
                SystemSoundType.SelectStartSong => AbsolutePath(AudioSelectStartSongPath),
                SystemSoundType.SelectStartSongAlt => AbsolutePath(AudioSelectStartSongAltPath),
                SystemSoundType.FavoriteAdd => AbsolutePath(AudioFavoriteAddPath),
                SystemSoundType.FavoriteRemove => AbsolutePath(AudioFavoriteRemovePath),
                SystemSoundType.LevelUpCount => AbsolutePath(AudioLevelUpCountPath),
                SystemSoundType.LevelUpCountEnd => AbsolutePath(AudioLevelUpCountEndPath),
                SystemSoundType.GateCount => AbsolutePath(AudioGateCountPath),
                SystemSoundType.GateCountEnd => AbsolutePath(AudioGateCountEndPath),
                SystemSoundType.ItemGet => AbsolutePath(AudioItemGetPath),
                SystemSoundType.StageUpClear => AbsolutePath(AudioStageUpClearPath),
                SystemSoundType.ResultScoreCount => AbsolutePath(AudioResultScoreCountPath),
                SystemSoundType.ResultScoreCountEnd => AbsolutePath(AudioResultScoreCountEndPath),
                SystemSoundType.ResultRateBad => AbsolutePath(AudioResultRateBadPath),
                SystemSoundType.ResultRateGood => AbsolutePath(AudioResultRateGoodPath),
                SystemSoundType.RhythmGameReady => AbsolutePath(AudioRhythmGameReadyPath),
                SystemSoundType.RhythmGameFail => AbsolutePath(AudioRhythmGameFailPath),
                SystemSoundType.RhythmGameClear => AbsolutePath(AudioRhythmGameClearPath),
                SystemSoundType.RhythmGameSpecialClear => AbsolutePath(AudioRhythmGameSpecialClearPath),
                SystemSoundType.TimerWarning => AbsolutePath(AudioTimerWarningPath),
                SystemSoundType.TextboxAppear => AbsolutePath(AudioTextboxAppearPath),
                SystemSoundType.WindmillSwitch => AbsolutePath(AudioWindmillSwitchPath),
                _ => throw new ArgumentOutOfRangeException(nameof(systemSoundType), systemSoundType, null),
            };
        }
    }
    
    [SctIgnore]
    protected override string[] Contributors => [Author, Artist];
    
    public override string[] GetAllExternalFilePaths()
    {
        SystemSoundType[] values = (SystemSoundType[])Enum.GetValues(typeof(SystemMusicType));
        return values.Select(musicType => this[musicType]).ToArray();
    }
}