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

  void Six(){Lazy9("Spirit Flames",FireSix);Lazy9("Dao Authority",SeatsSix);Lazy9("Souls",SoulsSix);Lazy9("Formations",ArraysSix);Lazy9("Crossings",TravelSix);Lazy9("Calamities",StormsSix);Lazy9("Storage Rings",RingsSix);Lazy9("Justice",PrisonSix);Lazy9("Economy",MarketSix);DashSix();}
  void Rates(Node p,params string[] keys){
   var entries=keys.ToDictionary(k=>k,k=>Number(p,k+" ×","Rate"+k.Replace(" ",""),Stacks.SixValue(hero,k),.01,100,.01));
   foreach(var spin in entries.Values)Steps10(spin);
   ActionButton(p,"Apply "+keys[0]+" Settings",()=>{var tags=(hero.ModFive??[]).Where(t=>!keys.Any(k=>t.StartsWith(k+" = "))).ToList();foreach(var (k,b) in entries)if(b.Value!=1)tags.Add(k+" = "+(int)Math.Round(b.Value*100));hero.ModFive=tags.ToArray();return "Multipliers updated.";});
  }
  void FireSix(){
   var p=Page("Spirit Flames");var activeLabel=Add(p,Text("","ffda89"));readings.Add(()=>activeLabel.Text="INNER FIRE   /   "+(hero.Flame?.Name??"No active flame"));
   var name=Add(p,new LineEdit{PlaceholderText="Custom flame name",Text=hero.Flame?.Name??""});
   var grade=Number(p,"Grade","FireGrade",hero.Flame?.Grade??7,1,7);var q=Number(p,"Purity (%)","FireQuality",100*(hero.Flame?.Quality??1),1,100);
   var flags=new Dictionary<FlameNature,CheckBox>();var grid=Add(p,new GridContainer{Columns=3});
   foreach(var n in Enum.GetValues<FlameNature>())flags[n]=Check(grid,Words(n),hero.Flame?.Natures.Contains(n)??n==FlameNature.Purifying);
   var row=Row(p);Add(row,Btn("All Flame Natures",()=>{foreach(var b in flags.Values)b.ButtonPressed=true;}));Add(row,Btn("Clear Natures",()=>{foreach(var b in flags.Values)b.ButtonPressed=false;}));
   ActionButton(p,"Create or Update Flame",()=>{
    var active=flags.Where(x=>x.Value.ButtonPressed).Select(x=>x.Key).ToList();if(active.Count==0)return "Select at least one nature.";
    var f=hero.Flame??SpiritFlames.Give(world,hero,(int)grade.Value,active[0]);f.Grade=(int)grade.Value;f.Quality=q.Value/100;f.Natures=active;if(name.Text.Trim().Length>0)f.Name=name.Text.Trim();name.Text=f.Name;return "Active flame   /   "+f.Name+"   •   "+f.Natures.Count+" natures";});
   Header(p,"WILD FLAMES");Note(p,"Refine an unclaimed flame instantly. Devouring merges natures and materials into one active flame without a trial or realm check.");
   var choice=Search(p,"WildFire","Find a wild flame…",world.SpiritFlames.Where(x=>x.SubduedBy==null),x=>x.Name+"   /   G"+x.Grade);
   ActionButton(p,"Spawn Wild Flame",()=>{var f=SpiritFlames.Plant(world,hero,(int)grade.Value);ReloadList("WildFire");return f.Name+" appeared.";});
   ActionButton(p,"Refine or Devour",()=>{
    var x=Require(choice());if(!world.SpiritFlames.Contains(x)||x.SubduedBy!=null)return "Choose a wild flame.";
    if(hero.Flame is not SpiritFlame f)SpiritFlames.Refine(world,hero,x);
    else{f.Natures=f.Natures.Concat(x.Natures).Distinct().ToList();f.Kindling=f.Kindling.Concat(x.Kindling).Append(x.RootId).Distinct().ToList();f.Grade=Math.Max(f.Grade,x.Grade);f.Quality=Math.Min(1,Math.Max(f.Quality,x.Quality)+.05);world.SpiritFlames.Remove(x);}
    ReloadList("WildFire");foreach(var pair in flags)pair.Value.ButtonPressed=hero.Flame.Natures.Contains(pair.Key);grade.Value=hero.Flame.Grade;q.Value=hero.Flame.Quality*100;return "Flame refined.";});
  }
  void SeatsSix(){
   var p=Page("Dao Authority");Header(p,"THE GREAT DAO   /   AUTHORITY");
   Switch(p,"Max Dao Authority","Raises the Dao seat multiplier to at least 1.5.");
   Switch(p,"Unrestricted Dao Seats","Removes the normal Can Hold restrictions. Taking a seat replaces its holder.");
   var keys=DaoSeats.Keys().ToArray();var choice=Pick(p,"Seat",keys.Select(DaoSeats.Name),0);
   var holder=Add(p,Text("","a1cbbd"));void Show(){holder.Text="Holder   /   "+(DaoSeats.Holder(world,keys[choice.Selected])?.FullName??"Vacant")+"     •     Your seats   "+hero.SeatsHeld;}choice.ItemSelected+=_=>Show();Show();
   ActionButton(p,"Perfect All Daos & Fusions",()=>{PerfectSix(hero,Enum.GetValues<DaoPath>());hero.Fusions.UnionWith(DaoFusion.All.Select(x=>x.Id));return "All paths, concepts and fusions perfected.";});
   Risk(p,"Claim Dao Seat",()=>{DaoSeats.Take(world,hero,keys[choice.Selected],"by decree");Show();return "Seat claimed.";});
   Risk(p,"Release Current Holder",()=>{DaoSeats.Release(world,keys[choice.Selected],"by decree");Show();return "Seat released.";});
   Risk(p,"Claim All Dao Seats",()=>{foreach(var k in keys)if(DaoSeats.Holder(world,k)!=hero)DaoSeats.Take(world,hero,k,"by decree");Show();return "All seats claimed.";});
   ActionButton(p,"Open All Secret Realm Seals",()=>{foreach(var l in world.Map.Locations.Where(x=>x.Type==LocationType.SecretRealm))l.OpenUntil=world.Date.AddYears(100);return "Realm seals opened for 100 years.";});
  }
  void SoulsSix(){
   var p=Page("Souls");Header(p,"SOUL ARTS   /   POSSESSION");
   Switch(p,"Guaranteed Possession","Win eligible living and deceased possession rolls.");Switch(p,"No Soul Search Backlash","Removes the normal backlash roll.");
   Switch(p,"Soul Ward","Prevents targeted soul destruction. Use player immortality for physical death.");
   ActionButton(p,"Enable Soul Immortality",()=>{hero.AscensionImmortal=hero.Body.AscensionShield=true;hero.ModFive=(hero.ModFive??[]).Append("Soul Ward").Distinct().ToArray();return "Death, damage and targeted soul destruction protected.";});
   var person=Search(p,"LivingHost","Living human…",Folk().Where(x=>x.ProjectionOf==null&&!x.IsGhost&&!x.IsArtifactSpirit),Who);
   ActionButton(p,"Soul Search",()=>SoulSearch.Perform(world,hero,Require(person())));
   Risk(p,"Possess Selected NPC",()=>{var host=Require(person());var why=Possession.CannotSeizeLiving(world,hero,host);if(why!=null)return why;var msg=Possession.SeizeLiving(world,hero,host,Stacks.Has(hero,"Guaranteed Possession")?true:null);close();return msg;});
   Risk(p,"Play as Selected NPC",()=>{var c=Require(person());if(!c.Alive||c.AgeYears(world.Date)<18||hero.AvatarControl!=null||c.HeldIn!=null||c.InnerWorldOf!=null||c.Visitor)return "Select an independent adult and return to your main body.";var msg=DynastySystem.ContinueAs(world,c);close();return msg;});
   Header(p,"SOUL REFUGE");Note(p,"Use a separate save. Choose an eligible deceased soul and a living host above or a suitable item below.");
   var dead=Search(p,"SoulSix","Find a deceased soul…",world.Characters.Values.Where(x=>!x.Alive&&x.DeathDate!=null&&!x.Departed&&SoulCatching.Catchable(x)&&(x.SoulHeldBy==null||x.SoulHeldBy==hero.Id)),Who);
   ActionButton(p,"Capture Soul",()=>{var d=Require(dead());if(d.Alive||!SoulCatching.Catchable(d))return "Soul unavailable.";d.SoulHeldBy=hero.Id;return d.FullName+" held.";});
   ActionButton(p,"Rebuild Body",()=>SoulCatching.Rebuild(world,hero,Require(dead())));
   Risk(p,"Guide into Host",()=>{var d=Require(dead());var h=Require(person());if(!SavingSouls.Hosts(world,hero,d).Contains(h))return "Select an eligible host.";return SavingSouls.GuideIntoBody(world,hero,d,h,true);});
   foreach(var way in new[]{SoulRefuge.Puppet,SoulRefuge.Vessel}){
    var item=Search(p,"Refuge"+way,"Choose "+way+"…",SavingSouls.Items(hero,way),x=>x.Name);
    Risk(p,"Transfer to "+way,()=>SavingSouls.Bind(world,hero,Require(dead()),way,Require(item())));
   }
   Risk(p,"Kill Living Target & Destroy Soul",()=>Possession.DestroySoul(world,hero,Require(person()),false));
  }
  void ArraysSix(){
   var p=Page("Formations");Header(p,"ABSOLUTE FORMATIONS");var l=Destination(p);var kind=EnumField(p,"Kind",AbsoluteKind.StilledYears);
   var grade=Number(p,"Grade","ArrayGrade",7,1,7);var strength=Number(p,"Craft multiplier","ArrayCraft",1,.1,100,.1);
   Switch(p,"Unlimited Formations","Raises the normal capacity to 9,999.");Switch(p,"Protect Formations","Blocks removal of your formations until switched off.");
   ActionButton(p,"Place or Update Formation",()=>{
    var loc=Require(l());var a=AbsoluteFormations.Standing(world,loc.Id,kind());
    if(a!=null&&a.OwnerId!=hero.Id)return "Another cultivator owns this formation.";
    if(a==null)typeof(AbsoluteFormations).GetMethod("Add",BindingFlags.NonPublic|BindingFlags.Static).Invoke(null,new object[]{world,hero,kind(),(int)grade.Value,loc,strength.Value});
    else{a.Grade=(int)grade.Value;a.Craft=strength.Value;typeof(AbsoluteFormations).GetMethod("Changed",BindingFlags.NonPublic|BindingFlags.Static).Invoke(null,new object[]{world});}
    return "Formation raised at "+loc.Name;});
   ActionButton(p,"Remove Formation",()=>{var a=AbsoluteFormations.Standing(world,Require(l()).Id,kind());if(a==null||hero.Id!=a.OwnerId)return "No matching formation.";if(Stacks.Has(hero,"Protect Formations"))return "Disable protection first.";typeof(AbsoluteFormations).GetMethod("Remove",BindingFlags.Static|BindingFlags.NonPublic).Invoke(null,new object[]{world,a});return "Formation removed.";});
   Rates(p,"Formation time","Formation Qi");Note(p,"Time affects your cultivation. Qi affects everyone at your location. Placement here costs no disks or time.");
  }
  void TravelSix(){
   var p=Page("Crossings");Header(p,"ASCEND TOGETHER");Switch(p,"Unlimited Ascension Companions","Raises the companion limit to 9,999.");Switch(p,"Free Companion Ascension","Waives costs on the journey up.");
   var pick=Search(p,"CarrySix","Eligible companions…",AscendTogether.Candidates(world,hero),x=>x.FullName+"   /   "+x.RealmName);
   ActionButton(p,"Toggle Companion",()=>AscendTogether.Choose(world,hero,Require(pick())));
   foreach(var key in new[]{"Family","Disciples","Beasts","Everyone"})ActionButton(p,"Include "+key,()=>{
    foreach(var x in AscendTogether.Candidates(world,hero).ToArray())if(!hero.CarriedIds.Contains(x.Id)&&(key switch{"Beasts"=>x.IsBeast,"Disciples"=>hero.DiscipleIds.Contains(x.Id),"Family"=>hero.ChildIds.Contains(x.Id)||hero.IsDaoCompanion(x.Id),_=>true}))AscendTogether.Choose(world,hero,x);
    return hero.CarriedIds.Count+" selected. Cost "+AscendTogether.Total(world,hero);});
   Header(p,"GATES & SECRET REALMS");
   ActionButton(p,"Discover World Gates",()=>{WorldTravel.EnsureGates(world);hero.KnownGates.UnionWith(world.Map.Locations.Where(x=>x.WorldGate).Select(x=>x.Id));ReloadList("GateSix");return "Gates discovered.";});
   var gate=Search(p,"GateSix","Choose a world gate…",world.Map.Locations.Where(x=>x.WorldGate),x=>x.Name);
   ActionButton(p,"Open World Travel",()=>{
    var why=WorldTravel.CannotCross(world,hero);if(why!=null)return why;
    var tab=((System.Collections.IEnumerable)game.GetType().GetField("tabs",Flags).GetValue(game)).Cast<object>().First(t=>t.GetType().Name=="LocationTab");
    close();tab.GetType().GetMethod("CrossChooser",Flags).Invoke(tab,null);return "Select destination.";},false);
   ActionButton(p,"Travel to Gate",()=>{Go(Require(gate()).Id);return "Arrived. Use normal world transfer to cross saves.";});
   var realm=Search(p,"RealmSix","Secret realms…",world.Map.Locations.Where(x=>x.Type==LocationType.SecretRealm),x=>x.Name);
   ActionButton(p,"Enter Secret Realm",()=>{var l=Require(realm());if(SecretRealms.Inside(world,hero))return "Exit your current realm first.";Go(l.Id);l.OpenUntil=world.Date.AddYears(1);hero.LocationId=SecretRealms.Chambers(world,l).First().Id;Companions.Follow(world,hero);SecretRealms.Arrive(world,hero);return "Entered "+l.Name;});
   ActionButton(p,"Free Exit",()=>{if(!SecretRealms.Inside(world,hero))return "Outside a secret realm.";var l=SecretRealms.Entrance(world,world.LocationOf(hero));hero.LocationId=l.Id;Companions.Follow(world,hero);return "Returned to "+l.Name;});
   Rates(p,"Secret time");
  }
  void StormsSix(){
   var p=Page("Calamities");Header(p,"WORLD THREATS");Switch(p,"Disable New Calamities","Blocks new calamities, including manual spawning.");Switch(p,"Disaster Protection","Prevents normal plague infections. Combat damage still applies.");
   var kind=EnumField(p,"Calamity",CalamityKind.BeastKing);var tier=EnumField(p,"Difficulty",CalamityTier.Minor);
   var pick=Search(p,"StormSix","Active threats…",world.Upheavals.Where(x=>x.Active),x=>x.Title+"   /   "+Words(x.Tier));
   Risk(p,"Start Calamity",()=>{var u=Calamities.Begin(world,tier(),kind());ReloadList("StormSix");return u?.Title??"No suitable target or calamities disabled.";});
   ActionButton(p,"Set Threat Difficulty",()=>{Require(pick()).Tier=tier();ReloadList("StormSix");return "Difficulty updated.";});
   ActionButton(p,"End Selected Threat",()=>{var u=Require(pick());if(u.Active)Calamities.End(world,u,hero,"by decree");ReloadList("StormSix");return "Threat ended.";});
   Risk(p,"End All Threats",()=>{foreach(var u in Calamities.Active(world).ToArray())Calamities.End(world,u,hero,"by decree");ReloadList("StormSix");return "Calamities ended.";});
  }
 }
}
