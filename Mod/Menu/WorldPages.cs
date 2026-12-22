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
  void Go(int id){
   var l=world.Map.Locations.FirstOrDefault(x=>x.Id==id)??throw new Exception("This location is unavailable.");
   if(hero.HeldIn!=null||InnerWorld.InPocket(world,hero)||l.Type is LocationType.InnerWorld or LocationType.RealmChamber)throw new Exception("Use the native entry or exit for this location.");
   if(hero.LocationId!=id){Trips9.Remove(hero.LocationId);Trips9.Insert(0,hero.LocationId);if(Trips9.Count>6)Trips9.RemoveRange(6,Trips9.Count-6);Store();hero.ModLast=hero.LocationId+1;}
   hero.LocationId=id;hero.InUpperRealm=l.Upper;
   if(l.WorldGate)hero.KnownGates.Add(id);
   Companions.KeepClose(world);
  }
  void Teleport(){
   var page=Page("Teleport");Header(page,"WORLD MAP   /   "+world.LocationOf(hero).Name);
   Destinations101(page);var l=Search(page,"Place","Search city, sect, region or location…",world.Map.Locations.Where(x=>x.Type is not (LocationType.InnerWorld or LocationType.RealmChamber)),x=>$"{Words(x.Type)}   /   {x.Name}   {(x.Upper?"Upper Realm":"")} #{x.Id}");
   ActionButton(page,"Teleport to Location",()=>{Go(Require(l()).Id);return "Arrived at "+world.LocationOf(hero).Name;});
   ActionButton(page,"Teleport Home",()=>{if(hero.HomeLocationId is not int id)return "No home assigned.";Go(id);return world.LocationOf(hero).Name;});
   ActionButton(page,"Return to Previous Location",()=>{if(hero.ModLast==0)return "No previous location.";Go(hero.ModLast-1);return world.LocationOf(hero).Name;});
   var slot=Pick(page,"Waypoint",Enumerable.Range(1,10).Select(n=>"Slot "+n),0);
   string Key()=>$"{world.Seed}-{hero.Id}-{slot.Selected}";
   ActionButton(page,"Save Favorite Location",()=>{config.Marks[Key()]=hero.LocationId;Store();return "Waypoint saved.";},false);
   ActionButton(page,"Travel to Favorite",()=>{if(!config.Marks.TryGetValue(Key(),out var id))return "Unused waypoint.";Go(id);return world.LocationOf(hero).Name;});
   Travel9(page,slot,Key);
   var npc=Search(page,"Destination","Search a character…",Folk(),Who);
   ActionButton(page,"Teleport to NPC",()=>{Go(Require(npc()).LocationId);return world.LocationOf(hero).Name;});
   var sect=Search(page,"Gate","Search a sect…",Houses(),x=>x.Name);
   ActionButton(page,"Teleport to Sect",()=>{Go(Require(sect()).HomeLocationId);return world.LocationOf(hero).Name;});
   ActionButton(page,"Teleport to Upper Realm",()=>{UpperRealm.Ensure(world);Go(UpperRealm.Places(world).First(x=>x.Type==LocationType.City).Id);return "Entered upper city.";});
   ActionButton(page,"Unlock Known Gates",()=>{hero.KnownGates.UnionWith(world.Map.Locations.Where(x=>x.WorldGate).Select(x=>x.Id));return $"{hero.KnownGates.Count} known gates.";});
   ActionButton(page,"Reveal Map",()=>{
    foreach(var site in Sites.All(world).ToArray())if(!Sites.Knows(world,hero,site))Sites.Find(world,hero,site);
    hero.DiscoveredInheritances.UnionWith(world.Inheritances.Select(x=>x.Id));hero.DiscoveredStashes.UnionWith(world.Stashes.Keys);return "Sites, stashes and inheritances revealed.";
   });
  }
  void Inner(){
   var page=Page("Inner World");Header(page,"THE WORLD WITHIN");
   var name=InputLine(page,"World name",hero.InnerWorld?.Name??hero.Surname+" Sanctuary");
   var area=new VBoxContainer();
   void LandFields(){
    Empty(area);var iw=hero.InnerWorld;if(iw==null)return;
    InnerWorld.SettleLands(hero);
    Header(area,$"LEVEL {InnerWorld.Level(hero)}   /   {iw.Lands.Count} LANDS");
    var land=Pick(area,"Land",iw.Lands.Select((x,i)=>$"{i+1}   {x.Name}"),0);
    var fields=Add(area,new VBoxContainer());
    void DrawLand(){
     Empty(fields);if(land.Selected<0)return;
     var l=iw.Lands[land.Selected];
     var terrain=EnumField(fields,"Terrain",l.Terrain);
     var pop=Number(fields,"Population","Population",l.People,0,1000000000);
     var qi=Number(fields,"Land Qi","LandQi",l.Qi,0,100000,0.1);
     var flora=Number(fields,"Plants","Plants",l.Plants,0,100000,0.1);
     var fauna=Number(fields,"Grazers","Grazers",l.Grazers,0,100000,0.1);
     var hunters=Number(fields,"Hunters","Hunters",l.Hunters,0,100000,0.1);
     var vein=Check(fields,"Spirit vein",l.Vein);
     ActionButton(fields,"Apply Land",()=>{
      l.Terrain=terrain();l.People=(long)pop.Value;l.Qi=qi.Value;l.Plants=flora.Value;l.Grazers=fauna.Value;l.Hunters=hunters.Value;l.Vein=vein.ButtonPressed;
      return "Land updated.";
     });
    }
    land.ItemSelected+=_=>DrawLand();DrawLand();
    var dao=EnumField(area,"World law",DaoPath.Space);
    ActionButton(area,"Add World Law",()=>{if(!iw.Daos.Contains(dao()))iw.Daos.Add(dao());return "Law added.";});
    ActionButton(area,"Remove World Law",()=>{iw.Daos.Remove(dao());return "Law removed.";});
    var material=Search(area,"InnerStock","Resource to store…",GameData.Materials,x=>x.Name);
    ActionButton(area,"Add Resources",()=>{Inventory.Add(world,iw.Stores,Require(material()).CreateItem(100,1));return "Added 100 to inner stores.";});
   }
   ActionButton(page,"Create / Rename Inner World",()=>{
    hero.InnerWorld??=new InnerWorldState{Opened=world.Date};hero.InnerWorld.Name=name.Text;LandFields();return "Inner world ready.";
   });
   ActionButton(page,"Max World Development",()=>{
    if(hero.InnerWorld==null)return "Create an inner world first.";
    hero.InnerWorld.Growth=InnerWorld.GrowthSteps.Max();DaoConcepts.OpenEvery(hero,DaoPath.Space);hero.SetDao(DaoPath.Space,100);LandFields();return "Growth maximized. Highest level requires immortality.";
   });
   ActionButton(page,"Enter Inner World",()=>InnerWorld.Enter(world,hero));
   ActionButton(page,"Leave Inner World",()=>InnerWorld.Leave(world,hero));
   Note(page,"Ascension can change your sect and leave companions behind. Create a snapshot first.");
   ActionButton(page,"Unlock Ascension",()=>{
    if(hero.Realm>=MajorRealm.TrueImmortal)return "Already immortal.";
    SetRealm(hero,MajorRealm.DeityTransformation,Realms.Get(MajorRealm.DeityTransformation).Stages);
    hero.ActiveState.Qi=hero.ActiveState.QiRequired;return "Ascension threshold reached.";
   });
   ActionButton(page,"Ascend to Upper Realm",()=>{
    if(hero.ActiveState.Realm!=MajorRealm.DeityTransformation)return "Reach Deity Transformation first.";
    var msg=Ascension.Complete(world,hero,true,true);close();return msg;
   });
   Add(page,area);LandFields();
  }
  void Launch(string name,params object[] args){
   var m=game.GetType().GetMethods(Flags|BindingFlags.Public).First(x=>x.Name==name&&(args.Length==0?x.GetParameters().Length==0:x.GetParameters().Length>=args.Length&&x.GetParameters()[0].ParameterType.IsInstanceOfType(args[0])));
   var values=m.GetParameters().Select((p,i)=>i<args.Length?args[i]:p.HasDefaultValue?p.DefaultValue:null).ToArray();
   close();m.Invoke(game,values);
  }
  void Events(){
   var page=Page("Events");Events104(page);Header(page,"WORLD RULES");
   var age=Check(page,"Freeze NPC aging",hero.ModFreezeAge);var quiet=Check(page,"Pause random player events",hero.ModQuiet);
   ActionButton(page,"Apply World Rules",()=>{hero.ModFreezeAge=age.ButtonPressed;hero.ModQuiet=quiet.ButtonPressed;return "World rules applied.";});
   Note(page,"Scripted quests and faction simulation continue. Use Sects to start or end wars.");
   Header(page,"ENCOUNTERS");
   var kind=Search(page,"Boss","Search beasts…",Beasts.Kinds,k=>k.Name);
   var realm=EnumField(page,"Enemy realm",MajorRealm.FoundationBuilding);
   var size=Number(page,"Horde size","Horde",3,2,12);
   var spar=Check(page,"Sparring battle",true);
   ActionButton(page,"Spawn Enemy",()=>Spawn(Require(kind()),realm()).Item1.FullName+" spawned.");
   ActionButton(page,"Spawn World Boss",()=>{
    var b=Spawn(Require(kind()),MajorRealm.GoldenImmortal).Item1;b.BloodlinePurity=100;b.Attributes.Strength+=500;b.Attributes.Constitution+=500;return b.FullName+" spawned at your location.";
   });
   ActionButton(page,"Spawn Ancient Cultivator",()=>{
    var n=CharacterFactory.RollCultivator(world.Rng,world.Date,MajorRealm.GoldenImmortal);
    world.Add(n);n.LocationId=hero.LocationId;n.InUpperRealm=hero.InUpperRealm;n.BirthDate=world.Date.AddYears(1200);return n.FullName+" appeared.";
   });
   string Battle(int count){
    var enemy=Spawn(Require(kind()),realm());var others=Enumerable.Range(1,count-1).Select(i=>Spawn(kind(),realm())).ToList();
    var session=new CombatSession(world,hero,enemy.Item1,null,enemy.Item2,spar.ButtonPressed,others);
    Launch("StartCombat",session,spar.ButtonPressed);return "Battle started.";
   }
   ActionButton(page,"Start Custom Battle",()=>Battle(1),false);
   ActionButton(page,"Trigger Beast Horde",()=>Battle((int)size.Value),false);
   Header(page,"WORLD EVENTS");
   ActionButton(page,"Trigger Auction",()=>{if(world.PendingEvent!=null)return "Resolve the current event first.";if(EventCatalog.Trigger(world,hero,"auction")==null)return "No auction available.";Launch("AfterAction");return "Auction opened.";},false);
   ActionButton(page,"Trigger Tribulation",()=>{if(Realms.IsMax(hero.ActiveState.Realm))return "Highest realm reached.";Launch("Tribulation","The storm gathers.",false,0,null);return "Trial started.";},false);
   var mystic=Search(page,"Mystic","Search mystic realms…",world.MysticSites,x=>world.Map.Get(x.LocationId).Name);
   ActionButton(page,"Visit Mystic Realm",()=>{Go(Require(mystic()).LocationId);Launch("AfterAction");return "Arrived.";},false);
   var legacy=Search(page,"Legacy","Search unclaimed inheritances…",world.Inheritances.Where(x=>!x.Claimed),x=>x.Name);
   ActionButton(page,"Reveal & Visit Inheritance",()=>{var x=Require(legacy());hero.DiscoveredInheritances.Add(x.Id);Go(x.LocationId);Launch("AfterAction");return "Inheritance discovered.";},false);
  }
 }
}
