namespace SaturnData.IO;

public struct IoHardwareInitResult
{
    public IoHardwareInitResult(bool input, bool color)
    {
        IsInputHardwareInitialized = input;
        IsColorHardwareInitialized = color;
    }
    
    /// <summary>
    /// Has the input hardware successfully initialized?
    /// </summary>
    public readonly bool IsInputHardwareInitialized;
    
    /// <summary>
    /// Has the color hardware successfully initialized?
    /// </summary>
    public readonly bool IsColorHardwareInitialized;
}