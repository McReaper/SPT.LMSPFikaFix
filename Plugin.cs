using BepInEx;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;

namespace LMSPFikaFix
{
    // Officially requires Fika and LMSP (README, release, Forge page), but neither is a
    // BepInDependency: a player without LMSP still needs the fix for the other players'
    // swaps, since their game works out the hits it deals to them.
    [BepInPlugin("com.mcreaper.lmspfikafix", "LMSP Fika Fix", "2.0.0")]
    public class Plugin : BasePlugin
    {
        internal static ManualLogSource LogSource;

        public override void Load()
        {
            LogSource = Log;

            Harmony.CreateAndPatchAll(typeof(Plugin).Assembly, "com.mcreaper.lmspfikafix");

            LogSource.LogInfo("LMSP Fika Fix loaded");
        }
    }
}
