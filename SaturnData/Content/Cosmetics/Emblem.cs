using SaturnData.Content.Items;
using SaturnData.Content.Items.Attributes;

namespace SaturnData.Content.Cosmetics;

/// <summary>
/// A secondary icon to display on the user profile, often denoting a stage up clear.
/// </summary>
public class Emblem : CosmeticItem
{
    /// <summary>
    /// The creator of the <see cref="Emblem"/> image.
    /// </summary>
    [SctLineBreak]
    [SctKey("ARTIST", 10)]
    public string Artist { get; set; } = "";

    /// <summary>
    /// The local filepath of the <see cref="Emblem"/> image, relative to the <see cref="ContentItem.AbsoluteSourcePath">AbsoluteSourcePath</see>.
    /// </summary>
    [SctKey("IMAGE_PATH", 10)]
    public string ImagePath { get; set; } = "";

    /// <summary>
    /// The absolute filepath of the <see cref="Emblem"/> image.
    /// </summary>
    [SctIgnore]
    public string AbsoluteImagePath => AbsolutePath(ImagePath);
    
    [SctIgnore]
    protected override string[] Contributors => [Author, Artist];
    
    public override string[] GetAllExternalFilePaths()
    {
        return
        [
            AbsoluteImagePath,
        ];
    }
}