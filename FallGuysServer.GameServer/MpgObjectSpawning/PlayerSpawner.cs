using FallGuysServer.GameServer.Utils;
using FG.Common;
using RootMotion;
using UnityEngine;

namespace FallGuysServer.GameServer.MpgObjectSpawning;

public class PlayerSpawner : MpgSpawner<GameMessageClientRequestSpawnPlayer>
{
    public const string FallGuyPrefabName = "FallGuy";
    public const MPGNetObject.ObjectPositioningPolicy PositioningPolicy = MPGNetObject.ObjectPositioningPolicy.DirectPositioning;
    public const MPGNetObject.TransformExtrapolationPolicy ExtrapolationPolicy = MPGNetObject.TransformExtrapolationPolicy.ExtrapolateFromSnapshots;
    public const ReceiveTransformInterpolate ReceivedTransformInterpolation = ReceiveTransformInterpolate.None;
    
    private static Iota s_playerId = new();
        
    public override EnumSpawnObjectType ObjectHandled => EnumSpawnObjectType.PLAYER;
    
    public override GameMessageServerSpawnObject Spawn(GameMessageClientRequestSpawnPlayer request)
    {
        Plugin.Log.LogMessage($"Spawning player with networkID {request._networkID}");
        
        CustomisationSelections customisations = new("colour_crownrank_01", "pattern_s4_095", "top_s4_propella_hat_02", "bottom_s4_propella_hat_02", "monolithic_none_01", "face_generic_001",
            "celebration_generic_003", "nickname_s4_009", "nameplate_s4_050", "emote_s4_035", "emote_s4_036", "emote_s4_037", "emote_s4_038");
        // when really implementing this use CustomisationSelections.FromLoadoutDto()
        
        byte[] spawnData = NetworkAware_Player_NoEditor.NetworkAwarePlayer.encodeSpawnData(request._networkID, s_playerId.Next, "accountId", "win", request._playerName, 
            $"GeneratedName ({request._playerName})", 0, -1, "PartyId", 0, false, customisations);

        MultiplayerStartingPosition startPos = UnityEngine.Object.FindObjectOfType<MultiplayerStartingPosition>(); // TODO when cms loading implemented load gamerules and get a spawnpoint normally
        
        GameMessageServerSpawnObject message = new();
        message.Init(new NetObjectSpawnData // param order copied from GameMessageServerSpawnObject.
        {
            //create a gamemanager manually, cgm does it usually
            _netID = GlobalGameStateServer.Instance.NetObjectManager.getNextNetID(),
            _subNetIDs = [],
            _subObjectHashes = [],
            _spawnObjectType = EnumSpawnObjectType.PLAYER,
            _hash = NetworkPrefabUtils.GetHash(FallGuyPrefabName),
            _position = startPos.transform.position,
            _rotation = startPos.transform.rotation,
            _scale = Vector3.one,
            _playoutBufferModifier = 1,
            _syncTransform = true,
            _extrapolationPolicy = ExtrapolationPolicy,
            _receiveTransformInterpolationMode = ReceivedTransformInterpolation,
            _spawnData = spawnData,
            _creationMode = NetObjectSpawnData.EnumCreationMode.Spawn
        }, true);
        
        return message;
    }
}
