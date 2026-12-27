using System;
using System.Collections.Generic;
using SaturnData.Notation.Core;

namespace SaturnData.Content.Lists.Music;

/// <summary>
/// A set of five <see cref="Entry">Entries</see>, one for each <see cref="Difficulty"/>.
/// </summary>
public abstract class Song
{
    /// <summary>
    /// The absolute path of the directory containing the files that defined this song.
    /// </summary>
    public string ParentDirectory { get; set; } = "";

    /// <summary>
    /// Returns a collection of all <see cref="Entry">Entries</see> of the Song.
    /// </summary>
    public abstract IEnumerable<Entry> Entries { get; }
}