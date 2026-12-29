using System;
using System.Reflection;
using BepInEx;
using BepInEx.Unity.IL2CPP;
using EFT.UI;
using HarmonyLib;
using SPTushonka.Reflection.Patching;
using TMPro;
using UnityEngine;

namespace Suantou.CustomServerUI;

[BepInPlugin("com.suantou.customserverui","Suantou.CustomServerUI","1.0.0")]
[BepInDependency("com.sptushonka.core")]
[BepInIncompatibility("com.suantou.customui")]
public sealed class Plugin : BasePlugin
{
    internal static string Label = "";
    internal static bool Menu, Selection, Corner;
    internal static BepInEx.Logging.ManualLogSource? Logger;
    private static readonly string[] Paths = {
        "Menu UI/UI/CharacterSelectionScreen/CharactersContainer/CharacterSlotView_pve/InfoPart/Header/Texts/Title",
        "Common UI/Common UI/MenuScreen/ChangeGameModeButton/Available/MainTextContainer/MainText",
        "Common UI/Common UI/MenuScreen/ChangeGameModeButton/Available/MainTextContainer/MainTextHover"
    };
    private readonly System.Collections.Generic.List<ModulePatch> hooks = new();

    public override void Load()
    {
        Logger = Log;
        if (Application.isBatchMode || !Config.Bind("General","Enabled",true,"Enable branding after restart.").Value) return;
        Label = Config.Bind("General","ServerName","蒜头special","Plain text / 服务器显示名，重启生效").Value.Trim();
        Menu = Config.Bind("Display","Menu",true,"Main menu and hover / 主菜单").Value;
        Selection = Config.Bind("Display","Selection",true,"Character selection / 角色选择").Value;
        Corner = Config.Bind("Display","Corner",true,"Version label / 左下角").Value;
        if (!Rules.Valid(Label) || AppDomain.CurrentDomain.GetData("suantou.ui.v4.hooks") != null)
        {
            Log.LogWarning("Invalid ServerName or legacy UI script detected. Skipping branding.");
            return;
        }
        if (Menu || Selection) Install(new TitlePatch());
        if (Corner) Install(new CornerPatch());
        Log.LogInfo($"Installed {hooks.Count} UI hooks.");
        try
        {
            if (Corner)
            {
                var ui = UnityEngine.Object.FindObjectOfType<PreloaderUI>();
                if (ui != null && ui._sessionModeText == "PvE") ui.RefreshCornerLabel();
            }
            foreach (string path in Paths)
            {
                var go = GameObject.Find(path);
                if (go == null) continue;
                TMP_Text t = go.GetComponent<TextMeshProUGUI>();
                if (t != null && Rules.Title(t.text) && Rules.Target("/"+path,Menu,Selection)) t.text = Label;
            }
        }
        catch (Exception e) { Log.LogWarning("Initial refresh skipped: " + e.Message); }
    }

    private void Install(ModulePatch hook)
    {
        try { hook.Enable(); hooks.Add(hook); }
        catch (Exception e) { Log.LogError(hook.GetType().Name + ": " + e.Message); }
    }
}

public sealed class TitlePatch : ModulePatch
{
    protected override MethodBase GetTargetMethod() => AccessTools.PropertySetter(typeof(TMP_Text),"text")
        ?? throw new MissingMethodException("TMP_Text.set_text");
    [PatchPrefix]
    public static void Prefix(TMP_Text __instance, ref string __0)
    {
        if (!Rules.Title(__0)) return;
        try
        {
            if (__instance == null) return;
            var node = __instance.transform;
            string path = "";
            for (int i=0; i<5 && node!=null; ++i, node=node.parent)
                path = "/" + node.name + path;
            if (Rules.Target(path,Plugin.Menu,Plugin.Selection)) __0 = Plugin.Label;
        }
        catch (Exception e) { Plugin.Logger?.LogWarning(e.Message); }
    }
}

public sealed class CornerPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod() => AccessTools.Method(typeof(PreloaderUI),"RefreshCornerLabel",Type.EmptyTypes)
        ?? throw new MissingMethodException("PreloaderUI.RefreshCornerLabel");
    [PatchPrefix]
    public static void Prefix(PreloaderUI __instance)
    {
        try
        {
            if (__instance != null && __instance._sessionModeText == "PvE")
                __instance._sessionModeText = Plugin.Label;
        }
        catch (Exception e) { Plugin.Logger?.LogWarning(e.Message); }
    }
}
