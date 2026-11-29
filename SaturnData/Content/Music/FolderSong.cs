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
    public HashSet<Song> Songs = [];

    /// <summary>
    /// Gets or sets the collection of <see cref="Song">Songs</see>
    /// sorted by the metadata of the specified <see cref="Difficulty"/>.
    /// </summary>
    /// <param name="difficulty">The <see cref="Difficulty"/> to access.</param>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when difficulty is invalid, or equals <see cref="Difficulty.None"/></exception>
    public IReadOnlyList<Song> this[Difficulty difficulty]
    {
        get => difficulty switch
        {
            Difficulty.Normal    => SongsSortedNormal,
            Difficulty.Hard      => SongsSortedHard,
            Difficulty.Expert    => SongsSortedExpert,
            Difficulty.Inferno   => SongsSortedInferno,
            Difficulty.WorldsEnd => SongsSortedWorldsEnd,
            _ => throw new ArgumentOutOfRangeException(nameof(difficulty), difficulty, null),
        };
        set
        {
            if      (difficulty == Difficulty.Normal)    { SongsSortedNormal = value; }
            else if (difficulty == Difficulty.Hard)      { SongsSortedHard = value; }
            else if (difficulty == Difficulty.Expert)    { SongsSortedExpert = value; }
            else if (difficulty == Difficulty.Inferno)   { SongsSortedInferno = value; }
            else if (difficulty == Difficulty.WorldsEnd) { SongsSortedWorldsEnd = value; }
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
    
    /// <summary>
    /// <see cref="Songs"/>, sorted by World's End difficulty metadata
    /// </summary>
    public IReadOnlyList<Song> SongsSortedWorldsEnd = [];
    
    public override bool IsEmpty => Songs.Count == 0;
}