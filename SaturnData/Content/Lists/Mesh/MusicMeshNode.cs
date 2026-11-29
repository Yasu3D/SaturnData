using System.Collections.Generic;
using System.Linq;
using SaturnData.Content.Music;
using SaturnData.Notation.Core;

namespace SaturnData.Content.Lists.Mesh;

public class MusicMeshNode : MusicMeshItem
{
    public MusicMeshNode(Folder folder, Entry entry)
    {
        Folder = folder;
        Entry = entry;
    }
    
    /// <summary>
    /// The <see cref="Folder"/> associated with this node.
    /// </summary>
    public readonly Folder Folder;
    
    /// <summary>
    /// The <see cref="Entry"/> associated with this node.
    /// </summary>
    public readonly Entry Entry;

    /// <summary>
    /// The node to the left of the current node, representing a neighboring <see cref="Entry"/> or <see cref="Song"/>.
    /// </summary>
    public MusicMeshNode? Left = null;

    /// <summary>
    /// The node to the right of the current node, representing a neighboring <see cref="Entry"/> or <see cref="Song"/>.
    /// </summary>
    public MusicMeshNode? Right = null;

    /// <summary>
    /// The node above the current node, representing a higher <see cref="Difficulty"/> of the same <see cref="Song"/>.
    /// </summary>
    public MusicMeshNode? Top = null;

    /// <summary>
    /// The node below the current node, representing a lower <see cref="Difficulty"/> of the same <see cref="Song"/>.
    /// </summary>
    public MusicMeshNode? Bottom = null;

    /// <summary>
    /// Finds the first neighboring <see cref="MusicMeshNode"/> with the specified <see cref="Difficulty"/>
    /// by walking up and down the chain of <see cref="Top"/> and <see cref="Bottom"/> nodes.
    /// </summary>
    /// <param name="difficulty">The difficulty to look for.</param>
    /// <returns>The first <see cref="MusicMeshNode"/> with the specified <see cref="Difficulty"/>, or <c>null</c> if none are found.</returns>
    public MusicMeshNode? FindDifficulty(Difficulty difficulty)
    {
        if (Entry.Difficulty == difficulty) return this;
        
        MusicMeshNode? node = this;
        while (node != null)
        {
            if (node.Entry.Difficulty == difficulty) return node;
            node = node.Top;
        }

        node = Bottom;
        while (node != null)
        {
            if (node.Entry.Difficulty == difficulty) return node;
            node = node.Bottom;
        }

        return null;
    }
}