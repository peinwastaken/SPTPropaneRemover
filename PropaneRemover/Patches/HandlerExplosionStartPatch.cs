using EFT.GameTriggers;
using HarmonyLib;
using SPTushonka.Reflection.Patching;
using System.Reflection;

namespace PropaneRemover.Patches
{
    internal class HandlerExplosionStartPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(HandlerExplosion), nameof(HandlerExplosion.Start));
        }

        [PatchPostfix]
        public static void Postfix(HandlerExplosion __instance)
        {
            __instance.gameObject.SetActive(false);
        }
    }
}
