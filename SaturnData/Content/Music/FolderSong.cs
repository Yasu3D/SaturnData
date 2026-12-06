using System;
using System.Collections.Generic;
using SaturnData.Notation.Core;

namespace SaturnData.Content.Music;

/// <summary>
/// A Folder used for standard grouping, within each difficulty.
/// </summary>
public class FolderSong : Folder
{
    /// <summary>
    /// All <see cref="Song">Songs</see> in the folder, unsorted.
    /// </summary>
    public readonly HashSet<Song> Songs = [];

    /// <summary>
    /// Gets or sets the collection of <see cref="Song">Songs</see>
    /// sorted by the metadata of the specified <see cref="Difficulty"/>.
    /// </summary>
    /// <param name="difficulty">The <see cref="Difficulty"/> to access.</param>
    /// <exception cref="ArgumentException">Thrown when <paramref name="difficulty"/> equals <see cref="Difficulty.WorldsEnd"/>.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="difficulty"/> is invalid, or equals <see cref="Difficulty.None"/></exception>
    public IReadOnlyList<Song> this[Difficulty difficulty]
    {
        get => difficulty switch
        {
            Difficulty.Normal    => SongsSortedNormal,
            Difficulty.Hard      => SongsSortedHard,
            Difficulty.Expert    => SongsSortedExpert,
            Difficulty.Inferno   => SongsSortedInferno,
            Difficulty.WorldsEnd => throw new ArgumentException("World's End Entries are not available in Song Folders."),
            _ => throw new ArgumentOutOfRangeException(nameof(difficulty), difficulty, null),
        };
        set
        {
            if      (difficulty == Difficulty.Normal)    { SongsSortedNormal = value; }
            else if (difficulty == Difficulty.Hard)      { SongsSortedHard = value; }
            else if (difficulty == Difficulty.Expert)    { SongsSortedExpert = value; }
            else if (difficulty == Difficulty.Inferno)   { SongsSortedInferno = value; }
            else if (difficulty == Difficulty.WorldsEnd) { throw new ArgumentException("World's End Entries are not available in Song Folders."); }
            else
            {
                throw new ArgumentOutOfRangeException(nameof(difficulty), difficulty, null);
            }
        }
    }
    
    /// <summary>
    /// <see cref="Songs"/>, sorted by Normal difficulty metadata
    /// </summary>
    public IReadOnlyList<Song> SongsSortedNormal = [];
    
    /// <summary>
    /// <see cref="Songs"/>, sorted by Hard difficulty metadata
    /// </summary>
    public IReadOnlyList<Song> SongsSortedHard = [];
    
    /// <summary>
    /// <see cref="Songs"/>, sorted by Expert difficulty metadata
    /// </summary>
    public IReadOnlyList<Song> SongsSortedExpert = [];
    
    /// <summary>
    /// <see cref="Songs"/>, sorted by Inferno difficulty metadata
    /// </summary>
    public IReadOnlyList<Song> SongsSortedInferno = [];
    
    public override bool IsEmpty => Songs.Count == 0;
}