using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using SaturnData.Content.Lists.Music;
using SaturnData.Notation.Core;
using SaturnData.Notation.Serialization;

namespace SaturnData.Content.Lists;

/// <summary>
/// A basic list of all music content.
/// </summary>
public class MusicList
{
    /// <summary>
    /// A list of all <see cref="IdConflict">Id Conflicts</see> that were found while loading content with <see cref="Load()"/>.
    /// </summary>
    // ReSharper disable once CollectionNeverQueried.Global
    public List<IdConflict> IdConflicts { get; } = [];
    
    /// <summary>
    /// All <see cref="Song">Songs</see>, in order of being loaded.
    /// </summary>
    // ReSharper disable once CollectionNeverQueried.Global
    public List<Song> Songs { get; } = [];

    /// <summary>
    /// All <see cref="Entry">Entries</see>, organized by their <see cref="Entry.Id">Id</see>.
    /// </summary>
    public Dictionary<string, Entry> Entries { get; } = [];
    
    /// <summary>
    /// Loads any music data found in the specified directory and all of its subdirectories.
    /// </summary>
    /// <param name="directoryPath">The absolute path of the directory to load from.</param>
    /// <param name="additive">Should content be loaded additively, instead of clearing the existing content?</param>
    public virtual void Load(string directoryPath, bool additive)
    {
        if (!additive)
        {
            Entries.Clear();
            Songs.Clear();
            IdConflicts.Clear();
        }

        if (!Directory.Exists(directoryPath)) return;

        NotationReadArgs args = new();
        
        IEnumerable<string> directories = new[] {directoryPath}.Concat(Directory.EnumerateDirectories(directoryPath, "*", SearchOption.AllDirectories));
        foreach (string directory in directories)
        {
            Dictionary<Difficulty, Entry> standardEntries = [];
            List<Entry> worldsEndEntries = [];
            
            IEnumerable<string> files = Directory.EnumerateFiles(directory, "*", SearchOption.TopDirectoryOnly);
            foreach (string file in files)
            {
                ChartFormatVersion chartFormatVersion = NotationSerializer.DetectFormatVersion(file);
                if (chartFormatVersion == ChartFormatVersion.Unknown) continue;
                if (chartFormatVersion == ChartFormatVersion.Mer) continue;

                try
                {
                    Entry entry = NotationSerializer.ToEntry(file, args, out _);
                    if (string.IsNullOrWhiteSpace(entry.Id)) continue;

                    if (entry.Difficulty != Difficulty.WorldsEnd)
                    {
                        standardEntries.Add(entry.Difficulty, entry);
                    }
                    else
                    {
                        worldsEndEntries.Add(entry);
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex);
                }
            }
            
            if (standardEntries.Count != 0)
            {
                Entry sourceEntry = standardEntries.Values.FirstOrDefault() ?? worldsEndEntries.FirstOrDefault() ?? new();

                if (!standardEntries.TryGetValue(Difficulty.Normal, out Entry? normal))       { normal    = new(sourceEntry, Difficulty.Normal);    standardEntries[Difficulty.Normal] = normal; }
                if (!standardEntries.TryGetValue(Difficulty.Hard, out Entry? hard))           { hard      = new(sourceEntry, Difficulty.Hard);      standardEntries[Difficulty.Hard] = hard; }
                if (!standardEntries.TryGetValue(Difficulty.Expert, out Entry? expert))       { expert    = new(sourceEntry, Difficulty.Expert);    standardEntries[Difficulty.Expert] = expert; }
                if (!standardEntries.TryGetValue(Difficulty.Inferno, out Entry? inferno))     { inferno   = new(sourceEntry, Difficulty.Inferno);   standardEntries[Difficulty.Inferno] = inferno; }
                
                SongStandard songStandard = new(normal, hard, expert, inferno) { ParentDirectory = Directory.GetParent(directory)?.FullName ?? ""};
                Songs.Add(songStandard);
                
                TryAdd(normal.Id, normal);
                normal.Song = songStandard;
                
                TryAdd(hard.Id, hard);
                hard.Song = songStandard;
                
                TryAdd(expert.Id, expert);
                expert.Song = songStandard;
                
                TryAdd(inferno.Id, inferno);
                inferno.Song = songStandard;
            }

            if (worldsEndEntries.Count != 0)
            {
                SongWorldsEnd songWorldsEnd = new(worldsEndEntries);
                Songs.Add(songWorldsEnd);

                foreach (Entry worldsEndEntry in worldsEndEntries)
                {
                    TryAdd(worldsEndEntry.Id, worldsEndEntry);
                    worldsEndEntry.Song = songWorldsEnd;
                }
            }
        }
    }

    private void TryAdd(string id, Entry entry)
    {
        if (Entries.TryGetValue(id, out Entry? existingEntry))
        {
            IdConflicts.Add(new(id, existingEntry.AbsoluteChartPath, entry.AbsoluteChartPath));
        }

        Entries[id] = entry;
    }
}