using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Multiplayer.Game;
using MegaCrit.Sts2.Core.Runs;
using System.Threading.Tasks;

namespace AnthonyFunnyMod.Scripts.Utils;

public static class CreaturesUtils
{

    public static async Task KillAllAsync(params Creature[] creatures)
    {
        if (RunManager.Instance.NetService.Type is NetGameType.Singleplayer or NetGameType.Host)
        {
            RunManager.Instance.Abandon();
        }
    }
}
