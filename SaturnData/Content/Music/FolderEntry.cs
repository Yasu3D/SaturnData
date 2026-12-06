using System.Collections.Generic;
using SaturnData.Notation.Core;

namespace SaturnData.Content.Music;

public class FolderEntry : Folder
{
    /// <summary>
    /// All <see cref="Entry">Entries</see> in the folder, unsorted.
    /// </summary>
    public readonly HashSet<Entry> Entries = [];

    /// <summary>
    /// <see cref="Entries"/>, sorted by specific criteria.
    /// </summary>
    public IReadOnlyList<Entry> EntriesSorted = [];
    
    public override bool IsEmpty => Entries.Count == 0;
}