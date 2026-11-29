using System;
using SaturnData.Notation.Core;
using SaturnData.Content.Music;

namespace SaturnData.Content.Lists.Mesh;

/// <summary>
/// Represents a vertical stack of <see cref="MusicMeshNode">MusicMeshNodes</see>.
/// </summary>
/// <remarks>
/// The <see cref="MusicMeshNode">MusicMeshNodes</see> are not expected to be associated with <see cref="MusicMeshNode.Entry">Entries</see> belonging to the same <see cref="Song"/>.<br/>
/// For example: if the contents of a <see cref="Folder"/> are sorted in a way that orders entries differently for each difficulty,
/// then the associated <see cref="MusicMeshNode.Entry">Entries</see> will not belong to the same <see cref="Song"/>.
/// </remarks>
public class MusicMeshGroup : MusicMeshItem
{
    /// <summary>
    /// The <see cref="MusicMeshNode"/> that appears here when sorting by <see cref="Difficulty.Normal">Normal</see>
    /// difficulty criteria.
    /// </summary>
    public MusicMeshNode? Normal;
    
    /// <summary>
    /// The <see cref="MusicMeshNode"/> that appears here when sorting by <see cref="Difficulty.Hard">Hard</see>
    /// difficulty criteria.
    /// </summary>
    public MusicMeshNode? Hard;
    
    /// <summary>
    /// The <see cref="MusicMeshNode"/> that appears here when sorting by <see cref="Difficulty.Expert">Expert</see>
    /// difficulty criteria.
    /// </summary>
    public MusicMeshNode? Expert;
    
    /// <summary>
    /// The <see cref="MusicMeshNode"/> that appears here when sorting by <see cref="Difficulty.Inferno">Inferno</see>
    /// difficulty criteria.
    /// </summary>
    public MusicMeshNode? Inferno;
    
    /// <summary>
    /// The <see cref="MusicMeshNode"/> that appears here when sorting by <see cref="Difficulty.WorldsEnd">World's End</see>
    /// difficulty criteria.
    /// </summary>
    public MusicMeshNode? WorldsEnd;
    
    /// <summary>
    /// Gets or sets the stack's <see cref="MusicMeshNode"/> by its <see cref="Difficulty"/>.
    /// </summary>
    /// <param name="difficulty">The difficulty to access.</param>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when difficulty is invalid, or equals <see cref="Difficulty.None"/></exception>
    public MusicMeshNode? this[Difficulty difficulty]
    {
        get => difficulty switch
        {
            Difficulty.Normal => Normal,
            Difficulty.Hard => Hard,
            Difficulty.Expert => Expert,
            Difficulty.Inferno => Inferno,
            Difficulty.WorldsEnd => WorldsEnd,
            _ => throw new ArgumentOutOfRangeException(nameof(difficulty), difficulty, null)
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
    /// A helper to vertically connect all neighboring <see cref="MusicMeshNode">MusicMeshNodes</see> in the stack to each other.
    /// </summary>
    /// <remarks>
    /// In normal use, this should only be done if all associated <see cref="MusicMeshNode.Entry">Entries</see> belong to the same <see cref="Song"/>.
    /// </remarks>
    public void Connect()
    {
        if (Normal != null)
        {
            Normal.Top ??= Hard;
        }

        if (Hard != null)
        {
            Hard.Bottom ??= Normal;
            Hard.Top ??= Expert;
        }

        if (Expert != null)
        {
            Expert.Bottom ??= Hard;
            Expert.Top ??= Inferno;
        }

        if (Inferno != null)
        {
            Inferno.Bottom ??= Expert;
            Inferno.Top ??= WorldsEnd;
        }

        if (WorldsEnd != null)
        {
            WorldsEnd.Bottom ??= Inferno;
        }
    }
}