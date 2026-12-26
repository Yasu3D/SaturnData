using System;
using System.Globalization;
using System.Text;
using SaturnData.Notation.Core;
using SaturnData.Notation.Events;
using SaturnData.Notation.Interfaces;
using SaturnData.Notation.Notes;

namespace SaturnData.Notation.Serialization.SatV3;

internal static class SatV3Writer
{
    /// <summary>
    /// Converts a chart into a string.
    /// </summary>
    /// <param name="chart">The chart to serialize.</param>
    /// <remarks>
    /// This overload doesn't write any metadata. Certain format specs may not support this.
    /// </remarks>
    internal static string ToString(Chart chart, NotationWriteArgs args)
    {
        string prefix = $"# {args.ExportWatermark}\n{"@SAT_VERSION",-18}  3\n\n";
        return prefix + ToString(null, chart, args);
    }
    
    /// <summary>
    /// Converts a chart and entry into a string.
    /// </summary>
    /// <param name="entry">The entry to serialize.</param>
    /// <param name="chart">The chart to serialize.</param>
    /// <returns></returns>
    internal static string ToString(Entry? entry, Chart chart, NotationWriteArgs args)
    {
        StringBuilder sb = new();

        if (entry != null)
        {
            WriteMetadata(sb, entry, args);
        }
        
        WriteBookmarks(sb, chart, args);
        WriteEvents(sb, chart, args);
        WriteLaneToggles(sb, chart, args);
        WriteLayers(sb, chart, args);

        return sb.ToString();
    }

    private static void WriteMetadata(StringBuilder sb, Entry entry, NotationWriteArgs args)
    {
        try
        {
            if (args.ExportWatermark != null)
            {
                sb.Append($"# {args.ExportWatermark}\n");
            }

            sb.Append($"{"@SAT_VERSION",-18}  3\n");
            sb.Append('\n');
            sb.Append($"{"@ID",-18}  {entry.Id}\n");
            sb.Append($"{"@TITLE",-18}  {entry.Title}\n");
            sb.Append($"{"@READING",-18}  {entry.Reading}\n");
            sb.Append($"{"@ARTIST",-18}  {entry.Artist}\n");
            sb.Append($"{"@BPM_MESSAGE",-18}  {entry.BpmMessage}\n");
            sb.Append('\n');
            sb.Append($"{"@GENRE",-18}  {entry.Genre}\n");
            sb.Append($"{"@VERSION",-18}  {entry.Version}\n");
            sb.Append('\n');
            sb.Append($"{"@REVISION",-18}  {entry.Revision}\n");
            sb.Append($"{"@NOTES_DESIGNER",-18}  {entry.NotesDesigner}\n");
            sb.Append($"{"@DIFFICULTY",-18}  {difficulty2String(entry.Difficulty)}\n");
            sb.Append($"{"@LEVEL",-18}  {entry.Level.ToString("0.0", CultureInfo.InvariantCulture)}\n");
            sb.Append($"{"@CLEAR",-18}  {entry.ClearThreshold.ToString("0.00", CultureInfo.InvariantCulture)}\n");
            sb.Append('\n');

            if (entry.Difficulty == Difficulty.WorldsEnd)
            {
                sb.Append($"{"@WORLDS_END_SYMBOL",-18}  {entry.WorldsEndSymbol}\n");
                sb.Append('\n');
            }
            
            sb.Append($"{"@PREVIEW_BEGIN",-18}  {entry.PreviewBegin.Measure,-4}{entry.PreviewBegin.Tick,-4}\n");
            sb.Append($"{"@PREVIEW_END",-18}  {entry.PreviewEnd.Measure,-4}{entry.PreviewEnd.Tick,-4}\n");
            sb.Append($"{"@BACKGROUND",-18}  {background2String(entry.Background)}\n");
            sb.Append('\n');
            sb.Append($"{"@JACKET",-18}  {entry.JacketPath}\n");
            sb.Append($"{"@AUDIO",-18}  {entry.AudioPath}\n");
            sb.Append($"{"@VIDEO",-18}  {entry.VideoPath}\n");
            sb.Append($"{"@AUDIO_OFFSET",-18}  {(entry.AudioOffset / 1000).ToString("0.000000", CultureInfo.InvariantCulture)}\n");
            sb.Append($"{"@VIDEO_OFFSET",-18}  {(entry.VideoOffset / 1000).ToString("0.000000", CultureInfo.InvariantCulture)}\n");
            sb.Append('\n');
            sb.Append($"{"@END",-18}  {entry.ChartEnd.Measure,-4}{entry.ChartEnd.Tick,-4}\n");
            sb.Append('\n');
            sb.Append($"{"@TUTORIAL",-18}  {bool2String(entry.TutorialMode)}\n");
            sb.Append($"{"@AUTO_READING",-18}  {bool2String(entry.AutoReading)}\n");
            sb.Append($"{"@AUTO_BPM_MSG",-18}  {bool2String(entry.AutoBpmMessage)}\n");
            sb.Append($"{"@AUTO_CLEAR",-18}  {bool2String(entry.AutoClearThreshold)}\n");
            sb.Append($"{"@AUTO_END",-18}  {bool2String(entry.AutoChartEnd)}\n");
            sb.Append('\n');
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex);
        }

