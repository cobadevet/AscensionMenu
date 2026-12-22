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

  static T Copy7<T>(T obj)=>JsonSerializer.Deserialize<T>(JsonSerializer.Serialize(obj,json),json);
  static string[] build7=>fields.Concat("CoreAim CoreAimFusion CoreQuality GoldenCore CoreFusion Fusions ForgedDao DomainDao BonusLifespan".Split(' ')).Distinct().ToArray();
  string Pack7(Character c)=>JsonSerializer.Serialize(build7.ToDictionary(n=>n,n=>typeof(Character).GetProperty(n).GetValue(c)),json);
  void Read7(Character c,string data){
   var dict=JsonSerializer.Deserialize<Dictionary<string,JsonElement>>(data);
   var values=build7.Where(dict.ContainsKey).Select(n=>typeof(Character).GetProperty(n)).ToDictionary(x=>x,x=>dict[x.Name].Deserialize(x.PropertyType,json));
   var state=(CultivationState)values[typeof(Character).GetProperty("Cultivation")];
   if(state==null||!Enum.IsDefined(state.Realm)||state.Stage<1||state.Stage>state.Info.Stages||!GameData.Physiques.Any(x=>x.Id==(string)values[typeof(Character).GetProperty("PhysiqueId")]))throw new InvalidOperationException("Incompatible build.");
   foreach(var pair in values)pair.Key.SetValue(c,pair.Value);
   c.Attributes.AscensionBonus=null;Stacks.Recompute(c);
  }
  void Creator7(){
   var p=Page("NPC Studio");Header(p,"NEW CHARACTER    /    TEMPLATE");
   var src=Search(p,"Clone7","Choose NPC to copy…",Folk().Where(x=>!x.IsGhost&&!x.IsArtifactSpirit),Who);
   var copies=Number(p,"Number of copies","Copies7",1,1,25);var slot=Pick(p,"Template",Enumerable.Range(1,5).Select(x=>"Slot "+x),0);
   string Path7()=>Path.Combine(Directory.CreateDirectory(Path.Combine(Storage,"NPC")).FullName,world.Seed+"-"+slot.Selected+".json");
   var given=InputLine(p,"Given name","");var surname=InputLine(p,"Surname","");
   var age=Number(p,"Age","NpcAge7",25,18,99999);var sex=EnumField(p,"Gender",hero.Sex);
   var races=Enum.GetValues<Race>().Where(x=>!x.ToString().StartsWith("Made")).ToArray();var race=Pick(p,"Race",races.Select(x=>Words(x)),0);
   var realm=EnumField(p,"Realm",MajorRealm.QiCondensation);var talent=Pick(p,"Talent",BattleTalents.Names,0);
   var pathRow=Row(p);var paths=new[]{CultivationPath.Qi,CultivationPath.Body,CultivationPath.Soul}.ToDictionary(x=>x,x=>Check(pathRow,Words(x),x==CultivationPath.Qi));
   var role=Pick(p,"Relationship",new[]{"Neutral","Friend","Enemy","Disciple"},0);
   var house=Search(p,"NpcHouse7","Select sect…",Houses(),x=>x.Name);var enroll=Check(p,"Enroll in selected sect",false);
   var rank=EnumField(p,"Rank",FactionRank.InnerDisciple);
   var kit=Search(p,"NpcKit7","Inventory item…",Catalog(),x=>x.Title);
   var quantity=Number(p,"Item count","Kit7",0,0,99);var gear=Number(p,"Sword and armor grade","Gear7",0,0,7);
   var art=Search(p,"NpcArt7","Find technique…",world.Techniques.Values,x=>x.Name);var teach=Check(p,"Teach selected technique",false);
   var flame=EnumField(p,"Flame nature",FlameNature.Purifying);var fire=Check(p,"Grant perfect spirit flame",false);
   var dao=EnumField(p,"Perfect Dao",DaoPath.Sword);var master=Check(p,"Perfect selected Dao",false);
   var traits=new GridContainer{Columns=3};var ts=Enum.GetValues<Trait>().ToDictionary(t=>t,t=>Check(traits,Words(t),false));
   var gifts=GameData.Physiques.Where(x=>x.Id!="ordinary"&&(!SecretBodies.IsSecret(x.Id)||SecretBodies.Of(x.Id)!=null)).ToArray();
   var lines=new GridContainer{Columns=2};var ls=Bloodlines.All.ToDictionary(x=>x.Species,x=>Check(lines,x.Name,false));
   var bodies=new GridContainer{Columns=2};var bs=gifts.ToDictionary(x=>x.Id,x=>Check(bodies,x.Name,false));
   var stats=new VBoxContainer();var entries=Attr.Names.ToDictionary(n=>n,n=>Number(stats,n,"Npc7"+n,75,1,999999));
   var roots=elements.ToDictionary(el=>el,el=>Number(stats,Words(el),"Npc7"+el,el==elements.First()?100:0,0,100));
   Character Create(string mode){
    Character source=mode switch{"Clone Player"=>hero,"Clone Selected NPC"=>Require(src()),_=>null};
    var n=CharacterFactory.RollCultivator(world.Rng,world.Date,source?.Realm??realm());
    if(source!=null){
     Read7(n,Pack7(source));n.GivenName=source.GivenName;n.Surname=source.Surname;n.Race=source.Race;n.Sex=source.Sex;n.Techniques=Copy7(source.Techniques);n.MethodId=source.MethodId;n.ExtraMethodIds=Copy7(source.ExtraMethodIds);n.Flame=Copy7(source.Flame);
     foreach(var it in source.Inventory.Where(i=>i.Equippable&&i.NatalBond<=0&&i.SpiritId==null&&i.Sealed==null&&i.Egg==null&&i.Souls?.Count is null or 0&&i.TotemSoul==null&&i.BoundSouls==0).Take(30)){
      var a=Inventory.Add(world,n.Inventory,CopyItem(it));if(source.WeaponId==it.Id)n.WeaponId=a.Id;if(source.ArmorId==it.Id)n.ArmorId=a.Id;
     }
    }else if(mode=="Spawn Template"){
     var d=JsonSerializer.Deserialize<Dictionary<string,string>>(File.ReadAllText(Path7()));Read7(n,d["build"]);n.GivenName=d["given"];n.Surname=d["surname"];n.Race=Enum.Parse<Race>(d["race"]);n.Sex=Enum.Parse<Sex>(d["sex"]);
    }else{
     n.Sex=sex();n.Race=races[race.Selected];n.BattleTalent=talent.Selected;n.Root.Affinities=roots.Where(x=>x.Value.Value>0).Select(x=>new RootAffinity{Element=x.Key,Purity=(int)x.Value.Value}).ToList();
     var selected=paths.Where(x=>x.Value.ButtonPressed).Select(x=>x.Key).ToList();
     if(selected.Count==0||selected.Contains(CultivationPath.Qi)&&n.Root.Affinities.Count==0)throw new InvalidOperationException("Choose a path and roots for Qi.");
     n.Path=selected.First();n.ExtraPaths=selected.Skip(1).Select(x=>new PathProgress{Path=x,State=new CultivationState{Realm=realm(),Stage=1}}).ToList();
     n.Traits=ts.Where(x=>x.Value.ButtonPressed).Select(x=>x.Key).ToList();if(n.Traits.Any(t=>n.Traits.Any(x=>CharacterFactory.Opposed(t,x))))throw new InvalidOperationException("Opposing traits selected.");
     var blood=ls.Where(x=>x.Value.ButtonPressed).Select(x=>x.Key).ToArray();var phys=bs.Where(x=>x.Value.ButtonPressed).Select(x=>x.Key).ToArray();
     n.Bloodline=blood.FirstOrDefault();n.BloodlinePurity=blood.Length==0?0:100;n.PhysiqueId=phys.FirstOrDefault()??"ordinary";n.AscensionBodies=phys.Skip(1).ToArray();n.AscensionLines=blood.Skip(1).ToArray();
     n.Attributes=new Attr();foreach(var x in entries)typeof(Attr).GetProperty(x.Key).SetValue(n.Attributes,(int)x.Value.Value);Recompute(n);
    }
    if(!string.IsNullOrWhiteSpace(given.Text))n.GivenName=given.Text.Trim();if(!string.IsNullOrWhiteSpace(surname.Text))n.Surname=surname.Text.Trim();
    n.BirthDate=world.Date.AddYears(-(int)age.Value);n.BonusLifespan+=Math.Max(0,(int)age.Value+1-n.Lifespan);n.LocationId=hero.LocationId;n.InUpperRealm=hero.InUpperRealm;
    return n;
   }
   void Equip(Character n){
    if(fire.ButtonPressed){var f=SpiritFlames.Give(world,n,7,flame());f.Quality=1;}
    if(master.ButtonPressed)PerfectSix(n,new[]{dao()});
    if(teach.ButtonPressed)FactionSystem.Learn(n,Require(art()),false,100);
    for(int i=0;i<quantity.Value;i++)Inventory.Add(world,n.Inventory,Require(kit()).Make(1));
    if(gear.Value>0)foreach(bool weapon in new[]{true,false}){
     var item=new Item{Name=weapon?"Moon Sword":"Moon Armor",Grade=(int)gear.Value,Quality=1,Kind=weapon?ItemKind.Weapon:ItemKind.Armor,WeaponForm=weapon?TechniqueForm.Sword:null,Slot=weapon?null:GearSlot.Chest,Effects=new(){new Effect{Type=weapon?EffectType.Damage:EffectType.Defense,Magnitude=gear.Value*20}}};
     Inventory.Add(world,n.Inventory,item);if(weapon)n.WeaponId=item.Id;else n.ArmorId=item.Id;}
    if(enroll.ButtonPressed){FactionSystem.Join(world,n,Require(house()),true);n.Rank=rank();}
    if(role.Selected!=0){foreach(var r in new[]{n.RelationTo(hero.Id),hero.RelationTo(n.Id)})r.Flags|=role.Selected==2?RelationFlags.Enemy:RelationFlags.Friend;
     SocialSystem.ChangeOpinion(n,hero,role.Selected==2?-100:100);if(role.Selected==3){hero.DiscipleIds.Add(n.Id);n.MasterId=hero.Id;}}
   }
   Note(p,"Clones copy builds, arts and unlinked equipment with fresh identities. Name overrides, age and kit apply to all modes. Templates store the custom character base and gifts in this world.");
   ActionButton(p,"Save NPC Template",()=>{var n=Create("New");File.WriteAllText(Path7(),JsonSerializer.Serialize(new Dictionary<string,string>{{"build",Pack7(n)},{"given",n.GivenName},{"surname",n.Surname},{"race",n.Race.ToString()},{"sex",n.Sex.ToString()}}));return "Template saved.";},false);
   foreach(var mode in new[]{"Spawn Custom NPC","Clone Player","Clone Selected NPC","Spawn Template"})ActionButton(p,mode,()=>{
    if(mode=="Spawn Template"&&!File.Exists(Path7()))return "Empty template.";
    if(enroll.ButtonPressed&&(house()==null||rank() is FactionRank.Leader or FactionRank.None))return "Choose a sect and a non-leader rank.";
    if(teach.ButtonPressed&&art()==null||quantity.Value>0&&kit()==null)return "Choose a matching item or technique.";
    for(int i=0;i<(int)copies.Value;i++){var n=Create(mode);world.Add(n);Equip(n);}return copies.Value+" characters created. Reopen to update lists.";});
   foreach(var (label,node) in new (string,Node)[]{("ATTRIBUTES & ROOTS",stats),("PERSONALITY",traits),("BLOODLINES",lines),("PHYSIQUES",bodies)}){Header(p,label);Add(p,node);}
  }
  void Simulation7(){
   var p=Page("Simulation");Simulation104(p);Header(p,"WORLD CENSUS    /    "+world.Date);
   Note(p,world.Living.Count()+" living characters   •   "+world.Factions.Values.Count(f=>f.Active)+" factions   •   "+world.Map.Locations.Count+" locations");
   Switch(p,"Pause World Events","Skip monthly simulation steps while calendar time and separate yearly routines continue.");Switch(p,"Freeze Character Ticks","Pauses the normal monthly character update, including your own healing and cultivation.");
   Switch(p,"Prevent NPC Death","Blocks normal Kill calls for non-player characters. May delay quests.");
   Switch(p,"No Sect Destruction","Stops the normal faction destruction routine.");Switch(p,"No New Sect Wars","Blocks governance war declarations including your own.");
   Rates(p,"NPC breakthrough","NPC birth rate");
   var max=Number(p,"Birth cutoff (0 disables)","Cut7",hero.Deeds.GetValueOrDefault("menu_population"),0,1000000);
   var mult=Number(p,"Lifespan multiplier","Years7",1,.1,100,.1);
   ActionButton(p,"Apply Birth Cutoff",()=>{hero.Deeds["menu_population"]=(int)max.Value;return "Natural NPC birth limit set.";});
   Risk(p,"Scale Living NPC Lifespans",()=>{foreach(var c in world.Living.Where(x=>x!=hero))c.BonusLifespan+=Math.Max(c.AgeYears(world.Date)+1,(int)Math.Min(10000000,c.Lifespan*mult.Value))-c.Lifespan;return "Existing lifespans scaled once.";});
   ActionButton(p,"Reveal Sites & Treasures",()=>{foreach(var site in Sites.All(world).ToArray())if(!Sites.Knows(world,hero,site))Sites.Find(world,hero,site);hero.DiscoveredInheritances.UnionWith(world.Inheritances.Select(x=>x.Id));hero.DiscoveredStashes.UnionWith(world.Stashes.Keys);hero.KnownGates.UnionWith(world.Map.Locations.Where(x=>x.WorldGate).Select(x=>x.Id));return "Sites, gates, inheritances and caches discovered.";});
   Search(p,"Hidden7","Find hidden or visible NPCs…",world.Living.Where(x=>x!=hero),x=>Who(x)+"   /   "+(world.PlaceOf(x)?.Name??"Off map"));
  }
 }
}
