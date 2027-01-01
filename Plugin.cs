using BepInEx;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;

namespace LMSPFikaFix
{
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