        return;

        string background2String(BackgroundOption background)
        {
            return background switch
            {
                BackgroundOption.Auto      => "AUTO",
                BackgroundOption.Saturn    => "SATURN",
                BackgroundOption.Version3  => "VERSION3",
                BackgroundOption.Version2  => "VERSION2",
                BackgroundOption.Version1  => "VERSION1",
                BackgroundOption.Boss      => "BOSS",
                BackgroundOption.StageUp   => "STAGEUP",
                BackgroundOption.WorldsEnd => "WORLDSEND",
                BackgroundOption.Jacket    => "JACKET",
                _ => throw new ArgumentOutOfRangeException(nameof(background), background, null),
            };
        }

        string difficulty2String(Difficulty difficulty)
        {
            return difficulty switch
            {
                Difficulty.None      => "NONE",
                Difficulty.Normal    => "NORMAL",
                Difficulty.Hard      => "HARD",
                Difficulty.Expert    => "EXPERT",
                Difficulty.Inferno   => "INFERNO",
                Difficulty.WorldsEnd => "WORLDSEND",
                _ => throw new ArgumentOutOfRangeException(nameof(difficulty), difficulty, null),
            };
        }

        string bool2String(bool b)
        {
            return b ? "TRUE" : "FALSE";
        }
    }

    private static void WriteBookmarks(StringBuilder sb, Chart chart, NotationWriteArgs args)
    {
        sb.Append("@BOOKMARKS\n");
        
        foreach (Bookmark bookmark in chart.Bookmarks)
        {
            sb.Append($"{bookmark.Color - 0xFF000000,-9:X6} {bookmark.Timestamp.Measure,-4} {bookmark.Timestamp.Tick,-4} {bookmark.Message}\n");
        }

        sb.Append('\n');
    }

    private static void WriteEvents(StringBuilder sb, Chart chart, NotationWriteArgs args)
    {
        sb.Append("@EVENTS\n");

        foreach (Event @event in chart.Events)
        {
            if (@event is TempoChangeEvent bpmChangeEvent)
            {
                sb.Append($"{"TEMPO",-9} {bpmChangeEvent.Timestamp.Measure,-4} {bpmChangeEvent.Timestamp.Tick,-4} {bpmChangeEvent.Tempo.ToString("0.000000", CultureInfo.InvariantCulture),11}\n");
            }

            if (@event is MetreChangeEvent timeSignatureChangeEvent)
            {
                sb.Append($"{"METRE",-9} {timeSignatureChangeEvent.Timestamp.Measure,-4} {timeSignatureChangeEvent.Timestamp.Tick,-4} {timeSignatureChangeEvent.Upper,4}   {timeSignatureChangeEvent.Lower,4}\n");
            }

            if (@event is TutorialMarkerEvent tutorialTagEvent)
            {
                sb.Append($"{"TUTORIAL",-9} {tutorialTagEvent.Timestamp.Measure,-4} {tutorialTagEvent.Timestamp.Tick,-4} {tutorialTagEvent.Key}\n");
            }
        }
        
        sb.Append('\n');
    }

    private static void WriteLaneToggles(StringBuilder sb, Chart chart, NotationWriteArgs args)
    {
        sb.Append("@LANE\n");

        foreach (Note note in chart.LaneToggles)
        {
            if (note is LaneShowNote laneShowNote)
            {
                sb.Append($"SHOW  {direction2String(laneShowNote.Direction)}   {laneShowNote.Timestamp.Measure,-4} {laneShowNote.Timestamp.Tick,-4} {laneShowNote.Position,-4} {laneShowNote.Size,-4}\n");
            }

            if (note is LaneHideNote laneHideNote)
            {
                sb.Append($"HIDE  {direction2String(laneHideNote.Direction)}   {laneHideNote.Timestamp.Measure,-4} {laneHideNote.Timestamp.Tick,-4} {laneHideNote.Position,-4} {laneHideNote.Size,-4}\n");
            }
        }
        
        sb.Append('\n');
        return;
        
        string direction2String(LaneSweepDirection direction)
        {
            return direction switch
            {
                LaneSweepDirection.Counterclockwise => "<",
                LaneSweepDirection.Clockwise => ">",
                LaneSweepDirection.CenterOutward => "X",
                LaneSweepDirection.CenterInward => "O",
                LaneSweepDirection.Instant => "!",
                _ => throw new ArgumentOutOfRangeException(nameof(direction), direction, null),
            };
        }
    }

    private static void WriteLayers(StringBuilder sb, Chart chart, NotationWriteArgs args)
    {
        for (int l = 0; l < chart.Layers.Count; l++)
        {
            Layer layer = chart.Layers[l];
            
            sb.Append($"@LAYER {layer.Name}\n");

            foreach (Event @event in layer.Events)
            {
                if (@event is SpeedChangeEvent hiSpeedChangeEvent)
                {
                    sb.Append($"{"SPEED",-9} {hiSpeedChangeEvent.Timestamp.Measure,-4} {hiSpeedChangeEvent.Timestamp.Tick,-4} {hiSpeedChangeEvent.Speed.ToString("0.000000", CultureInfo.InvariantCulture),11}\n");
                }

                if (@event is VisibilityChangeEvent visibilityChangeEvent)
                {
                    sb.Append($"{"VISIBLE",-9} {visibilityChangeEvent.Timestamp.Measure,-4} {visibilityChangeEvent.Timestamp.Tick,-4} {bool2String(visibilityChangeEvent.Visibility),11}\n");
                }

                if (@event is ReverseEffectEvent reverseEffectEvent)
                {
                    sb.Append($"{"REVERSE",-9} {reverseEffectEvent.SubEvents[0].Timestamp.Measure,-4} {reverseEffectEvent.SubEvents[0].Timestamp.Tick,-4}\n");
                    sb.Append($"{"|",-9} {reverseEffectEvent.SubEvents[1].Timestamp.Measure,-4} {reverseEffectEvent.SubEvents[1].Timestamp.Tick,-4}\n");
                    sb.Append($"{"|",-9} {reverseEffectEvent.SubEvents[2].Timestamp.Measure,-4} {reverseEffectEvent.SubEvents[2].Timestamp.Tick,-4}\n");
                }

                if (@event is StopEffectEvent stopEffectEvent)
                {
                    sb.Append($"{"STOP",-9} {stopEffectEvent.SubEvents[0].Timestamp.Measure,-4} {stopEffectEvent.SubEvents[0].Timestamp.Tick,-4}\n");
                    sb.Append($"{"|",-9} {stopEffectEvent.SubEvents[1].Timestamp.Measure,-4} {stopEffectEvent.SubEvents[1].Timestamp.Tick,-4}\n");
                }
            }

            if (layer.Events.Count != 0)
            {
                sb.Append('\n');
            }

            for (int n = 0; n < layer.Notes.Count; n++)
            {
                Note note = layer.Notes[n];
                
                if (note is TouchNote touchNote)
                {
                    sb.Append($"{"TOUCH",-5} {bonusType2String(touchNote.BonusType)} {judgementType2String(touchNote.JudgementType)} {touchNote.Timestamp.Measure,-4} {touchNote.Timestamp.Tick,-4} {touchNote.Position,-4} {touchNote.Size,-4}\n");
                }

                if (note is SnapForwardNote snapForwardNote)
                {
                    sb.Append($"{"SNFWD",-5} {bonusType2String(snapForwardNote.BonusType)} {judgementType2String(snapForwardNote.JudgementType)} {snapForwardNote.Timestamp.Measure,-4} {snapForwardNote.Timestamp.Tick,-4} {snapForwardNote.Position,-4} {snapForwardNote.Size,-4}\n");
                }

                if (note is SnapBackwardNote snapBackwardNote)
                {
                    sb.Append($"{"SNBWD",-5} {bonusType2String(snapBackwardNote.BonusType)} {judgementType2String(snapBackwardNote.JudgementType)} {snapBackwardNote.Timestamp.Measure,-4} {snapBackwardNote.Timestamp.Tick,-4} {snapBackwardNote.Position,-4} {snapBackwardNote.Size,-4}\n");
                }

                if (note is SlideClockwiseNote slideClockwiseNote)
                {
                    sb.Append($"{"SLCLW",-5} {bonusType2String(slideClockwiseNote.BonusType)} {judgementType2String(slideClockwiseNote.JudgementType)} {slideClockwiseNote.Timestamp.Measure,-4} {slideClockwiseNote.Timestamp.Tick,-4} {slideClockwiseNote.Position,-4} {slideClockwiseNote.Size,-4}\n");
                }

                if (note is SlideCounterclockwiseNote slideCounterclockwiseNote)
                {
                    sb.Append($"{"SLCCW",-5} {bonusType2String(slideCounterclockwiseNote.BonusType)} {judgementType2String(slideCounterclockwiseNote.JudgementType)} {slideCounterclockwiseNote.Timestamp.Measure,-4} {slideCounterclockwiseNote.Timestamp.Tick,-4} {slideCounterclockwiseNote.Position,-4} {slideCounterclockwiseNote.Size,-4}\n");
                }

                if (note is ChainNote chainNote)
                {
                    sb.Append($"{"CHAIN",-5} {bonusType2String(chainNote.BonusType)} {judgementType2String(chainNote.JudgementType)} {chainNote.Timestamp.Measure,-4} {chainNote.Timestamp.Tick,-4} {chainNote.Position,-4} {chainNote.Size,-4}\n");
                }

                if (note is HoldNote holdNote)
                {
                    sb.Append($"{"HOLD",-5} {bonusType2String(holdNote.BonusType)} {judgementType2String(holdNote.JudgementType)} {holdNote.Points[0].Timestamp.Measure,-4} {holdNote.Points[0].Timestamp.Tick,-4} {holdNote.Points[0].Position,-4} {holdNote.Points[0].Size,-4}\n");

                    for (int p = 1; p < holdNote.Points.Count; p++)
                    {
                        HoldPointNote point = holdNote.Points[p];
                        sb.Append($"|     {renderType2String(point.RenderType)} _ {point.Timestamp.Measure,-4} {point.Timestamp.Tick,-4} {point.Position,-4} {point.Size,-4}\n");
                    }
                }

                if (note is SyncNote syncNote)
                {
                    sb.Append($"{"SYNC",-5} _ _ {syncNote.Timestamp.Measure,-4} {syncNote.Timestamp.Tick,-4} {syncNote.Position,-4} {syncNote.Size,-4}\n");
                }
                
                if (note is MeasureLineNote measureLineNote)
                {
                    sb.Append($"{"MLINE",-5} _ _ {measureLineNote.Timestamp.Measure,-4} {measureLineNote.Timestamp.Tick,-4}\n");
                }

                // Remove line break on the very last note.
                if (l == chart.Layers.Count - 1 && n == layer.Notes.Count - 1 && sb[^1] == '\n')
                {
                    sb.Remove(sb.Length - 1, 1);
                }
            }

            // Only add line break if it's not the last layer.
            if (l != chart.Layers.Count - 1)
            {
                sb.Append('\n');
            }
        }

        return;

        string bool2String(bool b)
        {
            return b ? "TRUE" : "FALSE";
        }

        string bonusType2String(BonusType bonusType)
        {
            return bonusType switch
            {
                BonusType.Normal => "_",
                BonusType.Bonus => "B",
                BonusType.R => "R",
                _ => "_",
            };
        }

        string judgementType2String(JudgementType judgementType)
        {
            return judgementType switch
            {
                JudgementType.Normal => "_",
                JudgementType.Fake => "F",
                JudgementType.Autoplay => "A",
                _ => "_",
            };
        }

        string renderType2String(HoldPointRenderType renderType)
        {
            return renderType == HoldPointRenderType.Visible ? "V" : "H";
        }
    }
}