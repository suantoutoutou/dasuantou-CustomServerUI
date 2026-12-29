using System;
namespace Suantou.CustomServerUI;
internal static class Rules
{
    internal static bool Valid(string name) => name.Length is >0 and <=32 && name.IndexOfAny(['<','>','\r','\n','\\','\t'])<0;
    internal static bool Title(string? value)
    {
        if (value == null || value.Length > 32) return false;
        var v = value.Trim();
        return v.Equals("PvE Zone", StringComparison.OrdinalIgnoreCase) ||
            v.Equals("PvE 区域", StringComparison.OrdinalIgnoreCase) ||
            v.Equals("PvE区域", StringComparison.OrdinalIgnoreCase);
    }
    internal static bool Target(string path,bool menu,bool selection) =>
        (selection && path.EndsWith("/CharacterSlotView_pve/InfoPart/Header/Texts/Title",StringComparison.Ordinal)) ||
        (menu && (path.EndsWith("/ChangeGameModeButton/Available/MainTextContainer/MainText",StringComparison.Ordinal) ||
                  path.EndsWith("/ChangeGameModeButton/Available/MainTextContainer/MainTextHover",StringComparison.Ordinal)));
}
