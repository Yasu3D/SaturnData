using System;
using SaturnData.Content.Items;
using SaturnData.Content.Items.Attributes;

namespace SaturnData.Content.Cosmetics;

public enum SystemMusicType
{
    None = 0,
    Attract = 1,
    Select = 2,
    Result = 3,
    StageUpSelect = 4,
    StageUpSecret = 5,
    MyRoom = 6,
    SeeYou = 7,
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
    /// The absolute filepath of the "attract bgm" audio file.
    /// </summary>
    [SctIgnore]
    public string AbsoluteAudioAttractPath => AbsolutePath(AudioAttractPath);
    
    /// <summary>
    /// The absolute filepath of the "select bgm" audio file.
    /// </summary>
    [SctIgnore]
    public string AbsoluteAudioSelectPath => AbsolutePath(AudioSelectPath);
    
    /// <summary>
    /// The absolute filepath of the "result bgm" audio file.
    /// </summary>
    [SctIgnore]
    public string AbsoluteAudioResultPath => AbsolutePath(AudioResultPath);
    
    /// <summary>
    /// The absolute filepath of the "stage-up select" bgm audio file.
    /// </summary>
    [SctIgnore]
    public string AbsoluteAudioStageUpSelectPath => AbsolutePath(AudioStageUpSelectPath);
    
    /// <summary>
    /// The absolute filepath of the "stage-up secret bgm" audio file.
    /// </summary>
    [SctIgnore]
    public string AbsoluteAudioStageUpSecretPath => AbsolutePath(AudioStageUpSecretPath);

    /// <summary>
    /// The absolute filepath of the "my room bgm" audio file.
    /// </summary>
    [SctIgnore]
    public string AbsoluteAudioMyRoomPath => AbsolutePath(AudioMyRoomPath);
    
    /// <summary>
    /// The absolute filepath of the "see-you bgm" audio file.
    /// </summary>
    [SctIgnore]
    public string AbsoluteAudioSeeYouPath => AbsolutePath(AudioSeeYouPath);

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
                SystemMusicType.Attract => AbsoluteAudioAttractPath,
                SystemMusicType.Select => AbsoluteAudioSelectPath,
                SystemMusicType.Result => AbsoluteAudioResultPath,
                SystemMusicType.StageUpSelect => AbsoluteAudioStageUpSelectPath,
                SystemMusicType.StageUpSecret => AbsoluteAudioStageUpSecretPath,
                SystemMusicType.MyRoom => AbsoluteAudioMyRoomPath,
                SystemMusicType.SeeYou => AbsoluteAudioSeeYouPath,
                _ => throw new ArgumentOutOfRangeException(nameof(systemMusicType), systemMusicType, null),
            };
        }
    }
    
    [SctIgnore]
    protected override string[] Contributors => [Author, Artist];
    
    public override string[] GetAllExternalFilePaths()
    {
        return
        [
            AbsoluteAudioAttractPath,
            AbsoluteAudioSelectPath,
            AbsoluteAudioResultPath,
            AbsoluteAudioStageUpSelectPath,
            AbsoluteAudioStageUpSecretPath,
            AbsoluteAudioSeeYouPath,
        ];
    }
}