namespace SaturnData.Content.Lists;

/// <summary>
/// A struct that keeps track of conflicting content IDs and the path to the associated content file.
/// </summary>
public struct IdConflict
{
    public IdConflict(string id, string existingFilepath, string newFilepath)
    {
        Id = id;
        ExistingFilepath = existingFilepath;
        NewFilepath = newFilepath;
    }

    /// <summary>
    /// The conflicting ID.
    /// </summary>
    public readonly string Id;

    /// <summary>
    /// The absolute filepath of the content file that first defined <see cref="Id"/>.
    /// </summary>
    public readonly string ExistingFilepath;

    /// <summary>
    /// The absolute filepath of the content file that is defining the same <see cref="Id"/> as <see cref="ExistingFilepath"/>, causing a conflict.
    /// </summary>
    public readonly string NewFilepath;
}