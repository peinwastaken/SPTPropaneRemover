using BepInEx;
using PropaneRemover.Patches;

namespace PropaneRemover
{
    [BepInPlugin(MyPluginInfo.PLUGIN_GUID, MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
    public class Plugin : BaseUnityPlugin
    {
        internal void Awake()
        {
            new HandlerExplosionStartPatch().Enable();
        }
    }
}
