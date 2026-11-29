using System;
using System.Collections.Generic;
using System.Linq;
using SaturnData.Content.Music;
using SaturnData.Notation.Core;

namespace SaturnData.Content.Lists.Mesh;

public class MusicMesh
{
    /// <summary>
    /// Invoked whenever <see cref="SelectedNode"/> changes.
    /// </summary>
    public event EventHandler? SelectionChanged;

    /// <summary>
    /// A collection all <see cref="MusicMeshNodes"/> in the mesh.
    /// </summary>
    public readonly Dictionary<(Folder, Entry), MusicMeshNode> Nodes = [];

    /// <summary>
    /// A collection that keeps track of the "first" <see cref="Entry"/> in a <see cref="Folder"/>.
    /// </summary>
    public readonly Dictionary<Folder, MusicMeshItem> FolderEntryPoints = [];
    
    /// <summary>
    /// The currently selected node.
    /// </summary>
    public MusicMeshNode SelectedNode
    {
        get => selectedNode ?? Nodes.Values.FirstOrDefault() ?? fallbackNode;
        set
        {
            if (selectedNode == null) return;
            if (selectedNode == value) return;

            selectedNode = value;
            SelectionChanged?.Invoke(this, EventArgs.Empty);
        }
    }
    private MusicMeshNode? selectedNode = null;
    
    private MusicMeshNode fallbackNode = new(new FolderSong(), new());
    
    /// <summary>
    /// Moves <see cref="SelectedNode"/> one step to the left, if a neighbouring node is available.
    /// </summary>
    public void Left() => SelectedNode = SelectedNode.Left ?? SelectedNode;
    
    /// <summary>
    /// Moves <see cref="SelectedNode"/> one step to the right, if a neighbouring node is available.
    /// </summary>
    public void Right() => SelectedNode = SelectedNode.Right ?? SelectedNode;
    
    /// <summary>
    /// Moves <see cref="SelectedNode"/> one step up, if a neighbouring node is available.
    /// </summary>
    public void Up() => SelectedNode = SelectedNode.Top ?? SelectedNode;
    
    /// <summary>
    /// Moves <see cref="SelectedNode"/> one step down, if a neighbouring node is available.
    /// </summary>
    public void Down() => SelectedNode = SelectedNode.Bottom ?? SelectedNode;

    /// <summary>
    /// Tries to find a <see cref="MusicMeshNode"/> that matches the specified criteria.
    /// </summary>
    /// <param name="folder">The <see cref="Folder"/> the node should be associated with.</param>
    /// <param name="entry">The <see cref="Entry"/> the node should be associated with.</param>
    /// <returns>A matching <see cref="MusicMeshNode"/> if <see cref="Nodes"/> contains a node with the specified criteria, or <c>null</c> if it doesn't.</returns>
    public MusicMeshNode? Find(Folder folder, Entry entry)
    {
        return Nodes.GetValueOrDefault((folder, entry));
    }
    
    /// <summary>
    /// Tries to find a <see cref="MusicMeshNode"/> that matches the specified criteria.
    /// </summary>
    /// <param name="entry">The <see cref="Entry"/> the node should be associated with.</param>
    /// <returns>A matching <see cref="MusicMeshNode"/> if <see cref="Nodes"/> contains a node with the specified criteria, or <c>null</c> if it doesn't.</returns>
    public MusicMeshNode? Find(Entry entry)
    {
        return Nodes.Values.FirstOrDefault(node => node.Entry == entry);
    }
    
    /// <summary>
    /// Tries to select a <see cref="MusicMeshNode"/> that matches the specified criteria.
    /// </summary>
    /// <param name="folder">The <see cref="Folder"/> the node should be associated with.</param>
    /// <param name="entry">The <see cref="Entry"/> the node should be associated with.</param>
    /// <param name="fallback">Should the search fall back to only checking for the <paramref name="entry"/>,
    /// if no node with the specified <paramref name="folder"/> <b>and</b> <paramref name="entry"/> are found?</param>
    public void Select(Folder folder, Entry entry, bool fallback)
    {
        SelectedNode = fallback
            ? Find(folder, entry) ?? Find(entry) ?? SelectedNode
            : Find(folder, entry) ?? SelectedNode;
    }

    /// <summary>
    /// Tries to select a <see cref="MusicMeshNode"/> that matches the specified criteria.
    /// </summary>
    /// <param name="entry">The <see cref="Entry"/> the node should be associated with.</param>
    public void Select(Entry entry)
    {
        SelectedNode = Find(entry) ?? SelectedNode;
    }
}