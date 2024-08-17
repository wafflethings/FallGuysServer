using FallGuysServer.GameServer.Utils;
using FG.Common;

namespace FallGuysServer.GameServer.MpgObjectSpawning;

public abstract class MpgSpawner<T>
{
    /// <summary>
    /// the type of object handled by this spawner
    /// </summary>
    public abstract EnumSpawnObjectType ObjectHandled { get; }

    /// <summary>
    /// Instantiates the object and generates the message sent to the client to spawn the object.
    /// </summary>
    /// <returns>The message sent to the client</returns>
    public abstract GameMessageServerSpawnObject Spawn(T spawnSettings);
}
