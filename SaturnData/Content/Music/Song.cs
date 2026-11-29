using System;
using System.Collections.Generic;
using SaturnData.Notation.Core;

namespace SaturnData.Content.Music;

/// <summary>
/// A set of five <see cref="Entry">Entries</see>, one for each <see cref="Difficulty"/>.
/// </summary>
public class Song
{
    public Song(Entry normal, Entry hard, Entry expert, Entry inferno, Entry worldsEnd)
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
    /// <exception cref="ArgumentOutOfRangeException">Thrown when difficulty is invalid, or equals <see cref="Difficulty.None"/></exception>
    public Entry this[Difficulty difficulty]
    {
        get => difficulty switch
        {
            Difficulty.Normal    => Normal,
            Difficulty.Hard      => Hard,
            Difficulty.Expert    => Expert,
            Difficulty.Inferno   => Inferno,
            Difficulty.WorldsEnd => WorldsEnd,
            _ => throw new ArgumentOutOfRangeException(nameof(difficulty), difficulty, null),
        };
        set
        {
            if      (difficulty == Difficulty.Normal)    { Normal = value; }
            else if (difficulty == Difficulty.Hard)      { Hard = value; }
            else if (difficulty == Difficulty.Expert)    { Expert = value; }
            else if (difficulty == Difficulty.Inferno)   { Inferno = value; }
            else if (difficulty == Difficulty.WorldsEnd) { WorldsEnd = value; }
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
    /// The World's End difficulty of the song.
    /// </summary>
    public Entry WorldsEnd;
    
    /// <summary>
    /// Returns a collection of all difficulties.
    /// </summary>
    public IEnumerable<Entry> Entries => [Normal, Hard, Expert, Inferno, WorldsEnd];
}