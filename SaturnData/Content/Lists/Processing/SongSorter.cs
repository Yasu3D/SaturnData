using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using SaturnData.Content.Music;
using SaturnData.Notation.Core;

namespace SaturnData.Content.Lists.Processing;

internal static class SongSorter
{
    /// <summary>
    /// Organizes the contents of all <see cref="Folder">Folders</see> in the specified <see cref="MusicList"/>, according to <see cref="MusicList.SongSortType"/>.
    /// </summary>
    /// <param name="musicList">The <see cref="MusicList"/> whose <see cref="Folder"/> contents should be organized.</param>
    internal static void Sort(MusicList musicList)
    {
        var folders = musicList.Folders;
        SongSortType songSortType = musicList.SongSortType;

        if (songSortType == SongSortType.Directory)
        {
            SortByDirectory(folders);
        }
        else if (songSortType == SongSortType.Title)
        {
            SortByString(folders, ReadingOrDefault);
        }
        else if (songSortType == SongSortType.Artist)
        {
            SortByString(folders, x => x.Artist);
        }
        else if (songSortType == SongSortType.NotesDesigner)
        {
            SortByString(folders, x => x.NotesDesigner);
        }
        else if (songSortType == SongSortType.Tempo)
        {
            SortByTempo(folders);
        }
        else if (songSortType == SongSortType.Level)
        {
            SortByLevel(folders);
        }
    }

    private static void SortByDirectory(List<Folder> folders)
    {
        foreach (Folder folder in folders)
        {
            if (folder is FolderEntry folderEntry)
            {
                folderEntry.EntriesSorted = folderEntry.Entries.OrderBy(entry => entry.RootDirectory).ToList();
            }
            else if (folder is FolderSong folderSong)
            {
                folderSong.SongsSortedNormal    = folderSong.Songs.OrderBy(song => song.Normal.RootDirectory).ToList();
                folderSong.SongsSortedHard      = folderSong.Songs.OrderBy(song => song.Hard.RootDirectory).ToList();
                folderSong.SongsSortedExpert    = folderSong.Songs.OrderBy(song => song.Expert.RootDirectory).ToList();
                folderSong.SongsSortedInferno   = folderSong.Songs.OrderBy(song => song.Inferno.RootDirectory).ToList();
            }
        }
    }

    private static void SortByString(List<Folder> folders, Func<Entry, string> func)
    {
        foreach (Folder folder in folders)
        {
            if (folder is FolderEntry folderEntry)
            {
                folderEntry.EntriesSorted = folderEntry.Entries.OrderBy(func.Invoke).ToList();
            }
            else if (folder is FolderSong folderSong)
            {
                folderSong.SongsSortedNormal    = folderSong.Songs.OrderBy(song => func.Invoke(song.Normal)).ToList();
                folderSong.SongsSortedHard      = folderSong.Songs.OrderBy(song => func.Invoke(song.Hard)).ToList();
                folderSong.SongsSortedExpert    = folderSong.Songs.OrderBy(song => func.Invoke(song.Expert)).ToList();
                folderSong.SongsSortedInferno   = folderSong.Songs.OrderBy(song => func.Invoke(song.Inferno)).ToList();
            }
        }
    }

    private static void SortByTempo(List<Folder> folders)
    {
        foreach (Folder folder in folders)
        {
            if (folder is FolderEntry folderEntry)
            {
                folderEntry.EntriesSorted = folderEntry.Entries.OrderBy(entry => getTempo(entry.BpmMessage)).ToList();
            }
            else if (folder is FolderSong folderSong)
            {
                folderSong.SongsSortedNormal    = folderSong.Songs.OrderBy(song => getTempo(song.Normal.BpmMessage)).ToList();
                folderSong.SongsSortedHard      = folderSong.Songs.OrderBy(song => getTempo(song.Hard.BpmMessage)).ToList();
                folderSong.SongsSortedExpert    = folderSong.Songs.OrderBy(song => getTempo(song.Expert.BpmMessage)).ToList();
                folderSong.SongsSortedInferno   = folderSong.Songs.OrderBy(song => getTempo(song.Inferno.BpmMessage)).ToList();
            }
        }

        return;
        
        float getTempo(string? bpmMessage)
            {
                if (bpmMessage == null) return -1;
                
                try
                {
                    MatchCollection matches = Regex.Matches(bpmMessage, @"\d+[,\.]?\d*");

                    float value = -1;
                    foreach (Match match in matches)
                    {
                        try
                        {
                            value = Math.Max(value, Convert.ToSingle(match.Value, CultureInfo.InvariantCulture));
                        }
                        catch
                        {
                            // Don't throw.
                        }
                    }
                    
                    return value;
                }
                catch
                {
                    return -1;
                }
            }
    }

    private static void SortByLevel(List<Folder> folders)
    {
        foreach (Folder folder in folders)
        {
            if (folder is FolderEntry folderEntry)
            {
                folderEntry.EntriesSorted = folderEntry.Entries.OrderBy(entry => entry.Level).ToList();
            }
            else if (folder is FolderSong folderSong)
            {
                folderSong.SongsSortedNormal    = folderSong.Songs.OrderBy(song => song.Normal.Level).ToList();
                folderSong.SongsSortedHard      = folderSong.Songs.OrderBy(song => song.Hard.Level).ToList();
                folderSong.SongsSortedExpert    = folderSong.Songs.OrderBy(song => song.Expert.Level).ToList();
                folderSong.SongsSortedInferno   = folderSong.Songs.OrderBy(song => song.Inferno.Level).ToList();
            }
        }
    }

    private static string ReadingOrDefault(Entry entry) => string.IsNullOrEmpty(entry.Reading) ? entry.Title : entry.Reading;
}