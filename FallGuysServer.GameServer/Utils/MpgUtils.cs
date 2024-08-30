using FG.Common;

namespace FallGuysServer.GameServer.Utils;

public static class MpgUtils
{
    public static bool TryGetNetObject(this MPGNetObjectManager manager, MPGNetID id, out MPGNetObject netObject)
    {
        netObject = manager.GetNetObject(id);
        return netObject != null;
    }
}
