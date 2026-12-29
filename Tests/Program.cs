using System;
using Suantou.CustomServerUI;
string menu="/UI/ChangeGameModeButton/Available/MainTextContainer/MainText";
string slot="/Menu/CharacterSlotView_pve/InfoPart/Header/Texts/Title";
bool[] tests = [
 Rules.Title("PvE 区域"), Rules.Title("PvE区域"), Rules.Title("PVE ZONE"), !Rules.Title(null), !Rules.Title("PvP Zone"),
 Rules.Target(menu,true,false), Rules.Target(menu+"Hover",true,false), !Rules.Target(menu,false,true),
 Rules.Target(slot,false,true), !Rules.Target(slot,true,false), !Rules.Target(slot.Replace("pve","pvp"),true,true),
 !Rules.Target("/Other/Title",true,true), Rules.Valid("蒜头special"), !Rules.Valid("<x>"), !Rules.Valid(""), !Rules.Valid(new string('a',33))
];
if(Array.IndexOf(tests,false)>=0)throw new Exception("UI rule failed");
Console.WriteLine($"{tests.Length} checks passed.");
