using Cultivation.Sim.Dynasty;
using Cultivation.Sim.Minigames;
using System.Reflection;
using System.Text.Json;
using Godot;
using Cultivation.Sim;
using Cultivation.Sim.Arts;
using Cultivation.Sim.Bodies;
using Cultivation.Sim.Characters;
using Cultivation.Sim.Combat;
using Cultivation.Sim.Core;
using Cultivation.Sim.Cultivation;
using Cultivation.Sim.Events;
using Cultivation.Sim.Factions;
using Cultivation.Sim.Items;
using Cultivation.Sim.Professions;
using Cultivation.Sim.Social;
using Cultivation.Sim.Systems;
using Cultivation.Sim.Worlds;
using Cultivation.Sim.Persistence;
using File=System.IO.File;
using Attr=Cultivation.Sim.Characters.Attributes;
namespace AscensionMenu;
public sealed partial class Editor {
 sealed partial class Manager {

  public static readonly string[] Accents={"ffedc7","93ffda","ffaaa5","a7ccff"};
  public void Limited7(){var p=Page("Character");Header(p,hero.FullName);Note(p,"Your original character remains in the world. Open More / Other Lives to return.");Forms7();}
  void Menu7(){
   var p=Page("Interface");Header(p,"APPEARANCE   /   SHORTCUTS");
   var accent=Pick(p,"Accent",new[]{"Imperial Gold","Jade","Crimson","Midnight"},Math.Clamp(config.Accent,0,3));
   var keys=new[]{Key.F5,Key.F6,Key.F7,Key.F8,Key.F9,Key.F10,Key.F11,Key.F12};
   var slots=keys.Select(k=>Pick(p,k.ToString(),new[]{"None","Immortality","Infinite Qi","Body Shield","One Hit Kill","Instant Win","No Cooldown"},Math.Clamp(config.Shortcuts.GetValueOrDefault(k),0,6))).ToArray();
   ActionButton(p,"Apply Interface",()=>{config.Accent=accent.Selected;config.Shortcuts.Clear();for(int i=0;i<keys.Length;i++)if(slots[i].Selected>0&&keys[i]!=MenuKey)config.Shortcuts[keys[i]]=slots[i].Selected;Store();return "Applied. Reopen to refresh colors.";},false);
   Risk(p,"Reset Menu Settings",()=>{config=new();Store();return "Defaults restored. Reopen with Insert.";});
   Header(p,"CHARACTER EXCHANGE");
   Note(p,"Use trusted files only. This replaces build data, leaving identity and world links intact. Back up first.");
   string path=Path.Combine(Storage,"character.json");
   ActionButton(p,"Export Character",()=>{Directory.CreateDirectory(Storage);File.WriteAllText(path,Pack7(hero));return "Exported character.json";},false);
   Risk(p,"Import Character",()=>{var data=File.ReadAllText(path);Read7(CharacterFactory.RollCultivator(world.Rng,world.Date,MajorRealm.QiCondensation),data);Read7(hero,data);close();return "Build imported.";});
   Header(p,"ASCENSION MENU    /    0.8.0    •    cobadevet");
   ActionButton(p,"Check Installation",()=>typeof(Character).GetProperty("ModSlay")!=null||typeof(Character).GetField("ModSlay")!=null?"Simulation extension present. Target game 0.14.8.":"Simulation extension missing.",false);
  }
 }
}

