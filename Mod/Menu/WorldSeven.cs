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

  static object Native7(Type t,string method,params object[] args)=>t.GetMethods(BindingFlags.Static|BindingFlags.NonPublic).Single(x=>x.Name==method&&x.GetParameters().Length==args.Length).Invoke(null,args);
  void Forms7(){
   var p=Page("Other Lives");Header(p,"SOUL JOURNEYS    /    EXPERIMENTAL");
   Note(p,"A new body is a separate character. Your previous character remains in the world and can die. Return requires a living original. Save in a separate slot first.");
   var species=Search(p,"Form7","Choose beast species…",Beasts.Kinds,k=>k.Name);
   var vessel=Pick(p,"Vessel",new[]{"Sword","Chest armor"},0);
   foreach(string kind in new[]{"Ghost","Jiangshi","Spirit Beast","Artifact Spirit"})Risk(p,"Play as "+kind,()=>{
    if(hero.AvatarControl!=null||hero.HeldIn!=null||hero.InnerWorldOf!=null||world.PendingEvent!=null)return "Leave captivity or resolve pending events first.";
    var n=CharacterFactory.RollCultivator(world.Rng,world.Date,MajorRealm.QiCondensation);
    if(kind=="Ghost"){var msg=Ghosts.BeginLife(world,n,false);if(world.Player!=n)return msg;}
    if(kind=="Jiangshi"){
     foreach(var path in new[]{CultivationPath.Body,CultivationPath.Soul})
      if(n.StateOf(path)==null)n.ExtraPaths.Add(new PathProgress{Path=path,State=new CultivationState{Realm=MajorRealm.QiCondensation,Stage=1}});
     world.Add(n);n.LocationId=hero.LocationId;n.InUpperRealm=hero.InUpperRealm;Native7(typeof(Jiangshi),"Make",world,n,world.Rng);DynastySystem.ContinueAs(world,n);}
    if(kind=="Spirit Beast"){var pair=BeastPlay.Create(world.Rng,world.Date,Require(species()));n=pair.Beast;BeastPlay.Place(world,n,pair.Attack,false);}
    if(kind=="Artifact Spirit"){bool sword=vessel.Selected==0;Vessels.Begin(world,n,sword?ItemKind.Weapon:ItemKind.Armor,false,false,Element.Fire,sword?TechniqueForm.Sword:null,sword?null:GearSlot.Chest);}
    if(world.Player!=n)return "Body transition unavailable.";
    n.Deeds["menu_return"]=hero.Id;close();return "New vessel entered.";});
   Switch(p,"Infinite Ghost Qi","Restores ghost Qi every month. Use Infinite Qi for combat.");
   var hosts=Search(p,"GhostHost","Choose a living host…",Folk().Where(x=>!x.IsGhost&&!x.IsArtifactSpirit),Who);
   Risk(p,"Possess Host as Ghost",()=>{if(!hero.IsGhost)return "Become a ghost first.";var host=Require(hosts());var why=Ghosts.CannotPossess(world,hero,host);if(why!=null)return why;var msg=Ghosts.Possess(world,hero,host,true);close();return msg;});
   ActionButton(p,"Reconstruct Current Body",()=>{if(hero.IsGhost)return Ghosts.Reform(world,hero);if(hero.IsArtifactSpirit)return Vessels.Manifest(world,hero);Heal(hero);return "Body restored.";});
   if(hero.Deeds.TryGetValue("menu_return",out var prior108)&&world.Find(prior108) is Character {Alive:true})Risk(p,"Return to Previous Life",()=>{if(!hero.Deeds.TryGetValue("menu_return",out int id)||world.Find(id) is not Character old||!old.Alive)return "Previous character unavailable.";world.PlayerId=id;world.PendingEvent=null;close();return "Control restored.";});
  }
  void Sky7(){
   var p=Page("Heaven & Abyss");Header(p,"DEMON THRONE    /    "+(DemonThrone.Holder(world)?.FullName??"Vacant"));
   Risk(p,"Claim Demon Throne",()=>{if(DemonThrone.Holds(world,hero))return "You already rule.";Native7(typeof(DemonThrone),"Seat",world,hero);return "The throne is yours.";});
   var row=Row(p);foreach(bool shut in new[]{true,false})ActionButton(row,shut?"Close Rifts":"Open Rifts",()=>{world.RiftsShut=shut;return shut?"Rift spawning closed.":"Rift spawning enabled.";});
   var targets=Search(p,"Raids7","Towns near open rifts…",DemonThrone.RaidTargets(world),x=>x.Name);
   Risk(p,"Launch Demonic Raid",()=>{var l=Require(targets());hero.Deeds.Remove("demon_raid");return DemonThrone.Raid(world,hero,l);});
   ActionButton(p,"Collect Tribute",()=>DemonThrone.TakeTribute(world,hero));
   ActionButton(p,"Grant Abyss Tribute",()=>{if(!DemonThrone.Holds(world,hero))return "Claim the throne first.";hero.SpiritStones+=100000;return Give(HeavenTreasures.Roll(world.Rng)).Name+" and 100,000 stones granted.";});
   Header(p,"HEAVENLY BARGAINS");
   Switch(p,"No Heavenly Jealousy","Suppress jealousy and clear existing levels monthly.");
   Switch(p,"Block Heavenly Calamities","Prevents new sky calamities across the world.");
   Switch(p,"No Deal Penalties","Marks current deals kept and clears scorn each month.");
   ActionButton(p,"Restore Heavenly Favour",()=>{hero.Jealousy=hero.JealousyStirred=hero.ScornedUntilYear=0;hero.HeavensScorned=false;hero.HeavensMerit=999999;return "Favour restored.";});
   var deal=Search(p,"Deal7","Current offers…",HeavenlyDeals.Offers(world,hero),x=>x.Words);var boon=EnumField(p,"Boon",DealBoon.Cultivation);
   ActionButton(p,"Accept Deal",()=>HeavenlyDeals.Strike(world,hero,Require(deal()),boon()));
   ActionButton(p,"Complete Deal",()=>{var d=Require(hero.HeavenDeal);d.Done=d.Need;d.Kept=true;return "Terms fulfilled.";});
  }
  void Upper7(){
   var p=Page("Immortal Sects");Header(p,"UPPER REALM    /    "+world.ImmortalSects.Count+" HOUSES");
   Note(p,"Generate the Upper Realm under Teleport first. Enlistment changes your house. Use only on a separate save.");
   var pick=Search(p,"Upper7","Immortal houses…",world.ImmortalSects,x=>x.Name+"   /   "+x.Creed);
   ImmortalSect Sect()=>Require(pick());
   Risk(p,"Enlist in Immortal Sect",()=>{var s=Sect();if(!hero.InUpperRealm)return "Travel to the Upper Realm first.";var old=ImmortalSects.Of(world,hero);if(old!=null&&old!=s)Native7(typeof(ImmortalSects),"Release",world,old,hero);ImmortalSects.Enlist(world,s,hero);return "Enlisted in "+s.Name;});
   Risk(p,"Leave without Penalty",()=>{var s=Require(ImmortalSects.Of(world,hero));Native7(typeof(ImmortalSects),"Release",world,s,hero);return "Left "+s.Name;});
   ActionButton(p,"Max Rank & Merit",()=>{var s=Sect();s.Merit[hero.Id]=s.Earned[hero.Id]=999999;if(s.MemberIds.Contains(hero.Id)&&hero.Rank!=FactionRank.Leader)hero.Rank=FactionRank.Elder;return ImmortalSects.RankName(s,hero);});
   ActionButton(p,"Learn All Immortal Arts",()=>{foreach(var id in world.ImmortalSects.SelectMany(s=>s.TechniqueIds).Distinct())if(world.Techniques.TryGetValue(id,out var t)&&hero.Knows(id)==null)FactionSystem.Learn(hero,t,false,100);return "Available immortal arts learned.";});
   ActionButton(p,"Travel to Immortal Gate",()=>{Go(Sect().LocationId);return Sect().Name;});
   ActionButton(p,"Refresh Immortal Stock",()=>{ImmortalSects.Stock(world,world.Rng,Sect());return Sect().TechniqueIds.Count+" arts in stock.";});
   Risk(p,"Take Immortal Leadership",()=>{var s=Sect();if(!s.MemberIds.Contains(hero.Id))return "Enlist first.";s.LeaderId=hero.Id;if(ImmortalSects.House(world,s) is Faction h){if(world.Find(h.LeaderId) is Character former)former.Rank=FactionRank.Elder;h.LeaderId=hero.Id;hero.Rank=FactionRank.Leader;}return "Leadership transferred.";});
   ActionButton(p,"Complete Current Commissions",()=>{
    var s=Sect();var board=(ImmortalSects.Commission[])typeof(ImmortalSects).GetField("Board",BindingFlags.NonPublic|BindingFlags.Static).GetValue(null);int done=0;
    foreach(var a in world.Storylines.Where(x=>!x.Done&&x.ImmortalSectId==s.Id&&ImmortalSects.IsCommission(x.Kind))){var job=board.First(x=>x.Kind==a.Kind);a.Done=true;hero.SpiritStones+=job.Stones;s.Merit[hero.Id]=s.Merit.GetValueOrDefault(hero.Id)+job.Merit;s.Earned[hero.Id]=s.Earned.GetValueOrDefault(hero.Id)+job.Merit;done++;}return done+" commissions completed.";});
  }
  void Empire7(){
   var p=Page("Sect Empire");House104(p);Header(p,"HOUSE MANAGEMENT");
   var title=Add(p,new LineEdit{PlaceholderText="Sect or peak name",MaxLength=60});
   Faction House()=>Require(world.FactionOf(hero));
   Risk(p,"Create Custom Sect",()=>{var l=world.LocationOf(hero);if(l.OwnerFactionId!=null||hero.FactionId!=null||hero.InUpperRealm||l.InSecretRealm)return "Leave your house and select unclaimed lower land first.";var f=FactionSystem.Found(world,world.Rng,hero,FactionType.Sect,l,title.Text.Trim().Length>0?title.Text.Trim():null);return f.Name+" founded.";});
   ActionButton(p,"Rename My Sect",()=>{if(title.Text.Trim()=="")return "Enter a name.";House().Name=title.Text.Trim();return House().Name;});
   Switch(p,"Protect My Sect","Prevent ordinary destruction of your current faction.");
   var peak=EnumField(p,"Peak kind",default(PeakKind));
   ActionButton(p,"Toggle Unlimited Peaks",()=>{var f=House();f.ModPeaks=!f.ModPeaks;return "Peak capacity "+Peaks.MaxPeaks(f);});
   ActionButton(p,"Create Sect Peak",()=>{var f=House();Peaks.Ensure(world,f);if(f.Peaks.Count>=Peaks.MaxPeaks(f))return "Raise the peak limit first.";f.Peaks.Add(new Peak{Name=title.Text.Trim().Length>0?title.Text.Trim():"Jade Peak",Kind=peak(),Level=5,FounderId=hero.Id,Craft=Profession.Alchemy});return "Peak created.";});
   ActionButton(p,"Max Sect Facilities",()=>{var f=House();foreach(var key in Enum.GetValues<SectBuilding>())f.Buildings[key]=5;foreach(var x in f.Peaks)x.Level=5;return "Facilities upgraded.";});
   var place=Destination(p);
   Risk(p,"Claim Territory",()=>{var l=Require(place());var f=House();if(l.Upper!=f.Above||l.InSecretRealm||world.Factions.Values.Any(x=>x.Active&&x.HomeLocationId==l.Id))return "Choose non-capital land on your plane.";l.OwnerFactionId=f.Id;return l.Name+" claimed.";});
   var target=Search(p,"House7","Other sects…",Houses().Where(x=>x.Id!=hero.FactionId),x=>x.Name);
   var rank=EnumField(p,"Member rank",FactionRank.Elder);
   Risk(p,"Promote Members & Max Loyalty",()=>{var f=House();if(rank() is FactionRank.Leader or FactionRank.None)return "Choose a non-leader rank.";int n=0;foreach(var x in Folk().Where(x=>x.FactionId==f.Id&&x.Id!=f.LeaderId)){x.Rank=rank();SocialSystem.ChangeOpinion(x,hero,200);n++;}return n+" members promoted.";});
   Risk(p,"Recruit Rival Members",()=>{var f=House();var rival=Require(target());var recruits=Folk().Where(c=>c.FactionId==rival.Id&&c.Id!=rival.LeaderId&&c.InUpperRealm==hero.InUpperRealm).ToArray();foreach(var x in recruits)FactionSystem.Join(world,x,f,true);return recruits.Length+" members recruited. Leaders remain.";});
   var aim=EnumField(p,"League objective",default(LeagueAim));
   ActionButton(p,"Form League",()=>Leagues.Found(world,hero,Require(target()),aim()));
   foreach(var win in new[]{false,true})Risk(p,win?"Force War Victory":"Force Friendship",()=>{var f=House();var r=Require(target());if(r==f)return "Choose a different house.";if(win&&!r.AtWarWith.Contains(f.Id))return "Choose a wartime rival.";
    f.AtWarWith.Remove(r.Id);r.AtWarWith.Remove(f.Id);WarAimRules.Clear(f,r);WarAimRules.Clear(r,f);
    if(win){r.OverlordId=f.Id;f.Prestige+=100;}else f.Relations[r.Id]=r.Relations[f.Id]=100;return win?"Rival subdued.":"Peace and maximum relations.";});
   var beast=Search(p,"Guard7","Bonded beasts…",world.Living.Where(x=>x.OwnerId==hero.Id&&x.IsBeast),Who);
   var puppet=Search(p,"GuardP7","Puppets…",hero.Inventory.Where(x=>x.Kind==ItemKind.Puppet),x=>x.Name);
   ActionButton(p,"Assign Beast Guardian",()=>SectGuardians.Leave(world,hero,Require(beast())));
   ActionButton(p,"Assign Puppet Guardian",()=>SectGuardians.PostPuppet(world,hero,Require(puppet())));
  }
  void Styles7(){
   var p=Page("Martial Arts");Header(p,"MARTIAL LINEAGE");Switch(p,"All Martial Stances","Unlock all combat stances.");
   var name=Add(p,new LineEdit{PlaceholderText="Name your martial style",MaxLength=60});
   MartialStyle Style()=>Require(MartialStyles.Get(world,hero.MartialStyleId));
   ActionButton(p,"Found Martial Style",()=>{
    if(hero.MartialStyleId!=0)return "You already have a style.";
    var title=string.IsNullOrWhiteSpace(name.Text)?"Jade Mountain":name.Text.Trim();var t=TechniqueForge.Create(world,world.Rng,TechniqueKind.Method,Element.Neutral,TechniqueForm.MartialManual,TechniqueTrait.None,5,1,hero.Id,title,null);
    var style=new MartialStyle{Id=world.MartialStyles.Select(x=>x.Id).DefaultIfEmpty().Max()+1,Name=title,FounderId=hero.Id,KeeperId=hero.Id,FounderName=hero.FullName,ManualTechniqueId=t.Id,FoundedYear=world.Date.Year,ArtIds=MartialStyles.MartialArts(world,hero).Take(3).Select(x=>x.Id).ToList()};
    world.MartialStyles.Add(style);hero.MartialStyleId=style.Id;FactionSystem.Learn(hero,t,false,100);return title+" founded.";});
   var students=Number(p,"Students","Students7",100,0,100000);var fame=Number(p,"Keeper fame","Fame7",9999,0,999999);
   ActionButton(p,"Open or Update Martial Hall",()=>{var s=Style();if(name.Text.Trim().Length>0)s.Name=name.Text.Trim();s.HallLocationId=hero.LocationId;s.Students=(int)students.Value;hero.Fame=(int)fame.Value;return s.Name+" hall updated.";});
   var student=Search(p,"Student7","Living student…",Folk(),Who);
   string Learn(Character c){var s=Style();foreach(var id in s.ArtIds.Append(s.ManualTechniqueId)){if(world.Techniques.TryGetValue(id,out var t)){if(c.Knows(id)==null)FactionSystem.Learn(c,t,false,100);if(c.Knows(id) is KnownTechnique a)a.Mastery=100;}}c.MartialStyleId=s.Id;return c.FullName+" mastered "+s.Name;}
   ActionButton(p,"Master School Arts",()=>Learn(hero));ActionButton(p,"Teach Student Instantly",()=>Learn(Require(student())));
  }
 }
}
