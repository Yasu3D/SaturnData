using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using SaturnData.Content.Music;
using SaturnData.Content.Serialization;
using SaturnData.Notation.Core;

namespace SaturnData.Content.Lists.Processing;

internal static class FolderSorter
{
    /// <summary>
    /// Generates new <see cref="Folder">Folders</see> in the specified <see cref="MusicList"/>, according to <see cref="MusicList.FolderSortType"/>.
    /// </summary>
    /// <param name="musicList">The <see cref="MusicList"/> whose <see cref="Folder">Folders</see> should be generated.</param>
    internal static void Sort(MusicList musicList)
    {
        var folders = musicList.Folders;
        var entries = musicList.Entries;

        folders.Clear();

        Dictionary<string, Entry> standardEntries = entries.Where(x => x.Value.Difficulty != Difficulty.WorldsEnd).ToDictionary(x => x.Key, x => x.Value);
        Dictionary<string, Entry> worldsEndEntries = entries.Where(x => x.Value.Exists && x.Value.Difficulty == Difficulty.WorldsEnd).ToDictionary(x => x.Key, x => x.Value);
        FolderSortType folderSortType = musicList.FolderSortType;

        if (folderSortType == FolderSortType.Directory)
        {
            SortByDirectory(folders, standardEntries);

            AddWorldsEnd(folders, worldsEndEntries);
            AddWorldsEndFavorites(folders, worldsEndEntries, musicList.Favorites);
            AddFavorites(folders, standardEntries, musicList.Favorites);
        }
        else if (folderSortType == FolderSortType.Genre)
        {
            SortByGenre(folders, standardEntries, musicList.GenreFolderTemplates);
            
            AddWorldsEnd(folders, worldsEndEntries);
            AddWorldsEndFavorites(folders, worldsEndEntries, musicList.Favorites);
            AddFavorites(folders, standardEntries, musicList.Favorites);
        }
        else if (folderSortType == FolderSortType.Level)
        {
            SortByLevel(folders, standardEntries);
            
            AddWorldsEnd(folders, worldsEndEntries, 1);
            AddWorldsEnd(folders, worldsEndEntries, 2);
            AddWorldsEnd(folders, worldsEndEntries, 3);
            AddWorldsEnd(folders, worldsEndEntries, 4);
            AddWorldsEnd(folders, worldsEndEntries, 5);
            AddWorldsEndFavorites(folders, worldsEndEntries, musicList.Favorites);
            AddFavorites(folders, standardEntries, musicList.Favorites);
        }
        else if (folderSortType == FolderSortType.Version)
        {
            SortByVersion(folders, standardEntries, musicList.VersionFolderTemplates);
            
            AddWorldsEnd(folders, worldsEndEntries);
            AddWorldsEndFavorites(folders, worldsEndEntries, musicList.Favorites);
            AddFavorites(folders, standardEntries, musicList.Favorites);
        }
        else if (folderSortType == FolderSortType.Title)
        {
            SortByString(folders, standardEntries, x => string.IsNullOrEmpty(x.Reading) ? x.Title : x.Reading);
            
            AddWorldsEnd(folders, worldsEndEntries);
            AddWorldsEndFavorites(folders, worldsEndEntries, musicList.Favorites);
            AddFavorites(folders, standardEntries, musicList.Favorites);
        }
        else if (folderSortType == FolderSortType.Artist)
        {
            SortByString(folders, standardEntries, x => x.Artist);
            
            AddWorldsEnd(folders, worldsEndEntries);
            AddWorldsEndFavorites(folders, worldsEndEntries, musicList.Favorites);
            AddFavorites(folders, standardEntries, musicList.Favorites);
        }
        else if (folderSortType == FolderSortType.NotesDesigner)
        {
            SortByString(folders, standardEntries, x => x.NotesDesigner);
            
            AddWorldsEnd(folders, worldsEndEntries);
            AddWorldsEndFavorites(folders, worldsEndEntries, musicList.Favorites);
            AddFavorites(folders, standardEntries, musicList.Favorites);
        }
        else if (folderSortType == FolderSortType.All)
        {
            SortByAll(folders, standardEntries);
            
            AddWorldsEnd(folders, worldsEndEntries);
            AddWorldsEndFavorites(folders, worldsEndEntries, musicList.Favorites);
            AddFavorites(folders, standardEntries, musicList.Favorites);
        }
    }

