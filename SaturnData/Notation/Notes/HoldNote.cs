using System;
using System.Collections.Generic;
using System.Linq;
using SaturnData.Notation.Core;
using SaturnData.Notation.Interfaces;

namespace SaturnData.Notation.Notes;

/// <summary>
/// A note hit by tapping and holding down within its area at the right time.
/// </summary>
public class HoldNote : Note, IPositionable, IPlayable, ICloneable
{ 
    public HoldNote(BonusType bonusType, JudgementType judgementType)
    {
        BonusType = bonusType;
        JudgementType = judgementType;
        JudgeArea = JudgeAreaTemplate;
    }
    
    /// <summary>
    /// The timestamp when the hold note begins.<br/>
    /// Modifying this timestamp will move all points as well.
    /// </summary>
    public sealed override Timestamp Timestamp => Points.Count == 0 ? Timestamp.Zero : Points[0].Timestamp;

    public int Position
    {
        get => Points.Count == 0 ? -1 : Points[0].Position;
        set
        {
            if (Points.Count == 0) return;

            Points[0].Position = value;
        }
    }

    public int Size
    {
        get => Points.Count == 0 ? -1 : Points[0].Size;
        set
        {
            if (Points.Count == 0) return;

            Points[0].Size = value;
        }
    }
    
    public JudgeArea JudgeArea { get; set; }

    public JudgeArea JudgeAreaTemplate => JudgeArea.FromFrames(0, -6, -5, -3, 3, 5, 6);

    public BonusType BonusType { get; set; }
    
    public JudgementType JudgementType { get; set; }

    public float GaugeBoostDelay { get; set; }

    /// <summary>
    /// The individual <see cref="HoldPointNote">Points</see>
    /// defining the shape and path a hold note takes.
    /// </summary>
    public List<HoldPointNote> Points { get; set; } = [];

    /// <summary>
    /// The <see cref="HoldPointNote">Points</see> that contribute to hold note surface rendering.
    /// </summary>
    /// <remarks>
    /// This collection will always include the first and last <see cref="HoldPointNote"/>, regardless if <see cref="HoldPointNote.RenderType"/>
    /// is set to <see cref="HoldPointRenderType.Visible"/> or not.
    /// </remarks>
    public IEnumerable<HoldPointNote> VisiblePoints => Points.Where((x, i) => i == 0 || i == Points.Count - 1 || x.RenderType == HoldPointRenderType.Visible);

    /// <summary>
    /// The size of the largest point in the hold note.
    /// </summary>
    public int MaxSize
    {
        get
        {
            try
            {
                int max = 1;
                
                for (int i = 0; i < Points.Count; i++)
                {
                    max = Math.Max(max, Points[i].Size);
                }
                
                return max;
            }
            catch (Exception ex)
            {
                // Don't throw.
                Console.WriteLine(ex);
            }

            return 60;
        }
    }

    public object Clone()
    {
        HoldNote clone = new(BonusType, JudgementType)
        {
            JudgeArea = new(JudgeArea),
        };
        
        foreach (HoldPointNote point in Points)
        {
            clone.Points.Add(new(new(point.Timestamp), point.Position, point.Size, clone, point.RenderType));
        }

        return clone;
    }
}