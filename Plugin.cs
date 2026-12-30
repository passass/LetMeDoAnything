using BepInEx;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using LetMeDoAnything.Patches;

namespace LetMeDoAnything
{
    [BepInPlugin("com.nessu1n.letmedoanything", "LetMeDoAnything", PluginVersion)]
    public class Plugin : BasePlugin
    {
        public const string PluginVersion = "1.0.0";
        internal static ManualLogSource LogSource;

        public override void Load()
        {
            LogSource = Log;

            new PlateSlotPatch().Enable();
            new IgnoreRightClickRequirements().Enable();

            if (ClassUtils.IsPluginLoaded("com.fika.core"))
            {
                new ItemAddedPatch().Enable();
                new ItemRemovedPatch().Enable();
            }
        }
    }
}