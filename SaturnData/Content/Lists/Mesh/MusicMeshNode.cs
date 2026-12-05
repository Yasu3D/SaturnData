using System;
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
    /// Searches for a neighboring <see cref="MusicMeshNode"/> by walking up and down the chain of <see cref="Top"/> and <see cref="Bottom"/> nodes.
    /// </summary>
    /// <param name="predicate">The predicate that defines the conditions of the node to search for.</param>
    /// <returns>The first <see cref="MusicMeshNode"/> that matches the conditions defined by the specified <paramref name="predicate"/>, or <c>null</c> if no match is found.</returns>
    public MusicMeshNode? Find(Predicate<Entry> predicate)
    {
        if (predicate.Invoke(Entry)) return this;
        
        MusicMeshNode? node = this;
        while (node != null)
        {
            if (predicate.Invoke(node.Entry)) return node;
            node = node.Top;
        }

        node = Bottom;
        while (node != null)
        {
            if (predicate.Invoke(node.Entry)) return node;
            node = node.Bottom;
        }
        
        return null;
    }
}