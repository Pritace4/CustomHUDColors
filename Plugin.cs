using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using Nautilus.Handlers;
using UnityEngine;
using UnityEngine.UI;

[BepInPlugin("com.Pritace.customhud", "Custom HUD Colors", "1.0.0")]
[BepInDependency("com.snmodding.nautilus")]
public class Plugin : BaseUnityPlugin
{
    internal static ManualLogSource ModLogger;
    public static ModConfig ModSettings { get; private set; }

    private void Awake()
    {
        ModLogger = base.Logger;
        ModSettings = OptionsPanelHandler.RegisterModOptions<ModConfig>();
        Harmony.CreateAndPatchAll(typeof(Plugin).Assembly);
        ModLogger.LogInfo("Custom HUD Colors has loaded successfully!");
    }
}

[HarmonyPatch(typeof(uGUI_HealthBar), "LateUpdate")]
public class HealthBarColorPatch
{
    [HarmonyPostfix]
    public static void Postfix(uGUI_HealthBar __instance)
    {
        if (!Plugin.ModSettings.EnableCustomColors) return;

        if (__instance.icon != null)
        {
            Image[] iconImages = __instance.icon.GetComponentsInChildren<Image>(true);
            foreach (Image img in iconImages)
            {
                img.color = new Color(
                    Plugin.ModSettings.HealthIconR / 255f,
                    Plugin.ModSettings.HealthIconG / 255f,
                    Plugin.ModSettings.HealthIconB / 255f,
                    Plugin.ModSettings.HealthIconA / 255f
                );
            }
        }

        if (__instance.bar != null)
        {
            Color barColor = new Color(
                Plugin.ModSettings.HealthR / 255f,
                Plugin.ModSettings.HealthG / 255f,
                Plugin.ModSettings.HealthB / 255f,
                Plugin.ModSettings.HealthA / 255f
            );
            __instance.bar.color = barColor;
            __instance.bar.borderColor = barColor;
        }
    }
}

[HarmonyPatch(typeof(uGUI_OxygenBar), "LateUpdate")]
public class OxygenBarColorPatch
{
    [HarmonyPostfix]
    public static void Postfix(uGUI_OxygenBar __instance)
    {
        if (!Plugin.ModSettings.EnableCustomColors) return;

        if (__instance.bar != null)
        {
            Color barColor = new Color(
                Plugin.ModSettings.OxygenR / 255f,
                Plugin.ModSettings.OxygenG / 255f,
                Plugin.ModSettings.OxygenB / 255f,
                Plugin.ModSettings.OxygenA / 255f
            );
            __instance.bar.color = barColor;
            __instance.bar.borderColor = barColor;
        }
    }
}

[HarmonyPatch(typeof(uGUI_FoodBar), "LateUpdate")]
public class FoodBarColorPatch
{
    [HarmonyPostfix]
    public static void Postfix(uGUI_FoodBar __instance)
    {
        if (!Plugin.ModSettings.EnableCustomColors) return;

        if (__instance.icon != null)
        {
            Image[] iconImages = __instance.icon.GetComponentsInChildren<Image>(true);
            foreach (Image img in iconImages)
            {
                img.color = new Color(
                    Plugin.ModSettings.FoodIconR / 255f,
                    Plugin.ModSettings.FoodIconG / 255f,
                    Plugin.ModSettings.FoodIconB / 255f,
                    Plugin.ModSettings.FoodIconA / 255f
                );
            }
        }

        if (__instance.bar != null)
        {
            Color barColor = new Color(
                Plugin.ModSettings.FoodR / 255f,
                Plugin.ModSettings.FoodG / 255f,
                Plugin.ModSettings.FoodB / 255f,
                Plugin.ModSettings.FoodA / 255f
            );
            __instance.bar.color = barColor;
            __instance.bar.borderColor = barColor;
        }
    }
}

[HarmonyPatch(typeof(uGUI_WaterBar), "LateUpdate")]
public class WaterBarColorPatch
{
    [HarmonyPostfix]
    public static void Postfix(uGUI_WaterBar __instance)
    {
        if (!Plugin.ModSettings.EnableCustomColors) return;

        if (__instance.icon != null)
        {
            Image[] iconImages = __instance.icon.GetComponentsInChildren<Image>(true);
            foreach (Image img in iconImages)
            {
                img.color = new Color(
                    Plugin.ModSettings.WaterIconR / 255f,
                    Plugin.ModSettings.WaterIconG / 255f,
                    Plugin.ModSettings.WaterIconB / 255f,
                    Plugin.ModSettings.WaterIconA / 255f
                );
            }
        }

        if (__instance.bar != null)
        {
            Color barColor = new Color(
                Plugin.ModSettings.WaterR / 255f,
                Plugin.ModSettings.WaterG / 255f,
                Plugin.ModSettings.WaterB / 255f,
                Plugin.ModSettings.WaterA / 255f
            );
            __instance.bar.color = barColor;
            __instance.bar.borderColor = barColor;
        }
    }
}