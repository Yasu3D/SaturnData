using System;
using System.Collections.Generic;
using SaturnData.Notation.Core;

namespace SaturnData.Content.Lists.Music;

/// <summary>
/// A set of five <see cref="Entry">Entries</see>, one for each <see cref="Difficulty"/>.
/// </summary>
public class Song
{
    public Song(Entry normal, Entry hard, Entry expert, Entry inferno, List<Entry> worldsEnd)
    {
        Normal = normal;
        Hard = hard;
        Expert = expert;
        Inferno = inferno;
        WorldsEnd = worldsEnd;
    }
    
    /// <summary>
    /// The absolute path of the directory containing the files that defined this song.
    /// </summary>
    public string ParentDirectory { get; set; } = "";

    /// <summary>
    /// Gets or sets the Song's <see cref="Entry"/> by its <see cref="Difficulty"/>.
    /// </summary>
    /// <param name="difficulty">The difficulty to access.</param>
    /// <exception cref="ArgumentException">Thrown when <paramref name="difficulty"/> equals <see cref="Difficulty.WorldsEnd"/>.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when difficulty is invalid, or equals <see cref="Difficulty.None"/> or <see cref="Difficulty.WorldsEnd"/></exception>
    public Entry this[Difficulty difficulty]
    {
        get => difficulty switch
        {
            Difficulty.Normal    => Normal!,
            Difficulty.Hard      => Hard!,
            Difficulty.Expert    => Expert!,
            Difficulty.Inferno   => Inferno!,
            Difficulty.WorldsEnd => throw new ArgumentException("A Song can hold multiple World's End Entries. You should access the collection directly with Song.WorldsEnd."),
            _ => throw new ArgumentOutOfRangeException(nameof(difficulty), difficulty, null),
        };
        set
        {
            if      (difficulty == Difficulty.Normal)    { Normal = value; }
            else if (difficulty == Difficulty.Hard)      { Hard = value; }
            else if (difficulty == Difficulty.Expert)    { Expert = value; }
            else if (difficulty == Difficulty.Inferno)   { Inferno = value; }
            else if (difficulty == Difficulty.WorldsEnd) { throw new ArgumentException("A Song can hold multiple World's End Entries. You should access the collection directly with Song.WorldsEnd."); }
            else
            {
                throw new ArgumentOutOfRangeException(nameof(difficulty), difficulty, null);
            }
        }
    }
    
    /// <summary>
    /// The Normal difficulty of the song.
    /// </summary>
    public Entry Normal;

    /// <summary>
    /// The Hard difficulty of the song.
    /// </summary>
    public Entry Hard;

    /// <summary>
    /// The Expert difficulty of the song.
    /// </summary>
    public Entry Expert;
    
    /// <summary>
    /// The Inferno difficulty of the song.
    /// </summary>
    public Entry Inferno;

    /// <summary>
    /// The World's End difficulties of the song.
    /// </summary>
    /// <remarks>
    /// World's End is a special difficulty category that can contain multiple charts per song.
    /// Each one will appear as an individual entry in a folder exclusively designated for
    /// World's End charts, separate from all other entries.
    /// </remarks>
    public readonly List<Entry> WorldsEnd;
    
    /// <summary>
    /// Returns a collection of all difficulties.
    /// </summary>
    public IEnumerable<Entry> Entries => [Normal, Hard, Expert, Inferno, ..WorldsEnd];
}