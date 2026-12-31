using System.Collections.Generic;
using System.Linq;
using SaturnData.Content.Cosmetics.NavigatorData;
using SaturnData.Content.Items;
using SaturnData.Content.Items.Attributes;

namespace SaturnData.Content.Cosmetics;

public enum NavigatorExpression
{
    Neutral = 0,
    Amazed = 1,
    Troubled = 2,
    Surprised = 3,
    Startled = 4,
    Angry = 5,
    Laughing = 6,
    Smiling = 7,
    Grinning = 8,
}

public enum NavigatorBlinkState
{
    Open = 0,
    HalfClose = 1,
    Closed = 2,
}

/// <summary>
/// A character that accompanies the user throughout gameplay.
/// </summary>
public class Navigator : CosmeticItem
{
    /// <summary>
    /// The creator of the <see cref="Navigator"/> artwork.
    /// </summary>
    [SctLineBreak]
    [SctKey("ARTIST", 14)]
    public string Artist { get; set; } = "";

    /// <summary>
    /// The voice actor of the <see cref="Navigator"/> voice lines.
    /// </summary>
    [SctKey("VOICE", 14)]
    public string Voice { get; set; } = "";

    /// <summary>
    /// The width and height in pixels of the in-game base UI element.
    /// </summary>
    [SctLineBreak]
    [SctKey("SIZE", 14)]
    public NavigatorSize Size { get; set; } = new(1024, 1024);

    /// <summary>
    /// The position offset in pixels of the in-game base UI element.
    /// </summary>
    [SctKey("OFFSET", 14)]
    public NavigatorOffset Offset { get; set; } = new(0, 0);

    /// <summary>
    /// The margin in pixels to apply to the in-game face UI element.
    /// </summary>
    [SctKey("MARGIN", 14)]
    public NavigatorMargin FaceMargin { get; set; } = new(0, 0, 0, 0);

    /// <summary>
    /// The time between blinks in milliseconds.
    /// </summary>
    [SctLineBreak]
    [SctKey("BLINK_INTERVAL", 14)]
    public float BlinkAnimationInterval { get; set; } = 5000;
    
    /// <summary>
    /// The duration of a blink in milliseconds.
    /// </summary>
    [SctKey("BLINK_DURATION", 14)]
    public float BlinkAnimationDuration { get; set; } = 250;

    /// <summary>
    /// Makes voice lines more frequent, and makes the Navigator circumvent any attempt to shut them up.
    /// </summary>
    [SctLineBreak]
    [SctKey("NOISY", 14)]
    public bool IsNoisy { get; set; } = false;

    /// <summary>
    /// The local filepaths of the <see cref="Navigator"/> artwork images, relative to the <see cref="ContentItem.AbsoluteSourcePath">AbsoluteSourcePath</see>.
    /// </summary>
    [SctLineBreak]
    [SctKey("TEXTURES", 0)]
    public Dictionary<string, string> TexturePaths { get; set; } = new()
    {
        ["icon"] = "",
        ["body"] = "",
        ["face_neutral_a"] = "",
        ["face_neutral_b"] = "",
        ["face_neutral_c"] = "",
        ["face_amazed_a"] = "",
        ["face_amazed_b"] = "",
        ["face_amazed_c"] = "",
        ["face_angry_a"] = "",
        ["face_angry_b"] = "",
        ["face_angry_c"] = "",
        ["face_grinning_a"] = "",
        ["face_grinning_b"] = "",
        ["face_grinning_c"] = "",
        ["face_laughing_a"] = "",
        ["face_laughing_b"] = "",
        ["face_laughing_c"] = "",
        ["face_smiling_a"] = "",
        ["face_smiling_b"] = "",
        ["face_smiling_c"] = "",
        ["face_startled_a"] = "",
        ["face_startled_b"] = "",
        ["face_startled_c"] = "",
        ["face_surprised_a"] = "",
        ["face_surprised_b"] = "",
        ["face_surprised_c"] = "",
        ["face_troubled_a"] = "",
        ["face_troubled_b"] = "",
        ["face_troubled_c"] = "",
        ["seeyou_standard_good"] = "",
        ["seeyou_standard_neutral"] = "",
        ["seeyou_standard_bad"] = "",
        ["seeyou_stageup_clear"] = "",
        ["seeyou_stageup_failed"] = "",
        ["led_seeyou_standard_good"] = "",
        ["led_seeyou_standard_neutral"] = "",
        ["led_seeyou_standard_bad"] = "",
        ["led_seeyou_stageup_clear"] = "",
        ["led_seeyou_stageup_failed"] = "",
    };

    /// <summary>
    /// The collection of textbox dialogues and accompanying voice lines, grouped by language.
    /// </summary>
    [SctLineBreak]
    [SctKey(["WRITING", "DIALOGUES"], 0)]
    public NavigatorWriting Writing { get; set; } = new();
    
    /// <summary>
    /// Returns the absolute filepath of a <see cref="Navigator"/> artwork image.
    /// </summary>
    /// <param name="key">The key of the texture.</param>
    public string AbsoluteTexturePath(string key)
    {
        string localPath = TexturePaths.GetValueOrDefault(key, "");
        return AbsolutePath(localPath);
    }

    /// <summary>
    /// Returns the absolute filepath of a <see cref="NavigatorLine"/>'s audio path.
    /// </summary>
    /// <param name="line">The <see cref="NavigatorLine"/> to take the audio path from.</param>
    /// <returns></returns>
    public string AbsoluteAudioPath(NavigatorLine line) => AbsolutePath(line.AudioPath);
    
    [SctIgnore]
    protected override string[] Contributors => [Author, Artist, Voice];
    
    public override string[] GetAllExternalFilePaths()
    {
        HashSet<string> files = new();

        foreach (string path in TexturePaths.Values)
        {
            files.Add(AbsolutePath(path));
        }
        
        foreach (NavigatorLanguage language in Writing.Languages.Values)
        foreach (NavigatorDialogue dialogue in language.Dialogues.Values)
        foreach (NavigatorLine line in dialogue.Lines)
        {
            files.Add(AbsolutePath(line.AudioPath));
        }

        return files.ToArray();
    }
}