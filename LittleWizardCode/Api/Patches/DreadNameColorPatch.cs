using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Models;
using LittleWizardCharacter = LittleWizard.LittleWizardCode.Character.LittleWizard;

namespace LittleWizard.LittleWizardCode.Api.Patches;

// DreadNameColor only exists on 0.114.0+; Prepare() skips this class on 0.111.x.
[HarmonyPatch(typeof(CharacterModel))]
public static class DreadNameColorPatch
{
    private static bool Prepare() =>
        AccessTools.PropertyGetter(typeof(CharacterModel), "DreadNameColor") != null;

    [HarmonyPatch("DreadNameColor", MethodType.Getter)]
    [HarmonyPostfix]
    // ReSharper disable once InconsistentNaming
    public static void Postfix(CharacterModel __instance, ref Color __result)
    {
        if (__instance is LittleWizardCharacter)
        {
            __result = LittleWizardCharacter.CharacterColor;
        }
    }
}
