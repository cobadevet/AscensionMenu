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
   var p=Page("Interface");Go8(p,"Window, themes and hotkeys","Settings");
   Header(p,"CHARACTER EXCHANGE");
   Note(p,"Use trusted files only. This replaces build data, leaving identity and world links intact. Back up first.");
   string path=Path.Combine(Storage,"character.json");
   ActionButton(p,"Export Character",()=>{Directory.CreateDirectory(Storage);File.WriteAllText(path,Pack7(hero));return "Exported character.json";},false);
   Risk(p,"Import Character",()=>{var data=File.ReadAllText(path);Read7(CharacterFactory.RollCultivator(world.Rng,world.Date,MajorRealm.QiCondensation),data);Read7(hero,data);close();return "Build imported.";});
   Header(p,"ASCENSION MENU    /    1.0.0    •    cobadevet");
   ActionButton(p,"Check Installation",()=>typeof(Character).GetProperty("ModSlay")!=null||typeof(Character).GetField("ModSlay")!=null?"Simulation extension present. Target game 0.14.8.":"Simulation extension missing.",false);
  }
 }
}




