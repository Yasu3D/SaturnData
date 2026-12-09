using System;
using System.IO;
using SaturnData.Content.Lists.Music;
using SaturnData.Notation.Serialization;

namespace SaturnData.Notation.Core;

/// <summary>
/// The "difficulty category" of a chart.
/// </summary>
/// <remarks>
/// <c>None</c> difficulty is not a valid difficulty for a chart. This enum value is only used as a failsafe in Saturn.
/// </remarks>
public enum Difficulty
{
    None = -1,
    Normal = 0,
    Hard = 1,
    Expert = 2,
    Inferno = 3,
    WorldsEnd = 4,
}

/// <summary>
/// The default background to display in Saturn when playing the chart.
/// </summary>
public enum BackgroundOption
{
    Auto = 0,
    Saturn = 1,
    Version3 = 2,
    Version2 = 3,
    Version1 = 4,
    Boss = 5,
    StageUp = 6,
    WorldsEnd = 7,
    Jacket = 8,
}

/// <summary>
/// Holds all metadata for a chart.
/// </summary>
public class Entry
{
    public event EventHandler? EntryChanged;
    public event EventHandler? JacketChanged;
    public event EventHandler? AudioChanged;
    public event EventHandler? VideoChanged;

    public Entry() { }

    public Entry(Entry source, Difficulty difficulty)
    {
        Id = $"dummy_{(int)difficulty}_{source.Id}";
        Title = source.Title;
        Reading = source.Reading;
        Artist = source.Artist;
        BpmMessage = source.BpmMessage;
        Difficulty = difficulty;
        RootDirectory = source.RootDirectory;
        JacketPath = source.JacketPath;
        AudioPath = source.AudioPath;
        VideoPath = source.VideoPath;
        Song = source.Song;
    }
    
    /// <summary>
    /// Does a chart file exist for this entry?
    /// </summary>
    public bool Exists => File.Exists(AbsoluteChartPath);
    
    /// <summary>
    /// The song containing this entry.
    /// </summary>
    public Song? Song = null;



    /// <summary>
    /// The string used to identify an <see cref="Entry"/>.
    /// </summary>
    /// <remarks>
    /// It's recommended to use a universally unique identifier (UUID) for the Id, but the value doesn't have to conform to any standard.
    /// </remarks>
    public string Id = NewId;
    
    public static string NewId => $"SAT{Guid.NewGuid()}";

    /// <summary>
    /// The format version of the file that defined this entry.
    /// </summary>
    /// <remarks>
    /// If the entry was not created by deserializing a file,
    /// the default value should be kept instead.
    /// </remarks>
    public ChartFormatVersion ChartFormatVersion { get; set; } = ChartFormatVersion.SatV3;

    /// <summary>
    /// The title of the chart's song.
    /// </summary>
    public string Title
    {
        get => title;
        set
        {
            if (title == value) return;
            
            title = value;
            EntryChanged?.Invoke(this, EventArgs.Empty);
        }
    }
    private string title = "";
    
    /// <summary>
    /// The kana reading of the title.
    /// </summary>
    /// <remarks>
    /// Internal string used for sorting consistently.<br/>
    /// <b>Conversion rules:</b><br/>
    /// - Kanji shall be written as their kana readings.<br/>
    /// - Katakana shall be converted to Hiragana.<br/>
    /// - Non-japanese scripts shall be converted to latin script or kana, whichever is more fitting.<br/>
    /// <b>Valid characters:</b><br/>
    /// - Full width uppercase latin characters (ＡＢＣ)<br/>
    /// - Full width numbers (１２３)<br/>
    /// - Hiragana (あかさたな).<br/>
    /// Any other characters (including spaces) are omitted.
    /// </remarks>
    public string Reading
    {
        get => reading;
        set
        {
            if (reading == value) return;
            
            reading = value;
            EntryChanged?.Invoke(this, EventArgs.Empty);
        }
    }
    private string reading = "";
    
    /// <summary>
    /// The artist of the chart's song.
    /// </summary>
    public string Artist
    {
        get => artist;
        set
        {
            if (artist == value) return;
            
            artist = value;
            EntryChanged?.Invoke(this, EventArgs.Empty);
        }
    }
    private string artist = "";
    
