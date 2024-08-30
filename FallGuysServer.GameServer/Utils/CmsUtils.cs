using FG.Common.CMS;

namespace FallGuysServer.GameServer.Utils;

public static class CmsUtils
{
    private const int MaxPlayers = 60;
    private const int MinPlayers = 1;

    public static int GetMinPlayers(this Show show) => show.Size.SizeSubType != SizeSwitch.ESizeSubType.Override ? MinPlayers : show.Size.MinPlayers;
    
    public static int GetMaxPlayers(this Show show) => show.Size.SizeSubType != SizeSwitch.ESizeSubType.Override ? MaxPlayers : show.Size.MaxPlayers;

    public static Round GetRandomRound(this Show show, int roundNumber, int participants)
    {
        List<RoundPool.Stage> eligible = new();
        foreach (RoundPool.Stage stage in show.DefaultEpisode.RoundPool.Stages)
        {
            if (!stage.CanBeAtStage(roundNumber) || participants < stage.Round.GameRules.MinParticipants || participants > stage.Round.GameRules.MaxParticipants)
            {
                continue;
            }
            eligible.Add(stage);
        }
        return eligible.Count > 0 ? eligible[UnityEngine.Random.Range(0, eligible.Count)].Round : show.DefaultEpisode.FallbackRound;
    }
}
