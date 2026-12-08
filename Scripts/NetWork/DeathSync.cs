using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Multiplayer;
using MegaCrit.Sts2.Core.Multiplayer.Game;
using MegaCrit.Sts2.Core.Multiplayer.Game.Lobby;
using MegaCrit.Sts2.Core.Nodes.Screens.Capstones;
using MegaCrit.Sts2.Core.Nodes.Screens.Map;
using MegaCrit.Sts2.Core.Runs;
using STS2RitsuLib.Networking.Sidecar;
using System;
using System.Runtime.InteropServices;
using System.Threading.Tasks;

namespace AnthonyFunnyMod.Scripts.NetWork;

public static class DeathSync
{
    [StructLayout(LayoutKind.Sequential, Size = 1)]
    public struct DeathMessage { };
    private static readonly RitsuLibSidecarMessageDescriptor<DeathMessage> Descriptor = new(
        ModMain.ModId,
        "death",
        m => [],
        d => default,
        RitsuLibSidecarDeliverySemantics.StableSync,
        true
        );
    public static void Register()
    {
        _pingSubscription ??= RitsuLibSidecarTypedMessageRegistry.Subscribe(Descriptor, OnDeathMessageReceived);
    }
    private static IDisposable? _pingSubscription;
    private static async void OnDeathMessageReceived(RitsuLibSidecarTypedDispatchContext<DeathMessage> context)
    {
        if (context.IsHostIngest)
        {
            ModMain.Logger.Warn($"death message from client(netid: {context.SenderNetId})");
            return;
        }
        RunManager runManager = RunManager.Instance;
        try
        {
#pragma warning disable CS8602
            NCapstoneContainer.Instance.Close();
            NMapScreen.Instance.Close(animateOut: false);
#pragma warning restore CS8602
        }
        catch (Exception value)
        {
            ModMain.Logger.Error($"Exception thrown while trying to stop run: {value}");
        }
        Traverse traverse = Traverse.Create(runManager);
        traverse.Property(nameof(RunManager.IsAbandoned)).SetValue(true);//same as runManager.IsAbandoned = true;   
        {
            Traverse method = traverse.Method("GuaranteeKillAllPlayers");
            if (method.MethodExists())
            {
                Task task = method.GetValue<Task>();
                await task;
            }
        }//invoke runManager.GuaranteeKillAllPlayers()
    }
    public static void Death()
    {
        if (RunManager.Instance.NetService.Type is not NetGameType.Host)
        {
            throw new InvalidOperationException("Death can only be called as host!");
        }
        RitsuLibSidecarTypedMessageRegistry.Broadcast(RunManager.Instance, Descriptor, default);
        RunLobby? lobbdy = RunManager.Instance.RunLobby;
        if (lobbdy != null)
        {
            Traverse.Create(lobbdy).Field("_lobbyListener").GetValue<IRunLobbyListener>()?.RunAbandoned();
            Traverse.Create(lobbdy).Field("_netService").GetValue<INetGameService>()?.Disconnect(NetError.HostAbandoned);
        }
    }
}
