namespace SaturnData.IO.Components;

public class ControllerInputComponent : IoComponent
{
    public override IoMessageType MessageType { get; }
    public override byte[] ToBytes()
    {
        throw new System.NotImplementedException();
    }

    public override void FromBytes(byte[] data)
    {
        throw new System.NotImplementedException();
    }
}