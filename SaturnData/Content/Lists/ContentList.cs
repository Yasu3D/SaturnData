using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using SaturnData.Content.Items;
using SaturnData.Content.Serialization;

namespace SaturnData.Content.Lists;

public class ContentList<T> where T : ContentItem, new()
{
    /// <summary>
    /// A list of all items.
    /// </summary>
    public List<T> Items { get; private set; } = [];

    /// <summary>
    /// Scans a directory and all of its subdirectories for content data, then loads it into memory.
    /// </summary>
    /// <param name="directoryPath">The absolute path of the directory to scan.</param>
    /// <param name="additive">Should items be loaded additively, instead of clearing the existing content?</param>
    public void Load(string directoryPath, bool additive)
    {
        if (!additive)
        {
            Items.Clear();
        }
        
        if (!Directory.Exists(directoryPath)) return;
        
        try
        {
            IEnumerable<string> directories = new[] {directoryPath}.Concat(Directory.EnumerateDirectories(directoryPath, "*", SearchOption.AllDirectories));
            foreach (string directory in directories)
            {
                IEnumerable<string> files = Directory.EnumerateFiles(directory, "*", SearchOption.TopDirectoryOnly);
                foreach (string file in files)
                {
                    try
                    {
                        T? item = Deserialize(file);
                        if (item == null) continue;
                        
                        item.AbsoluteSourcePath = file;
                        
                        Items.Add(item);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine(ex);
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex);
        }
    }
    
    /// <summary>
    /// Returns the first 
    /// </summary>
    /// <param name="id">The Id of the <see cref="ContentItem"/> to find.</param>
    public T? TryGetItem(string id) => Items.FirstOrDefault(x => x.Id == id);
    
    /// <summary>
    /// Deserializes a file.
    /// </summary>
    /// <param name="file">The absolute path to the file to deserialize.</param>
    /// <returns><c>T</c> if successful, <c>null</c> unsuccessful.</returns>
    protected virtual T? Deserialize(string file)
    {
        if (ContentSerializer.DetectFormatVersion(file) == ContentFormatVersion.Unknown) return null;
        return ContentSerializer.ToContentItem<T>(file);
    }
}