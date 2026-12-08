using MegaCrit.Sts2.Core.Multiplayer.Game;
using MegaCrit.Sts2.Core.Runs;
using System.Threading.Tasks;

namespace AnthonyFunnyMod.Scripts.Utils;

public static class CreaturesUtils
{
    public static async Task KillAllAsync()
    {
        if (RunManager.Instance.NetService.Type is NetGameType.Singleplayer)
            RunManager.Instance.Abandon();
        else if (RunManager.Instance.NetService.Type is NetGameType.Host)
            NetWork.DeathSync.Death();
    }
}
