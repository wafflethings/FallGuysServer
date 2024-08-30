using FGClient;
using UnityEngine;

namespace FallGuysServer.GameServer.MpgObjectSpawning;

public static class NetworkPrefabUtils
{
    private static Dictionary<string, int>? s_networkedPrefabHashes;
    private static Dictionary<int, GameObject>? s_hashToPrefab;

    public static int GetHash(string name)
    {
        if (s_networkedPrefabHashes == null)
        {
            throw new Exception("Call FillHashDict first!");
        }

        return s_networkedPrefabHashes[name];
    }

    public static GameObject? GetPrefab(string name)
    {
        if (s_networkedPrefabHashes == null || s_hashToPrefab == null)
        {
            throw new Exception("Call FillHashDict first!");
        }
        
        if (!s_networkedPrefabHashes.TryGetValue(name, out int hash))
        {
            return null;
        }

        return s_hashToPrefab[hash];
    }

    public static void FillHashDict(List<GameObject> networkedObjectPrefabs)
    {
        s_networkedPrefabHashes = new Dictionary<string, int>();
        s_hashToPrefab = new Dictionary<int, GameObject>();
        
        foreach (GameObject gameObject in networkedObjectPrefabs)
        {
            int hash = gameObject.name.GetHashCode();
            s_networkedPrefabHashes.Add(gameObject.name, hash);
            s_hashToPrefab.Add(hash, gameObject);
        }
    }
}
