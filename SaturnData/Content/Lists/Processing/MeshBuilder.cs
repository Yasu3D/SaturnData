using System.Collections.Generic;
using System.Linq;
using SaturnData.Content.Lists.Mesh;
using SaturnData.Content.Music;
using SaturnData.Notation.Core;

namespace SaturnData.Content.Lists.Processing;

internal static class MeshBuilder
{
    /// <summary>
    /// Builds the <see cref="MusicMesh"/> of the specified <see cref="MusicList"/>.
    /// </summary>
    /// <param name="musicList">The <see cref="MusicList"/> whose <see cref="MusicMesh"/> should be re-built.</param>
    internal static void Build(MusicList musicList)
    {
        var musicMesh = musicList.MusicMesh;
        var folders = musicList.Folders;
        
        Folder selectedFolder = musicMesh.SelectedNode.Folder;
        Entry selectedEntry = musicMesh.SelectedNode.Entry;
        
        musicMesh.Nodes.Clear();
        musicMesh.FolderEntryPoints.Clear();

        MusicMeshGroup? firstMeshGroup = null;
        MusicMeshGroup? previousMeshGroup = null;

        Folder[] filteredFolders = folders.Where(x => !x.IsEmpty).ToArray();
        
        for (int f = 0; f < filteredFolders.Length; f++)
        {
            Folder folder = filteredFolders[f];
            if (folder is FolderEntry folderEntry)
            {
                for (int e = 0; e < folderEntry.EntriesSorted.Count; e++)
                {
                    Entry entry = folderEntry.EntriesSorted[e];
                    
                    MusicMeshNode meshNode1 = new(folder, entry);
                    MusicMeshNode meshNode2 = new(folder, entry);
                    MusicMeshNode meshNode3 = new(folder, entry);
                    MusicMeshNode meshNode4 = new(folder, entry);

                    MusicMeshGroup meshGroup = new()
                    {
                        Normal = meshNode1,
                        Hard = meshNode2,
                        Expert = meshNode3,
                        Inferno = meshNode4,
                    };
                    
                    musicMesh.Nodes[(folder, entry, Difficulty.Normal)] = meshNode1;
                    musicMesh.Nodes[(folder, entry, Difficulty.Hard)] = meshNode2;
                    musicMesh.Nodes[(folder, entry, Difficulty.Expert)] = meshNode3;
                    musicMesh.Nodes[(folder, entry, Difficulty.Inferno)] = meshNode4;
                    
                    // Connect to previous group, if it exists.
                    if (previousMeshGroup != null)
                    {
                        meshNode1.Left = previousMeshGroup.Normal;
                        meshNode2.Left = previousMeshGroup.Hard;
                        meshNode3.Left = previousMeshGroup.Expert;
                        meshNode4.Left = previousMeshGroup.Inferno;
                        
                        previousMeshGroup.Normal!.Right = meshNode1;
                        previousMeshGroup.Hard!.Right = meshNode2;
                        previousMeshGroup.Expert!.Right = meshNode3;
                        previousMeshGroup.Inferno!.Right = meshNode4;
                    }
                    
                    previousMeshGroup = meshGroup;
                    
                    // First group in folder.
                    if (e == 0)
                    {
                        musicMesh.FolderEntryPoints[folder] = meshGroup;

                        // Save first group to connect back to at the end.
                        if (f == 0)
                        {
                            firstMeshGroup = meshGroup;
                        }
                    }
                    
                    // Connect back to first group, if it exists.
                    if (f == filteredFolders.Length - 1 && e == folderEntry.EntriesSorted.Count - 1 && firstMeshGroup != null)
                    {
                        meshNode1.Right = firstMeshGroup.Normal;
                        meshNode2.Right = firstMeshGroup.Hard;
                        meshNode3.Right = firstMeshGroup.Expert;
                        meshNode4.Right = firstMeshGroup.Inferno;
                        
                        firstMeshGroup.Normal!.Left = meshNode1;
                        firstMeshGroup.Hard!.Left = meshNode2;
                        firstMeshGroup.Expert!.Left = meshNode3;
                        firstMeshGroup.Inferno!.Left = meshNode4;
                        
                        firstMeshGroup = null;
                    }
                }
            }
            else if (folder is FolderSong folderSong)
            {
                for (int s = 0; s < folderSong.Songs.Count; s++)
                {
                    MusicMeshGroup meshGroup = new();

                    createNode(Difficulty.Normal);
                    createNode(Difficulty.Hard);
                    createNode(Difficulty.Expert);
                    createNode(Difficulty.Inferno);
                    
                    // Connect to previous group, if it exists.
                    if (previousMeshGroup != null)
                    {
                        previousMeshGroup.Normal!.Right = meshGroup.Normal;
                        previousMeshGroup.Hard!.Right = meshGroup.Hard;
                        previousMeshGroup.Expert!.Right = meshGroup.Expert;
                        previousMeshGroup.Inferno!.Right = meshGroup.Inferno;
                        
                        meshGroup.Normal!.Left = previousMeshGroup.Normal;
                        meshGroup.Hard!.Left = previousMeshGroup.Hard;
                        meshGroup.Expert!.Left = previousMeshGroup.Expert;
                        meshGroup.Inferno!.Left = previousMeshGroup.Inferno;
                    }
                    
                    previousMeshGroup = meshGroup;
                    
                    // First song in folder.
                    if (s == 0)
                    {
                        musicMesh.FolderEntryPoints[folder] = meshGroup;
                        
                        // Save first song to connect back to at the end.
                        if (f == 0)
                        {
                            firstMeshGroup = meshGroup;
                        }
                    }
                    
                    // Connect back to first group, if it exists.
                    if (f == filteredFolders.Length - 1 && s == folderSong.Songs.Count - 1 && firstMeshGroup != null)
                    {
                        firstMeshGroup.Normal!.Left = meshGroup.Normal;
                        firstMeshGroup.Hard!.Left = meshGroup.Hard;
                        firstMeshGroup.Expert!.Left = meshGroup.Expert;
                        firstMeshGroup.Inferno!.Left = meshGroup.Inferno;
                            
                        meshGroup.Normal!.Right = firstMeshGroup.Normal;
                        meshGroup.Hard!.Right = firstMeshGroup.Hard;
                        meshGroup.Expert!.Right = firstMeshGroup.Expert;
                        meshGroup.Inferno!.Right = firstMeshGroup.Inferno;
                        
                        firstMeshGroup = null;
                    }
                    
                    continue;
                    
                    void createNode(Difficulty difficulty)
                    {
                        Song song = folderSong[difficulty][s];
                        Entry entry = song[difficulty];

                        MusicMeshNode meshNode = new(folder, entry);
                        musicMesh.Nodes[(folder, entry, entry.Difficulty)] = meshNode;
                        meshGroup[difficulty] = meshNode;
                    }
                }
            }
        }
        
        // Vertical connections
        foreach (((Folder folder, Entry entry, Difficulty difficulty) key, MusicMeshNode meshNode) in musicMesh.Nodes)
        {
            // Already fully connected.
            if (meshNode.Top != null && meshNode.Bottom != null) continue;
            if (key.entry.Difficulty == Difficulty.Normal && meshNode.Top != null) continue;
            if (key.entry.Difficulty == Difficulty.Inferno && meshNode.Bottom != null) continue;
            
            // World's End difficulty cannot have vertical connections.
            if (key.entry.Difficulty == Difficulty.WorldsEnd) continue;
            
            // No song.
            if (key.entry.Song == null) continue;
            
            Song song = key.entry.Song;
            MusicMeshGroup meshGroup = new()
            {
                Normal    = musicMesh.Find(key.folder, song.Normal, true),
                Hard      = musicMesh.Find(key.folder, song.Hard, true),
                Expert    = musicMesh.Find(key.folder, song.Expert, true),
                Inferno   = musicMesh.Find(key.folder, song.Inferno, true),
            };

            meshGroup.Connect();
        }

        musicMesh.Select(selectedFolder, selectedEntry, true);
    }
}