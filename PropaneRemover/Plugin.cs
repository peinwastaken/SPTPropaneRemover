using BepInEx;
using BepInEx.Unity.IL2CPP;
using PropaneRemover.Patches;

namespace PropaneRemover
{
    [BepInPlugin(ModInfo.ModGuid, ModInfo.Name, ModInfo.Version)]
    [BepInDependency("com.sptushonka.core", "~5.0.0")]
    public class Plugin : BasePlugin
    {
        public override void Load()
        {
            new HandlerExplosionStartPatch().Enable();

            Log.LogInfo("Plugin loaded successfully");
        }
    }
}
