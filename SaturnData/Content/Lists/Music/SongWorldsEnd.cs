using System.Collections.Generic;
using SaturnData.Notation.Core;

namespace SaturnData.Content.Lists.Music;

public class SongWorldsEnd : Song
{
    public SongWorldsEnd(List<Entry> entries)
    {
        this.entries = entries;
    }

    private readonly List<Entry> entries;
    public override IEnumerable<Entry> Entries => entries;
}