    /// <summary>
    /// The bpm text to display on the song select screen.
    /// </summary>
    public string BpmMessage
    {
        get => bpmMessage;
        set
        {
            if (bpmMessage == value) return;
            
            bpmMessage = value;
            EntryChanged?.Invoke(this, EventArgs.Empty);
        }
    }
    private string bpmMessage = "";



    /// <summary>
    /// The genre folder the song should appear in.
    /// </summary>
    public string Genre
    {
        get => genre;
        set
        {
            if (genre == value) return;

            genre = value;
            EntryChanged?.Invoke(this, EventArgs.Empty);
        }
    }
    private string genre = "";

    /// <summary>
    /// The version folder the song should appear in.
    /// </summary>
    public string Version
    {
        get => version;
        set
        {
            if (version == value) return;

            version = value;
            EntryChanged?.Invoke(this, EventArgs.Empty);
        }
    }
    private string version = "";
    
    
    
    /// <summary>
    /// The current revision of the chart.
    /// </summary>
    /// <remarks>
    /// This property is optional and only meant for users to keep track of different chart revisions.
    /// </remarks>
    public string Revision
    {
        get => revision;
        set
        {
            if (revision == value) return;
            
            revision = value;
            EntryChanged?.Invoke(this, EventArgs.Empty);
        }
    }
    private string revision = "";
    
    /// <summary>
    /// The notes designer of the chart.
    /// </summary>
    public string NotesDesigner
    {
        get => notesDesigner;
        set
        {
            if (notesDesigner == value) return;
            
            notesDesigner = value;
            EntryChanged?.Invoke(this, EventArgs.Empty);
        }
    }
    private string notesDesigner = "";
    
    /// <summary>
    /// The difficulty category of the chart.
    /// </summary>
    public Difficulty Difficulty
    {
        get => difficulty;
        set
        {
            if (difficulty == value) return;
            
            difficulty = value;
            EntryChanged?.Invoke(this, EventArgs.Empty);
        }
    }
    private Difficulty difficulty = Difficulty.Normal;
    
    /// <summary>
    /// The level (or constant) of the chart.
    /// </summary>
    public double Level
    {
        get => level;
        set
        {
            if (level == value) return;
            
            level = value;
            EntryChanged?.Invoke(this, EventArgs.Empty);
        }
    }
    private double level = 0;

    /// <summary>
    /// The percentage of the clear bar that needs to be reached to clear a song.
    /// </summary>
    public float ClearThreshold
    {
        get => clearThreshold;
        set
        {
            if (clearThreshold == value) return;
            
            clearThreshold = value;
            EntryChanged?.Invoke(this, EventArgs.Empty);
        }
    }
    private float clearThreshold = 0.45f;


    
    /// <summary>
    /// The symbol to display in song select, to indicate the theme or gimmick of a WORLD'S END chart.
    /// </summary>
    public string WorldsEndSymbol
    {
        get => worldsEndSymbol;
        set
        {
            if (worldsEndSymbol == value) return;
            
            worldsEndSymbol = value;
            EntryChanged?.Invoke(this, EventArgs.Empty);
        }
    }
    private string worldsEndSymbol = "";
    
    /// <summary>
    /// The number of stars to display in song select, to indicate the difficulty of a WORLD'S END chart.
    /// </summary>
    public int WorldsEndStars => (int)Math.Ceiling(Level / 3);

    /// <summary>
    /// Returns a row of Unicode stars <c>★</c> with the same count as <see cref="WorldsEndStars"/>.<br/>
    /// Returns '-' if chart file does not exist.
    /// </summary>
    public string WorldsEndStarString => Exists ? new('\u2605', WorldsEndStars) : "-";


    /// <summary>
    /// The timestamp the chart preview starts at. Must be less than <see cref="PreviewEnd"/>.
    /// </summary>
    public Timestamp PreviewBegin
    {
        get => previewBegin;
        set
        {
            if (previewBegin == value) return;
            
            previewBegin = value;
            EntryChanged?.Invoke(this, EventArgs.Empty);
        }
    }
    private Timestamp previewBegin = new(Timestamp.Zero);
    
    /// <summary>
    /// The timestamp the chart preview ends at. Must be greater than <see cref="PreviewBegin"/>.
    /// </summary>
    public Timestamp PreviewEnd
    {
        get => previewEnd;
        set
        {
            if (previewEnd == value) return;
            
            previewEnd = value;
            EntryChanged?.Invoke(this, EventArgs.Empty);
        }
    }
    private Timestamp previewEnd = new(7680);
    
