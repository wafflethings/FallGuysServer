namespace FallGuysServer.GameServer.Utils;

/// <summary>
/// increases by one every access, creates a unique value
/// </summary>
public class Iota 
{
    public uint Next => _value++;
    private uint _value;
}