    private static void SortByDirectory(List<Folder> folders, Dictionary<string, Entry> standardEntries)
    {
        IEnumerable<IGrouping<string, Entry>> songsGroupedByDirectory = standardEntries.Values.GroupBy(entry => entry.Song?.ParentDirectory ?? "").OrderBy(grouping => grouping.Key);
        foreach (IGrouping<string, Entry> grouping in songsGroupedByDirectory)
        {
            if (grouping.Key == "") continue;

            try
            {
                FolderSong? folder = null;

                IEnumerable<string> files = Directory.EnumerateFiles(grouping.Key, "*", SearchOption.TopDirectoryOnly);
                foreach (string file in files)
                {
                    try
                    {
                        if (ContentSerializer.DetectFormatVersion(file) == ContentFormatVersion.Unknown) continue;
                        folder = ContentSerializer.ToContentItem<FolderSong>(file);

                        if (folder != null) break;
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine(ex);
                    }
                }

                folder ??= new()
                {
                    Name = new DirectoryInfo(grouping.Key).Name,
                };

                foreach (Entry entry in grouping.ToList())
                {
                    if (entry.Song == null) continue;
                    folder.Songs.Add(entry.Song);
                }

                folders.Add(folder);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
        }
    }

    private static void SortByGenre(List<Folder> folders, Dictionary<string, Entry> standardEntries, Dictionary<string, Folder> templates)
    {
        IEnumerable<IGrouping<string, Entry>> songsGroupedByDirectory = standardEntries.Values.GroupBy(entry => entry.Genre).OrderBy(grouping => grouping.Key);
        foreach (IGrouping<string, Entry> grouping in songsGroupedByDirectory)
        {
            Folder? template = templates.GetValueOrDefault(grouping.Key) ?? templateFromId(grouping.Key);
            FolderSong folder = new()
            {
                Name = grouping.Key,
                Id = grouping.Key,
            };

            if (template != null)
            {
                folder.PrimaryColor = template.PrimaryColor;
                folder.SecondaryColor = template.SecondaryColor;
                folder.Name = template.Name;
            }
            
            try
            {
                foreach (Entry entry in grouping.ToList())
                {
                    if (entry.Song == null) continue;
                    folder.Songs.Add(entry.Song);
                }

                folders.Add(folder);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
        }

        return;

        FolderSong? templateFromId(string id)
        {
            if (id == "")
            {
                return new()
                {
                    Name = "select_folder_title_genre_none",
                    Id = id,
                };
            }
            
            if (id == "AnimePop")
            {
                return new()
                {
                    Name = "select_folder_title_genre_anipop",
                    Id = id,
                    PrimaryColor = 0xFF6D9CDA,
                    SecondaryColor = 0xFF0069D4,
                    Background = FolderBackgroundStyle.TrianglesMesh,
                };
            }
            
            if (id == "Vocaloid")
            {
                return new()
                {
                    Name = "select_folder_title_genre_vocaloid",
                    Id = id,
                    PrimaryColor = 0xFF0197AB,
                    SecondaryColor = 0xFFA5D8D1,
                    Background = FolderBackgroundStyle.SquareMesh,
                };
            }
            
            if (id == "Touhou")
            {
                return new()
                {
                    Name = "select_folder_title_genre_touhou",
                    Id = id,
                    PrimaryColor = 0xFFCF1948,
                    SecondaryColor = 0xFFFF002C,
                    Background = FolderBackgroundStyle.Arrows,
                };
            }
            
            if (id == "Musical")
            {
                return new()
                {
                    Name = "select_folder_title_genre_musical",
                    Id = id,
                    PrimaryColor = 0xFFFF7300,
                    SecondaryColor = 0xFFF68B00,
                    Background = FolderBackgroundStyle.Sparkles,
                };
            }
            
            if (id == "Variety")
            {
                return new()
                {
                    Name = "select_folder_title_genre_variety",
                    Id = id,
                    PrimaryColor = 0xFF85D454,
                    SecondaryColor = 0xFF6C3A4,
                    Background = FolderBackgroundStyle.Circles,
                };
            }
            
            if (id == "Original")
            {
                return new()
                {
                    Name = "select_folder_title_genre_original",
                    Id = id,
                    PrimaryColor = 0xFFF90076,
                    SecondaryColor = 0xFFFB67B7,
                    Background = FolderBackgroundStyle.Triangles,
                };
            }
            
            if (id == "Hardcore")
            {
                return new()
                {
                    Name = "select_folder_title_genre_hardcore",
                    Id = id,
                    PrimaryColor = 0xFF000000,
                    SecondaryColor = 0xFF313131,
                    Background = FolderBackgroundStyle.Checkers,
                };
            }
            
            return null;
        }
    }

    private static void SortByLevel(List<Folder> folders, Dictionary<string, Entry> standardEntries)
    {
        IEnumerable<IGrouping<string, Entry>> entriesGroupedByLevel = standardEntries.Values.OrderBy(entry => entry.Level).GroupBy(entry => entry.LevelString);
        foreach (IGrouping<string, Entry> grouping in entriesGroupedByLevel)
        {
            FolderEntry folder = new()
            {
                Name = grouping.Key,
                Label = grouping.Key,
                ImagePath = "",
                PrimaryColor = 0xFFBFBFBF,
                SecondaryColor = 0xFFFD00A3,
                Background = FolderBackgroundStyle.Level,
            };

            if (grouping.Key == "-")
            {
                folder.Name = "select_folder_nochart";
                folder.Background = FolderBackgroundStyle.Checkers;
            }

            foreach (Entry entry in grouping.ToList())
            {
                folder.Entries.Add(entry);
            }

            folders.Add(folder);
        }
    }
    
    private static void SortByVersion(List<Folder> folders, Dictionary<string, Entry> standardEntries, Dictionary<string, Folder> templates)
    {
        IEnumerable<IGrouping<string, Entry>> songsGroupedByDirectory = standardEntries.Values.GroupBy(entry => entry.Version).OrderBy(grouping => grouping.Key);
        foreach (IGrouping<string, Entry> grouping in songsGroupedByDirectory)
        {
            Folder? template = templates.GetValueOrDefault(grouping.Key) ?? templateFromId(grouping.Key);
            FolderSong folder = new()
            {
                Name = grouping.Key,
                Id = grouping.Key,
            };

            if (template != null)
            {
                folder.PrimaryColor = template.PrimaryColor;
                folder.SecondaryColor = template.SecondaryColor;
                folder.Name = template.Name;
            }
            
            try
            {
                foreach (Entry entry in grouping.ToList())
                {
                    if (entry.Song == null) continue;
                    folder.Songs.Add(entry.Song);
                }

                folders.Add(folder);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
        }

        return;

        FolderSong? templateFromId(string id)
        {
            // TODO: theme
            if (id == "")
            {
                return new()
                {
                    Name = "select_folder_title_version_none",
                    Id = id,
                };
            }

            if (id == "Saturn")
            {
                return new()
                {
                    Name = "select_folder_title_version_saturn",
                    Id = id,
                };
            }
            
            // TODO, other version templates?
            
            return null;
        }
    }

    private static void SortByString(List<Folder> folders, Dictionary<string, Entry> standardEntries, Func<Entry, string> func)
    {
        IEnumerable<IGrouping<FolderCharacterGroup, Entry>> entriesGroupedByTitle = standardEntries.Values.GroupBy(entry => func.Invoke(entry).GetCharacterGroup()).OrderBy(x => (int)x.Key);
        foreach (IGrouping<FolderCharacterGroup, Entry> grouping in entriesGroupedByTitle)
        {
            FolderSong folder = new()
            {
                Name = grouping.Key.GetFolderName(),
                Label = grouping.Key.GetFolderLabel(),
                ImagePath = "",
                PrimaryColor = 0xFFDCDCDC,
                SecondaryColor = 0xFFC3EEAB,
                Background = FolderBackgroundStyle.Name,
            };

            if (grouping.Key == FolderCharacterGroup.Blank)
            {
                folder.Name = "select_folder_title_blank";
                folder.Label = "select_folder_label_blank";
                folder.Background = FolderBackgroundStyle.Checkers;
            }

            foreach (Entry entry in grouping)
            {
                if (entry.Song == null) continue;
                folder.Songs.Add(entry.Song);
            }

            folders.Add(folder);
        }
    }

    private static void SortByAll(List<Folder> folders, Dictionary<string, Entry> standardEntries)
    {
        // TODO: background
        FolderSong folder = new()
        {
            Name = "select_folder_title_all",
            PrimaryColor = 0xFFFF003E,
            SecondaryColor = 0xFFFF0079,
        };
        
        foreach (Entry entry in standardEntries.Values)
        {
            if (entry.Song == null) continue;
            folder.Songs.Add(entry.Song);
        }

        folders.Add(folder);
    }
    
    private static void AddWorldsEnd(List<Folder> folders, Dictionary<string, Entry> worldsEndEntries) => AddWorldsEnd(folders, worldsEndEntries, 0);
    private static void AddWorldsEnd(List<Folder> folders, Dictionary<string, Entry> worldsEndEntries, int starFilter)
    {
        // TODO: background/style
        FolderEntry folder = new()
        {
            Name = starFilter switch
            {
                0 => "select_folder_title_worldsend",
                1 => "select_folder_title_worldsend_1",
                2 => "select_folder_title_worldsend_2",
                3 => "select_folder_title_worldsend_3",
                4 => "select_folder_title_worldsend_4",
                5 => "select_folder_title_worldsend_5",
                _ => "select_folder_title_worldsend",
            },
            PrimaryColor = 0xFF000000,
            SecondaryColor = 0xFF000000,
            Background = FolderBackgroundStyle.WorldsEnd,
        };

        foreach (Entry entry in worldsEndEntries.Values)
        {
            if (starFilter == 1 && entry.Level >= 3) continue;
            if (starFilter == 2 && entry.Level is < 3 or >= 6) continue;
            if (starFilter == 3 && entry.Level is < 6 or >= 9) continue;
            if (starFilter == 4 && entry.Level is < 9 or >= 12) continue;
            if (starFilter == 5 && entry.Level < 12) continue;

            folder.Entries.Add(entry);
        }

        if (starFilter != 0 && folder.Entries.Count == 0) return;
        folders.Add(folder);
    }

    private static void AddWorldsEndFavorites(List<Folder> folders, Dictionary<string, Entry> worldsEndEntries, HashSet<string> favorites)
    {
        // TODO: background/style
        FolderEntry folder = new()
        {
            Name = "select_folder_title_favorites",
            PrimaryColor = 0xFF000000,
            SecondaryColor = 0xFF03FEDD,
            Background = FolderBackgroundStyle.WorldsEnd,
        };

        foreach (string id in favorites)
        {
            Entry? entry = worldsEndEntries.GetValueOrDefault(id);
            if (entry == null) continue;
            if (entry.Difficulty != Difficulty.WorldsEnd) continue;
            
            folder.Entries.Add(entry);
        }

        folders.Add(folder);
    }
    
    private static void AddFavorites(List<Folder> folders, Dictionary<string, Entry> entries, HashSet<string> favorites)
    {
        FolderSong folder = new()
        {
            Name = "select_folder_title_favorites",
            PrimaryColor = 0xFF00A0E9,
            SecondaryColor = 0xFF03FEDD,
            Background = FolderBackgroundStyle.Stars,
        };

        foreach (string id in favorites)
        {
            Entry? entry = entries.GetValueOrDefault(id);
            if (entry == null) continue;
            if (entry.Difficulty == Difficulty.WorldsEnd) continue;
            
            Song? song = entry.Song;
            if (song == null) continue;

            folder.Songs.Add(song);
        }

        folders.Add(folder);
    }


    private static FolderCharacterGroup GetCharacterGroup(this string s)
    {
        if (string.IsNullOrWhiteSpace(s)) return FolderCharacterGroup.Blank;

        // Normalize Input
        s = s.Normalize(NormalizationForm.FormKC);

        char c = s[0];

        // Convert Katakana to Hiragana
        if (c >= 'ァ' && c <= 'ン')
        {
            c = (char)(c - 'ァ' + 'ぁ');
        }

        // Get Hiragana Rows
        if (c >= 'あ' && c <= 'ん')
        {
            if ("あいうえお".Contains(c)) return FolderCharacterGroup.RowA;
            if ("かきくけこがぎぐげご".Contains(c)) return FolderCharacterGroup.RowKa;
            if ("さしすせそざじずぜぞ".Contains(c)) return FolderCharacterGroup.RowSa;
            if ("たちつてとだぢづでど".Contains(c)) return FolderCharacterGroup.RowTa;
            if ("なにぬねの".Contains(c)) return FolderCharacterGroup.RowNa;
            if ("はひふへほばびぶべぼぱぴぷぺぽ".Contains(c)) return FolderCharacterGroup.RowHa;
            if ("まみむめも".Contains(c)) return FolderCharacterGroup.RowMa;
            if ("やゆよ".Contains(c)) return FolderCharacterGroup.RowYa;
            if ("らりるれろ".Contains(c)) return FolderCharacterGroup.RowRa;
            if ("わをん".Contains(c)) return FolderCharacterGroup.RowWa;
        }

        // Get Latin Ranges
        c = char.ToLowerInvariant(c);

        if (c >= 'a' && c <= 'd') return FolderCharacterGroup.RangeAxD;
        if (c >= 'e' && c <= 'h') return FolderCharacterGroup.RangeExH;
        if (c >= 'i' && c <= 'l') return FolderCharacterGroup.RangeIxL;
        if (c >= 'm' && c <= 'p') return FolderCharacterGroup.RangeMxP;
        if (c >= 'q' && c <= 't') return FolderCharacterGroup.RangeQxT;
        if (c >= 'u' && c <= 'z') return FolderCharacterGroup.RangeUxZ;

        return FolderCharacterGroup.Symbol;
    }

    private static string GetFolderName(this FolderCharacterGroup group)
    {
        return group switch
        {
            FolderCharacterGroup.RowA => "select_folder_title_row_a",
            FolderCharacterGroup.RowKa => "select_folder_title_row_ka",
            FolderCharacterGroup.RowSa => "select_folder_title_row_sa",
            FolderCharacterGroup.RowTa => "select_folder_title_row_ta",
            FolderCharacterGroup.RowNa => "select_folder_title_row_na",
            FolderCharacterGroup.RowHa => "select_folder_title_row_ha",
            FolderCharacterGroup.RowMa => "select_folder_title_row_ma",
            FolderCharacterGroup.RowYa => "select_folder_title_row_ya",
            FolderCharacterGroup.RowRa => "select_folder_title_row_ra",
            FolderCharacterGroup.RowWa => "select_folder_title_row_wa",
            FolderCharacterGroup.RangeAxD => "select_folder_title_range_a_d",
            FolderCharacterGroup.RangeExH => "select_folder_title_range_e_h",
            FolderCharacterGroup.RangeIxL => "select_folder_title_range_i_l",
            FolderCharacterGroup.RangeMxP => "select_folder_title_range_m_p",
            FolderCharacterGroup.RangeQxT => "select_folder_title_range_q_t",
            FolderCharacterGroup.RangeUxZ => "select_folder_title_range_u_z",
            FolderCharacterGroup.Symbol => "select_folder_title_symbol",
            _ => "select_folder_title_symbol",
        };
    }
    
    private static string GetFolderLabel(this FolderCharacterGroup group)
    {
        return group switch
        {
            FolderCharacterGroup.RowA => "select_folder_label_row_a",
            FolderCharacterGroup.RowKa => "select_folder_label_row_ka",
            FolderCharacterGroup.RowSa => "select_folder_label_row_sa",
            FolderCharacterGroup.RowTa => "select_folder_label_row_ta",
            FolderCharacterGroup.RowNa => "select_folder_label_row_na",
            FolderCharacterGroup.RowHa => "select_folder_label_row_ha",
            FolderCharacterGroup.RowMa => "select_folder_label_row_ma",
            FolderCharacterGroup.RowYa => "select_folder_label_row_ya",
            FolderCharacterGroup.RowRa => "select_folder_label_row_ra",
            FolderCharacterGroup.RowWa => "select_folder_label_row_wa",
            FolderCharacterGroup.RangeAxD => "select_folder_label_range_a_d",
            FolderCharacterGroup.RangeExH => "select_folder_label_range_e_h",
            FolderCharacterGroup.RangeIxL => "select_folder_label_range_i_l",
            FolderCharacterGroup.RangeMxP => "select_folder_label_range_m_p",
            FolderCharacterGroup.RangeQxT => "select_folder_label_range_q_t",
            FolderCharacterGroup.RangeUxZ => "select_folder_label_range_u_z",
            FolderCharacterGroup.Symbol => "select_folder_label_symbol",
            _ => "select_folder_label_symbol",
        };
    }
}