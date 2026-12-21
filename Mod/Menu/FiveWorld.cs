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

  void FamilyFive(){
   var p=Page("Dynasty");Header(p,"HOUSE & SUCCESSION");
   ActionButton(p,"Found Clan",()=>DynastySystem.FoundClan(world,hero));
   var partner=Search(p,"SpouseFive","Choose a companion…",Folk().Where(x=>hero.IsDaoCompanion(x.Id)),x=>x.FullName);
   ActionButton(p,"Guaranteed Conception",()=>{var b=Require(partner());var why=SocialSystem.WhyNoChildren(hero,b,world.Date);if(why!=null)return why;if(Pregnancy.Involving(world,hero)!=null||Pregnancy.Involving(world,b)!=null)return "A child is already expected.";return Pregnancy.Conceive(world,hero,b)==null?"Unable to conceive.":"Expecting a child.";});
   ActionButton(p,"Birth Next Month",()=>{var state=Require(Pregnancy.Involving(world,hero));state.Conceived=world.Date.AddMonths(1-state.Months);return "Advance one month for birth.";});
   var who=Search(p,"HeirFive","Living descendants…",DynastySystem.Descendants(world,hero).Where(x=>x.Alive&&!x.IsBeast),x=>x.FullName+"   /   "+x.RealmName);
   var rank=EnumField(p,"Child realm",MajorRealm.QiCondensation);
   ActionButton(p,"Set Descendant Realm",()=>{var c=Require(who());SetRealm(c,rank(),1);return c.FullName+" updated.";});
   Note(p,"Edit individual descendants in People / NPCs. Switching control leaves the original character alive.");
   Risk(p,"Play as Descendant",()=>{var c=Require(who());if(!c.Alive||c.AgeYears(world.Date)<18||hero.AvatarControl!=null)return "Choose a living adult and return to your main body.";var msg=DynastySystem.ContinueAs(world,c);close();return msg;});
   p=Page("Rebirth");Header(p,"NEXT LIFE   /   CARRYOVER");
   Note(p,"Select these before death. Use the normal reincarnation screen for origin, items or beast rebirth. Availability depends on your ending. Beast lives cannot use the human editor.");
   Switch(p,"Unlimited Reincarnation Points","Raises the carry budget on eligible endings.");
   Switch(p,"Keep Memories","Transfers Dao insight and memory progress.");Switch(p,"Keep All Techniques","Copies learned techniques on reincarnation.");
   Switch(p,"Keep Roots & Traits","Pass root affinities, traits and battle talent into a new human life.");
   var species=Search(p,"NextLife","Find next beast form…",Beasts.Kinds,x=>x.Name);
   Risk(p,"Reincarnate as Beast Next Life",()=>{hero.ModFive=(hero.ModFive??[]).Where(x=>!x.StartsWith("Beast life / ")).Append("Beast life / "+Require(species()).Name).ToArray();return "Next human rebirth redirected to "+species().Name;});
   ActionButton(p,"Clear Beast Choice",()=>{hero.ModFive=(hero.ModFive??[]).Where(x=>!x.StartsWith("Beast life / ")).ToArray();return "Normal rebirth restored.";});
   Switch(p,"Keep Bloodlines & Physiques","Transfers primary and extra gifts to human successors.");
  }
  void KingdomPage(){
   var p=Page("Kingdoms");Header(p,"SOVEREIGNTY   /   COURT");
   Func<Kingdom> Realm(string label)=>Search(p,label,label+"…",world.Kingdoms,x=>x.Name+"   /   "+x.RulerName);
   var pick=Realm("Kingdom");var other=Realm("Rival");
   Risk(p,"Take Over Kingdom",()=>{var k=Require(pick());if(k.EmpireId!=null)return "Choose an independent kingdom.";k.HouseThrone=false;k.OverlordId=hero.Id;k.Seized=true;return "You now rule "+k.Name;});
   ActionButton(p,"Proclaim Empire",()=>Empires.Proclaim(world,hero));
   Risk(p,"Become Emperor",()=>{
    var seat=Require(pick());var house=world.FactionOf(hero);
    if(house==null||house.LeaderId!=hero.Id)return "Become a sect or clan leader first.";
    if(seat.OverlordId!=hero.Id||seat.EmpireId!=null||world.Empires.Any(x=>x.FactionId==house.Id||x.EmperorId==hero.Id))return "Rule an independent kingdom with a new imperial house first.";
    if(hero.SpiritStones<10000)return "Founding costs 10,000 stones.";
    return (string)typeof(Empires).GetMethod("Found",BindingFlags.Static|BindingFlags.NonPublic).Invoke(null,new object[]{world,hero,house,seat,null});
   });
   var funds=Number(p,"Capital treasury","CapitalFive",100000,0,1000000000);
   var people=Number(p,"Capital population","CitizensFive",100000,1,1000000000);
   ActionButton(p,"Apply Capital Resources",()=>{var l=world.Map.Get(Require(pick()).CapitalId);l.Stones=(long)funds.Value;l.People=(long)people.Value;l.Room=Math.Max(l.Room,l.People);return "Capital resources set.";});
   var tax=Number(p,"Taxes   /   low to high","TaxFive",0,-1,1);
   ActionButton(p,"Set Taxes",()=>{Require(pick()).Tax=(int)tax.Value;return "Taxes set.";});
   ActionButton(p,"Max Stability & Dragon Luck",()=>{var k=Require(pick());k.Stability=k.NationalLuck=100;return "Stability and national luck at 100.";});
   ActionButton(p,"Instant Academy",()=>{Require(pick()).Academy=true;return "Academy established.";});
   var heir=Search(p,"Royal","Find heir…",Folk(),x=>x.FullName);
   ActionButton(p,"Name Royal Heir",()=>Kingdoms.NameHeir(world,hero,Require(pick()),Require(heir())));
   var role=EnumField(p,"Role",default(TownRole));var town=Search(p,"TownFive","Select a town in this kingdom…",world.Map.Locations.Where(x=>x.IsSettlement),x=>x.Name);
   ActionButton(p,"Set Settlement Role",()=>Kingdoms.SetRole(world,hero,Require(pick()),Require(town()).Id,role()));
   ActionButton(p,"Subdue Kingdom",()=>Kingdoms.Subdue(world,hero,Require(pick()),Require(town())));
   Risk(p,"Declare Kingdom War",()=>{var a=Require(pick());var b=Require(other());return a==b?"Choose two different kingdoms.":KingdomWars.DeclareWar(world,hero,a,b);});
   Risk(p,"Force Peace",()=>{var a=Require(pick());var b=Require(other());if(a==b||a.AtWarWith!=b.Id||b.AtWarWith!=a.Id)return "Choose a warring pair.";Kingdoms.MakePeace(world,a,b,"A peace treaty ends the war.");return "Peace restored.";});
   Note(p,"Edit capital stones and population under World Editor. Proclamation, diplomacy and succession use court rules.");
  }
  void Planet(){
   var p=Page("World Editor");Header(p,"REGIONS & RESOURCES");
   var place=Destination(p);var qi=Number(p,"Qi density","DensityFive",2,0.01,100,.01);
   var pop=Number(p,"Population","PopFive",10000,0,1000000000);
   var stones=Number(p,"Local stones","TownFunds",100000,0,1000000000);
   ActionButton(p,"Apply Local Resources",()=>{var l=Require(place());l.QiDensity=qi.Value;l.Stones=(long)stones.Value;if(l.IsSettlement){l.People=(long)pop.Value;l.Room=Math.Max(l.Room,l.People);}return l.Name+" updated.";});
   Risk(p,"Apply Global Qi Density",()=>{foreach(var l in world.Map.Locations)l.QiDensity=qi.Value;return "Global density changed.";});
   Risk(p,"Create Spiritual Vein",()=>{var l=Require(place());if(!l.IsWild||world.Abodes.ContainsKey(l.Id)||l.WorldGate)return "Choose an unoccupied wilderness site.";l.Type=LocationType.SpiritVein;l.QiDensity=qi.Value;return "Vein created.";});
   var kind=EnumField(p,"Mystic site",default(MysticKind));
   ActionButton(p,"Spawn Mystic Site",()=>{var l=Require(place());if(world.MysticSites.Any(s=>s.LocationId==l.Id))return "Already a mystic site.";world.MysticSites.Add(new MysticSite{LocationId=l.Id,MakerId=hero.Id,Kind=kind()});return "Site placed at "+l.Name;});
   ActionButton(p,"Spawn Inheritance",()=>{var l=Require(place());world.Inheritances.Add(new Inheritance{Id=world.Inheritances.Select(i=>i.Id).DefaultIfEmpty().Max()+1,Name="Celestial Legacy",LocationId=l.Id,CreatorId=hero.Id,Created=world.Date,SpiritStones=(long)stones.Value,TrialDifficulty=1});return "Legacy placed at "+l.Name;});
   var rank=EnumField(p,"NPC realm",MajorRealm.QiCondensation);var name=Add(p,new LineEdit{PlaceholderText="Custom given name"});
   ActionButton(p,"Create Custom NPC",()=>{var l=Require(place());var n=CharacterFactory.RollCultivator(world.Rng,world.Date,rank());if(name.Text.Trim().Length>0)n.GivenName=name.Text.Trim();world.Add(n);n.LocationId=l.Id;n.InUpperRealm=l.Upper;return n.FullName+" created. Reopen People to edit.";});
   var yield=Number(p,"Gathered resources ×","RespawnFive",1,1,100);
   ActionButton(p,"Apply Gathering Yield",()=>{var flags=(hero.ModFive??[]).Where(x=>!x.StartsWith("Gather x")).ToList();if(yield.Value>1)flags.Add("Gather x"+(int)yield.Value);hero.ModFive=flags.ToArray();return "Changed materials per find.";});
   var npc=Number(p,"NPC cultivation speed ×","NpcSpeed",1,.1,1000,.1);
   Risk(p,"Set Living NPC Speed",()=>{foreach(var c in world.Living.Where(x=>x!=hero))c.AscensionRate=npc.Value;return "Current NPC rates set.";});
   var season=EnumField(p,"Season",Seasons.Of(world.Date));
   ActionButton(p,"Advance to Season",()=>{var n=Enumerable.Range(1,12).First(x=>Seasons.Of(world.Date.AddMonths(x))==season());close();game.GetType().GetMethod("Time",Flags).Invoke(game,new object[]{n,Activity.Rest,false});return "Advancing time.";},false);
   Note(p,"For Qi era and custom time skips, use World & Time. Player speed is under Cultivation.");
  }
 }
}


