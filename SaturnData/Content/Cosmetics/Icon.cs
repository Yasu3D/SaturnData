using SaturnData.Content.Items;
using SaturnData.Content.Items.Attributes;

namespace SaturnData.Content.Cosmetics;

public enum IconTheme
{
    Standard = 0,
    WorldsEnd = 1,
}

/// <summary>
/// A primary icon to display on the user profile. Acts like a profile picture.
/// </summary>
public class Icon : CosmeticItem
{
    /// <summary>
    /// The creator of the <see cref="Icon"/> image.
    /// </summary>
    [SctLineBreak]
    [SctKey("ARTIST", 14)]
    public string Artist { get; set; } = "";

    /// <summary>
    /// The local filepath of the <see cref="Icon"/> image, relative to the <see cref="ContentItem.AbsoluteSourcePath">AbsoluteSourcePath</see>.
    /// </summary>
    [SctKey("IMAGE_PATH", 14)]
    public string ImagePath { get; set; } = "";

    /// <summary>
    /// Should the <see cref="Icon"/> be automatically shaded in SATURN?
    /// </summary>
    [SctKey("ENABLE_SHADING", 14)]
    public bool EnableShading { get; set; } = false;

    /// <summary>
    /// The theme to apply to the <see cref="Icon"/> for a special appearance.
    /// </summary>
    public IconTheme IconTheme { get; set; } = IconTheme.Standard;
    
    /// <summary>
    /// The absolute filepath of the <see cref="Icon"/> image.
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