    internal float? PreviewBeginTime = null;
    internal float? PreviewLengthTime = null;

    /// <summary>
    /// The default background for the chart.
    /// </summary>
    public BackgroundOption Background
    {
        get => background;
        set
        {
            if (background == value) return;
            
            background = value;
            EntryChanged?.Invoke(this, EventArgs.Empty);
        }
    }
    private BackgroundOption background = BackgroundOption.Auto;



    /// <summary>
    /// The directory that all chart-related files are in.
    /// </summary>
    public string RootDirectory
    {
        get => rootDirectory;
        set
        {
            if (rootDirectory == value) return;

            rootDirectory = value;
            EntryChanged?.Invoke(this, EventArgs.Empty);
            
            // Invoke all media change events since all filepaths changed.
            JacketChanged?.Invoke(this, EventArgs.Empty);
            AudioChanged?.Invoke(this, EventArgs.Empty);
            VideoChanged?.Invoke(this, EventArgs.Empty);
        }
    }
    private string rootDirectory = "";
    
    /// <summary>
    /// File name of the chart file that defined this entry.
    /// </summary>
    public string ChartPath
    {
        get => chartPath;
        set
        {
            if (chartPath == value) return;
            
            chartPath = value;
            EntryChanged?.Invoke(this, EventArgs.Empty);
        }
    }
    private string chartPath = "";
    
    /// <summary>
    /// The local filepath of the background audio file.
    /// </summary>
    public string AudioPath
    {
        get => audioPath;
        set
        {
            if (audioPath != value)
            {
                audioPath = value;
                EntryChanged?.Invoke(this, EventArgs.Empty);
            }
            
            // Always invoke AudioChanged when a filepath changes to allow for reloading the same file.
            AudioChanged?.Invoke(this, EventArgs.Empty);
        }
    }
    private string audioPath = "";

    /// <summary>
    /// The local filepath of the background video file.
    /// </summary>
    public string VideoPath
    {
        get => videoPath;
        set
        {
            if (videoPath != value)
            {
                videoPath = value;
                EntryChanged?.Invoke(this, EventArgs.Empty);
            }

            // Always invoke VideoChanged when a filepath changes to allow for reloading the same file.
            VideoChanged?.Invoke(this, EventArgs.Empty);
        }
    }
    private string videoPath = "";

    /// <summary>
    /// The local filepath of the jacket image file.
    /// </summary>
    public string JacketPath
    {
        get => jacketPath;
        set
        {
            if (jacketPath != value)
            {
                jacketPath = value;
                EntryChanged?.Invoke(this, EventArgs.Empty);
            }
            
            // Always invoke JacketChanged when a filepath changes to allow for reloading the same file.
            JacketChanged?.Invoke(this, EventArgs.Empty);
        }
    }
    private string jacketPath = "";
    
    /// <summary>
    /// Absolute file path to the chart file that defined this entry.
    /// </summary>
    public string AbsoluteChartPath => Path.Combine(RootDirectory, ChartPath);

    /// <summary>
    /// Absolute file path to the background audio file.
    /// </summary>
    public string AbsoluteAudioPath => Path.Combine(RootDirectory, AudioPath);

    /// <summary>
    /// Absolute file path to the background video file.
    /// </summary>
    public string AbsoluteVideoPath => Path.Combine(RootDirectory, VideoPath);

    /// <summary>
    /// Absolute file path to the jacket image file.
    /// </summary>
    public string AbsoluteJacketPath => Path.Combine(RootDirectory, JacketPath);

    /// <summary>
    /// Audio offset <b>in milliseconds</b>
    /// </summary>
    public float AudioOffset
    {
        get => audioOffset;
        set
        {
            if (audioOffset == value) return;
            
            audioOffset = value;
            EntryChanged?.Invoke(this, EventArgs.Empty);
        }
    }
    private float audioOffset = 0;

    /// <summary>
    /// Video offset <b>in milliseconds</b>
    /// </summary>
    public float VideoOffset
    {
        get => videoOffset;
        set
        {
            if (videoOffset == value) return;
            
            videoOffset = value;
            EntryChanged?.Invoke(this, EventArgs.Empty);
        }
    }
    private float videoOffset = 0;

