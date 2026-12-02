using System.Collections.Generic;
using SaturnData.Content.StageUp;
using SaturnData.Notation.Core;

namespace SaturnData.Content.Lists;

public class StageUpList : ContentList<StageUpStage>
{
    public void Verify(MusicList musicList)
    {
        for (int i = Items.Count - 1; i >= 0; i--)
        {
            StageUpStage stage = Items[i];

            Entry? entry = musicList.Entries.GetValueOrDefault(stage.Song1.EntryId);
            if (entry == null || !entry.Exists)
            {
                Items.RemoveAt(i);
                continue;
            }
            
            entry = musicList.Entries.GetValueOrDefault(stage.Song2.EntryId);
            if (entry == null || !entry.Exists)
            {
                Items.RemoveAt(i);
                continue;
            }
            
            entry = musicList.Entries.GetValueOrDefault(stage.Song3.EntryId);
            if (entry == null || !entry.Exists)
            {
                Items.RemoveAt(i);
            }
        }
    }
}