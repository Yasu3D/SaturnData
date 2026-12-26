using System;
using System.Linq;
using SaturnData.Content.Items;
using SaturnData.Content.Items.Attributes;

namespace SaturnData.Content.Cosmetics;

public enum SystemMusicType
{
    None,
    
    Attract,
    Select,
    Result,
    StageUpSelect,
    StageUpSecret,
    MyRoom,
    SeeYou,
}

/// <summary>
/// A set of background songs to play in different scenes.
/// </summary>
public class SystemMusic : CosmeticItem
{
    /// <summary>
    /// The creator of the <see cref="SystemMusic"/>.
    /// </summary>
    [SctLineBreak]
    [SctKey("ARTIST", 16)]
    public string Artist { get; set; } = "";

    /// <summary>
    /// The duration of the attract animation in milliseconds.<br/>
    /// The title screen is revealed at the end of the attract animation,
    /// so for maximum impact it should sync up with a significant event in the attract audio.
    /// </summary>
    [SctKey("ATTRACT_DURATION", 16)]
    public float AttractAnimationDuration { get; set; } = 10000;

    /// <summary>
    /// The tempo of the <see cref="AudioAttractPath"/> audio file, to synchronise various animations to music.
    /// </summary>
    [SctKey("ATTRACT_TEMPO", 16)]
    public float AttractTempo { get; set; } = 120;

    /// <summary>
    /// The local filepath of the "attract bgm" audio file, relative to the <see cref="ContentItem.AbsoluteSourcePath">AbsoluteSourcePath</see>.
    /// </summary>
    [SctLineBreak]
    [SctKey("ATTRACT", 15)]
    public string AudioAttractPath { get; set; } = "";
    
    /// <summary>
    /// The local filepath of the "select bgm" audio file, relative to the <see cref="ContentItem.AbsoluteSourcePath">AbsoluteSourcePath</see>.
    /// </summary>
    [SctKey("SELECT", 15)]
    public string AudioSelectPath { get; set; } = "";
    
    /// <summary>
    /// The local filepath of the "result bgm" audio file, relative to the <see cref="ContentItem.AbsoluteSourcePath">AbsoluteSourcePath</see>.
    /// </summary>
    [SctKey("RESULT", 15)]
    public string AudioResultPath { get; set; } = "";
    
    /// <summary>
    /// The local filepath of the "stage-up select bgm" audio file, relative to the <see cref="ContentItem.AbsoluteSourcePath">AbsoluteSourcePath</see>.
    /// </summary>
    [SctKey("STAGE_UP_SELECT", 15)]
    public string AudioStageUpSelectPath { get; set; } = "";
    
    /// <summary>
    /// The local filepath of the "stage-up secret bgm" audio file, relative to the <see cref="ContentItem.AbsoluteSourcePath">AbsoluteSourcePath</see>.
    /// </summary>
    [SctKey("STAGE_UP_SECRET", 15)]
    public string AudioStageUpSecretPath { get; set; } = "";

    /// <summary>
    /// The local filepath of the "my room bgm" audio file, relative to the <see cref="AbsoluteSourcePath"/>.
    /// </summary>
    [SctKey("MY_ROOM", 15)]
    public string AudioMyRoomPath { get; set; } = "";

    /// <summary>
    /// The local filepath of the "see-you bgm" audio file, relative to the <see cref="ContentItem.AbsoluteSourcePath">AbsoluteSourcePath</see>.
    /// </summary>
    [SctKey("SEE_YOU", 15)]
    public string AudioSeeYouPath { get; set; } = "";
    
    /// <summary>
    /// Gets the absolute path of the music with the specified <see cref="SystemMusicType"/>.
    /// </summary>
    public string this[SystemMusicType systemMusicType]
    {
        get
        {
            return systemMusicType switch
            {
                SystemMusicType.None => "",
                SystemMusicType.Attract => AbsolutePath(AudioAttractPath),
                SystemMusicType.Select => AbsolutePath(AudioSelectPath),
                SystemMusicType.Result => AbsolutePath(AudioResultPath),
                SystemMusicType.StageUpSelect => AbsolutePath(AudioStageUpSelectPath),
                SystemMusicType.StageUpSecret => AbsolutePath(AudioStageUpSecretPath),
                SystemMusicType.MyRoom => AbsolutePath(AudioMyRoomPath),
                SystemMusicType.SeeYou => AbsolutePath(AudioSeeYouPath),
                _ => throw new ArgumentOutOfRangeException(nameof(systemMusicType), systemMusicType, null),
            };
        }
    }
    
    [SctIgnore]
    protected override string[] Contributors => [Author, Artist];
    
    public override string[] GetAllExternalFilePaths()
    {
        SystemMusicType[] values = (SystemMusicType[])Enum.GetValues(typeof(SystemMusicType));
        return values.Select(musicType => this[musicType]).ToArray();
    }
}