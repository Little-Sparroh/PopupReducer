using HarmonyLib;
using UnityEngine;

[HarmonyPatch]
public static class PopupPatches
{
    private const float Scale = 0.5f;
    private const float RightShift = 200f;

    private const float SpawnXThreshold = -200f;

    [HarmonyPatch(typeof(UpgradePopup), "Update")]
    [HarmonyPostfix]
    private static void UpgradePopup_Update_Postfix(UpgradePopup __instance)
    {
        if (__instance == null)
            return;

        var enabled = ConfigManager.EnableReducer != null && ConfigManager.EnableReducer.Value;

        if (!enabled)
        {
            __instance.transform.localScale = Vector3.one;
            return;
        }

        __instance.transform.localScale = new Vector3(Scale, Scale, 1f);

        var rt = __instance.RectTransform;
        var pos = rt.anchoredPosition;


        if (pos.x < SpawnXThreshold) rt.anchoredPosition = new Vector2(pos.x + RightShift, pos.y);
    }
}