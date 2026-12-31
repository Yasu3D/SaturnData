using SaturnData.Content.Items;
using SaturnData.Content.Items.Attributes;

namespace SaturnData.Content.Cosmetics;
/// <summary>
/// 
/// </summary>
public class JudgementLineColor : CosmeticItem
{
    /// <summary>
    /// The local filepath of the <see cref="JudgementLineColor"/> gradient image, relative to the <see cref="ContentItem.AbsoluteSourcePath">AbsoluteSourcePath</see>.
    /// </summary>
    [SctLineBreak]
    [SctKey("IMAGE_PATH", 10)]
    public string ImagePath { get; set; } = "";

    /// <summary>
    /// The color of the session info.
    /// </summary>
    [SctLineBreak]
    [SctKey("SESSION_INFO_COLOR",20)]
    public uint SessionInfoColor { get; set; } = 0xFFF765B5;

    /// <summary>
    /// The color of the top display label.
    /// </summary>
    [SctKey("TOP_LABEL_COLOR",20)]
    public uint TopDisplayLabelColor { get; set; } = 0xFFB55508;

    /// <summary>
    /// The color of the top display value, if the score is greater than or equal to the personal best.
    /// </summary>
    [SctKey("TOP_OVER_BEST_COLOR",20)]
    public uint TopDisplayValueAboveBestColor { get; set; } = 0xFFFFA600;

    /// <summary>
    /// The color of the top display value, if the score is less than the personal best.
    /// </summary>
    [SctKey("TOP_UNDER_BEST_COLOR",20)]
    public uint TopDisplayValueBelowBestColor { get; set; } = 0xFFA0433D;
    
    /// <summary>
    /// The color of the song title.
    /// </summary>
    [SctKey("TITLE_COLOR",20)]
    public uint TitleColor { get; set; } = 0xFFF765B5;
    
    /// <summary>
    /// The absolute filepath of the <see cref="JudgementLineColor"/> gradient image.
    /// </summary>
    [SctIgnore]
    public string AbsoluteImagePath => AbsolutePath(ImagePath);
    
    [SctIgnore]
    protected override string[] Contributors => [Author];
    
    public override string[] GetAllExternalFilePaths()
    {
        return
        [
            AbsoluteImagePath,
        ];
    }
}