    /// <summary>
    /// The Chart End timestamp, where playback stops and the gameplay result is shown.
    /// </summary>
    public Timestamp ChartEnd
    {
        get => chartEnd;
        set
        {
            if (chartEnd == value) return;
            
            chartEnd = value;
            EntryChanged?.Invoke(this, EventArgs.Empty);
        }
    }
    private Timestamp chartEnd = Timestamp.Zero;
    
    
    
    /// <summary>
    /// Should this chart be shown in tutorial mode?
    /// </summary>
    public bool TutorialMode
    {
        get => tutorialMode;
        set
        {
            if (tutorialMode == value) return;
            
            tutorialMode = value;
            EntryChanged?.Invoke(this, EventArgs.Empty);
        }
    }
    private bool tutorialMode = false;
    
    /// <summary>
    /// Should the <see cref="Reading"/> be determined automatically?
    /// </summary>
    public bool AutoReading
    {
        get => autoReading;
        set
        {
            if (autoReading == value) return;
            
            autoReading = value;
            EntryChanged?.Invoke(this, EventArgs.Empty);
        }
    }
    private bool autoReading = false;
    
    /// <summary>
    /// Should the <see cref="BpmMessage"/> be determined automatically?
    /// </summary>
    public bool AutoBpmMessage
    {
        get => autoBpmMessage;
        set
        {
            if (autoBpmMessage == value) return;
            
            autoBpmMessage = value;
            EntryChanged?.Invoke(this, EventArgs.Empty);
        }
    }
    private bool autoBpmMessage = false;
    
    /// <summary>
    /// Should the <see cref="ClearThreshold"/> be determined automatically?
    /// </summary>
    public bool AutoClearThreshold
    {
        get => autoClearThreshold;
        set
        {
            if (autoClearThreshold == value) return;
            
            autoClearThreshold = value;
            EntryChanged?.Invoke(this, EventArgs.Empty);
        }
    }
    private bool autoClearThreshold = true;

    /// <summary>
    /// Should the <see cref="ChartEnd"/> be determined automatically?
    /// </summary>
    public bool AutoChartEnd
    {
        get => autoChartEnd;
        set
        {
            if (autoChartEnd == value) return;
            
            autoChartEnd = value;
            EntryChanged?.Invoke(this, EventArgs.Empty);
        }
    }
    private bool autoChartEnd = true;
    
    
    
    /// <summary>
    /// Does a file exist at <c>VideoPath</c>?
    /// </summary>
    public bool VideoExists => File.Exists(AbsoluteVideoPath);
    
    /// <summary>
    /// Returns the integer part of the <see cref="Level"/>, and adds a + if the decimal part is >= 0.7.<br/>
    /// Returns '?' if <see cref="Level"/> is below 0.
    /// Returns '-' if chart file does not exist.
    /// </summary>
    /// <code>
    ///  12.6    -> "12"
    ///  12.7    -> "12+"
    ///  13.2    -> "13"
    /// -1.0     -> "?"
    ///  No File -> "-"
    /// </code>
    public string LevelString
    {
        get
        {
            if (!Exists) return "-";
            return RawLevelString;
        }
    }

    /// <summary>
    /// Returns the integer part of the <see cref="Level"/>, and adds a + if the decimal part is >= 0.7.<br/>
    /// Returns '?' if <see cref="Level"/> is below 0.
    /// </summary>
    /// <code>
    ///  12.6    -> "12"
    ///  12.7    -> "12+"
    ///  13.2    -> "13"
    /// -1.0     -> "?"
    /// </code>
    public string RawLevelString
    {
        get
        {
            if (Level < 0) return "?";
            
            return Math.Round(Level * 10) - (int)Level * 10 >= 7
                ? $"{(int)Level}+"
                : $"{(int)Level}";
        }
    }

    /// <summary>
    /// Returns the standard clear threshold for the specified difficulty.
    /// </summary>
    public static float GetAutoClearThreshold(Difficulty difficulty)
    {
        return difficulty switch
        {
            Difficulty.None => 0.45f,
            Difficulty.Normal => 0.45f,
            Difficulty.Hard => 0.55f,
            Difficulty.Expert => 0.8f,
            Difficulty.Inferno => 0.8f,
            Difficulty.WorldsEnd => 0.55f,
            _ => 0.8f,
        };
    }
}