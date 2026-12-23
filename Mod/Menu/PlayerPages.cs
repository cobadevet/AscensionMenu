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
  void ExtraPages(){
   Identity();Roots();PathsPage();Core();Daos();Combat();Lazy9("Equipment",Equipment);Lazy9("Technique Forge",Forge);Lazy9("Crafting",Craft);Lazy9("Teleport",Teleport);Lazy9("Relationships",People);Lazy9("Sects",Sects);Lazy9("Beasts",BeastPage);Inner();Events();SystemPages();Five();Six();Seven();Eight();Automation9();Bulk9();
  }
  static Func<T> EnumField<T>(Node page,string label,T current) where T:struct,Enum{
   var all=Enum.GetValues<T>();var field=Pick(page,label,all.Select(x=>Words(x)),Array.IndexOf(all,current));return ()=>all[field.Selected];
  }
  static LineEdit InputLine(Node p,string title,string value){
   var r=Row(p);Add(r,Text(title)).CustomMinimumSize=new Vector2(165,0);
   var line=Add(r,new LineEdit{Text=value,MaxLength=60});Grow(line);return line;
  }
  static void Heal(Character c){
   c.Afflictions.Clear();c.Turbidity=0;c.DaoHeart=100;
   for(int i=0;i<8;i++)c.Body.Regrow(1000);
   c.Body.Heal(10000);c.Body.Blood=100;c.Body.Bleeding=0;
  }
  void Identity(){
   var page=Page("Identity");
   More104(page,"Inborn Gifts & Fate",p=>{
    var eyes=EnumField(p,"Special eyes",hero.Eyes);
    var bone=EnumField(p,"Dao bone",hero.Bone);
    var dao=EnumField(p,"Plain bone Dao",hero.BoneDao??default);
    var soul=EnumField(p,"Soul nature",hero.SoulNature);
    Note(p,"Changing a bone leaves previously unlocked concepts open.");
    ActionButton(p,"Apply Inborn Gifts",()=>{hero.Eyes=eyes();InbornGifts.SetBone(hero,bone(),dao());hero.SoulNature=soul();return "Inborn gifts applied.";});
    var fate=EnumField(p,"Star fate",hero.Fate);
    var light=Number(p,"Brightness","Light106",Math.Max(1,hero.FateLight),1,100);
    Note(p,"Replacing fate resets its bond. No Fate sets Luck to 50.");
    ActionButton(p,"Apply Star Fate",()=>{Fates.Lay(world.Rng,hero,fate(),(int)light.Value);hero.FateKnown=hero.FateChosen=hero.Fate!=Fate.None;Fates.Set(world,hero);return "Fate updated.";});
   });Header(page,"NAME & LINEAGE");
   var surname=InputLine(page,"Surname",hero.Surname);var given=InputLine(page,"Given name",hero.GivenName);
   var sex=EnumField(page,"Gender",hero.Sex);
   var races=Enum.GetValues<Race>().Where(x=>!x.ToString().StartsWith("Made")||x==hero.Race).ToArray();
   var race=Pick(page,"Race",races.Select(x=>Words(x)),Array.IndexOf(races,hero.Race));
   var talent=Pick(page,"Battle talent",BattleTalents.Names,hero.BattleTalent);
   var life=Number(page,"Bonus lifespan (years)","BonusLife",hero.BonusLifespan,-100,10000000);
   var karma=Number(page,"Karma","Karma",hero.Karma,-1000000,1000000);
   var fame=Number(page,"Fame","Fame",hero.Fame,0,1000000);
   var infamy=Number(page,"Infamy","Infamy",hero.Infamy,0,1000000);
   ActionButton(page,"Apply Identity",()=>{
    if(string.IsNullOrWhiteSpace(given.Text))return "Enter a given name.";
    hero.GivenName=given.Text.Trim();hero.Surname=surname.Text.Trim();hero.Sex=sex();hero.Race=races[race.Selected];hero.BattleTalent=talent.Selected;
    hero.BonusLifespan=(int)life.Value;hero.Karma=karma.Value;hero.Fame=(int)fame.Value;hero.Infamy=(int)infamy.Value;
    return "Identity updated. Race changes do not rebuild anatomy.";
   });
   Header(page,"RESTORATION");
   ActionButton(page,"Full Restoration",()=>{Heal(hero);return "Body, afflictions and Dao heart restored.";});
   Note(page,"Clears afflictions and turbidity. Regrows lost parts the original body supports. Birth conditions are preserved.");
   Header(page,"PERSONALITY");
   var ts=Enum.GetValues<Trait>().ToDictionary(t=>t,t=>Check(page,Words(t),hero.Traits.Contains(t)));
   ActionButton(page,"Apply Traits",()=>{var list=ts.Where(k=>k.Value.ButtonPressed).Select(k=>k.Key).ToList();if(list.Any(t=>list.Any(x=>CharacterFactory.Opposed(t,x))))return "Remove opposing traits.";hero.Traits=list;return "Traits applied.";});
  }
  void RootFields(Node page,Character c,string label){
   var roots=elements.ToDictionary(el=>el,el=>Number(page,Words(el),"Aff"+el,c.Root.Affinities.FirstOrDefault(a=>a.Element==el)?.Purity??0,0,100));
   ActionButton(page,label,()=>{
    var a=roots.Where(k=>k.Value.Value>0).Select(k=>new RootAffinity{Element=k.Key,Purity=(int)k.Value.Value}).ToList();
    if(a.Count==0&&c.Path==CultivationPath.Qi)return "Qi cultivation needs a root.";
    c.Root.Affinities=a;return c.FullName+"   /   "+c.Root.GradeName;
   });
  }
  void Roots(){
   var page=Page("Spirit Roots");Header(page,"ELEMENTAL PURITY");
   Note(page,"Set an element to zero to remove it. The game derives root grade from the active elements.");
   RootFields(page,hero,"Apply Roots");
  }
  void PathsPage(){
   var page=Page("Paths");Header(page,"CULTIVATION PATHS");
   var paths=new[]{CultivationPath.Qi,CultivationPath.Body,CultivationPath.Soul};
   foreach(var path in paths){
    var current=hero.StateOf(path);Header(page,Words(path)+"   /   "+(current?.Title??"Unopened"));
    var realm=Pick(page,"Realm",Realms.All.Select(x=>x.Name),(int)(current?.Realm??MajorRealm.Mortal));
    var stage=Number(page,"Stage","Stage"+path,current?.Stage??1,1,current?.Info.Stages??1);
    realm.ItemSelected+=n=>{stage.MaxValue=Realms.All[(int)n].Stages;stage.Value=1;};
    var methods=world.Techniques.Values.Where(x=>x.MethodPath==path).OrderByDescending(x=>x.Grade).ToArray();
    var method=Pick(page,"Method",new[]{"Keep current"}.Concat(methods.Select(x=>x.Name+"  G"+x.Grade)),0);
    ActionButton(page,"Apply & Focus "+path,()=>{
     if(path==CultivationPath.Qi&&hero.Root.Affinities.Count==0)return "Add a spiritual root first.";
     if(hero.Physique.Closes(path))return "Your primary physique blocks this path.";
     if(hero.StateOf(path)==null)hero.ExtraPaths.Add(new PathProgress{Path=path,State=new CultivationState()});
     hero.FocusPath=path;
     if(hero.ActivePath!=path)return "The current path combination cannot be focused.";
     SetRealm(hero,(MajorRealm)realm.Selected,(int)stage.Value);
     if(method.Selected>0){var t=methods[method.Selected-1];FactionSystem.Learn(hero,t,false,100);hero.SetMethodOn(path,t.Id);}
     return "Active path: "+path+"   /   "+hero.ActiveState.Title;
    });
   }
   var neck=Check(page,"No stage bottlenecks & guaranteed breakthrough roll",hero.ModNoNeck);
   var ward=Check(page,"Guaranteed tribulation survival",hero.ModSurvive);
   ActionButton(page,"Apply Breakthrough Rules",()=>{
    hero.ModSurvive=ward.ButtonPressed;hero.ModNoNeck=neck.ButtonPressed;
    foreach(var x in hero.AllPaths)Stacks.ClearNeck(world,hero,x.State);
    return "Rules applied. Realm prerequisites still apply.";
   });
  }
  void Core(){
   var page=Page("Golden Core");Header(page,"CORE & QUALITY");
   var core=EnumField(page,"Core type",hero.GoldenCore);
   var quality=Number(page,"Core quality (%)","CoreQuality",hero.CoreQuality*100,0,100,0.1);
   ActionButton(page,"Perfect Core Quality",()=>{quality.Value=100;hero.CoreQuality=1;hero.Cultivation.Quality[MajorRealm.GoldenCore]=1;return "Core quality set to 100%.";});
   var fusion=Pick(page,"Fusion",DaoFusion.All.Select(x=>x.Name),Math.Max(0,Array.FindIndex(DaoFusion.All,x=>x.Id==hero.CoreFusion)));
   ActionButton(page,"Apply Golden Core",()=>{
    hero.CoreAim=hero.GoldenCore=core();hero.CoreQuality=quality.Value/100;
    hero.CoreElement=hero.GoldenCore==CoreKind.Elemental?CoreKinds.ElementOf(world,hero):null;
    if(hero.GoldenCore!=CoreKind.Fused)hero.CoreFusion=hero.CoreAimFusion=null;
    if(core()==CoreKind.Fused){var id=DaoFusion.All[fusion.Selected].Id;hero.Fusions.Add(id);hero.CoreFusion=hero.CoreAimFusion=id;}
    hero.Cultivation.Quality[MajorRealm.GoldenCore]=hero.CoreQuality;
    return "Core updated. Full effects require reaching Golden Core.";
   });
   Header(page,"BREAKTHROUGH HISTORY");
   var target=EnumField(page,"Realm",hero.ActiveState.Realm);
   var value=Number(page,"Breakthrough quality (%)","PastQuality",100,0,100);
   ActionButton(page,"Set Breakthrough Quality",()=>{hero.ActiveState.Quality[target()]=value.Value/100;return "Quality applied to "+target();});
  }
  void Daos(){
   var page=Page("Dao");
   More104(page,"Second Dao",p=>{
    var list=SecondDaos.Open(hero);
    if(SecondDaos.CannotChoose(hero) is string reason){Note(p,reason);return;}
    if(list.Count==0){Note(p,"No eligible Dao.");return;}
    var pick=Pick(p,"Second Dao",list.Select(x=>x.ToString()),0);
    ActionButton(p,"Choose Second Dao",()=>SecondDaos.Choose(world,hero,list[pick.Selected]));
   });Header(page,"DAO MASTERY");
   var daos=Enum.GetValues<DaoPath>();
   var pick=Pick(page,"Dao",daos.Select(x=>Words(x)),0);
   DaoPath Dao()=>daos[pick.Selected];
   More104(page,"Mastery & discussion",b=>{
    ActionButton(b,"Complete Selected Dao",()=>{DaoConcepts.OpenEvery(hero,Dao());hero.SetDao(Dao(),100);for(int i=0;i<5;i++)hero.SetConcept(Dao(),i,100);return "Mastery applied within devotion limits.";});
    ActionButton(b,"Open Selected Concepts",()=>{DaoConcepts.OpenEvery(hero,Dao());return "Concepts opened.";});
    ActionButton(b,"Clear Player Dao Queue",()=>{hero.DaoQueue.Clear();return "Queue cleared.";});
    Switch(b,"Guard Dao Seats","Block new challenges against your seats.");Rates(b,"Dao discussion");
    var other=Search(b,"Talk104","Discussion partner",Folk().Where(x=>x!=hero),Who);
    ActionButton(b,"Reset Discussion Cooldown",()=>{hero.Deeds.Remove("daotalk:"+Require(other()).Id);return "Annual discussion reset.";});
    ActionButton(b,"Discuss Dao",()=>DaoTalks.Discuss(world,hero,Require(other())));
   });
   var devoted=Pick(page,"Devoted Dao",new[]{"None"}.Concat(daos.Select(x=>Words(x))),hero.DevotedDao.HasValue?Array.IndexOf(daos,hero.DevotedDao.Value)+1:0);
   var limits=Check(page,"Ignore devotion limits",hero.ModNoLimit);
   ActionButton(page,"Apply Devotion",()=>{hero.ModNoLimit=limits.ButtonPressed;hero.DevotedDao=devoted.Selected==0?null:daos[devoted.Selected-1];return "Devotion applied.";});
   var level=Number(page,"Dao level","DaoLevel",hero.DaoLevel(Dao()),0,100);
   var concepts=new List<SpinBox>();
   void Sync(){
    level.Value=hero.DaoLevel(Dao());
    for(int i=0;i<concepts.Count;i++){
     var box=concepts[i];box.GetParent().GetChild<Label>(0).Text=Words(DaoConcepts.IdOf(Dao(),i));
     box.Value=hero.Concepts.GetValueOrDefault(Dao())?.Levels[i]??0;
    }
   }
   pick.ItemSelected+=_=>Sync();
   ActionButton(page,"Set Dao Level",()=>{DaoConcepts.OpenEvery(hero,Dao());hero.SetDao(Dao(),level.Value);Sync();return "Updated "+Dao();});
   ActionButton(page,"Unlock All Concepts",()=>{DaoConcepts.OpenEvery(hero);return "Concepts opened.";});
   ActionButton(page,"Max All Daos",()=>{hero.ModNoLimit=limits.ButtonPressed=true;DaoConcepts.OpenEvery(hero);foreach(var d in daos)hero.SetDao(d,100);Sync();return "All Daos raised. Devotion limits disabled.";});
   Header(page,"CONCEPTS");
   for(int i=0;i<5;i++)concepts.Add(Number(page,"Concept","Concept"+i,0,0,100));Sync();
   ActionButton(page,"Apply Concepts",()=>{DaoConcepts.OpenEvery(hero,Dao());for(int i=0;i<5;i++)hero.SetConcept(Dao(),i,concepts[i].Value);Sync();return "Concepts updated.";});
   Header(page,"FUSIONS");
   var fusions=DaoFusion.All.ToDictionary(f=>f.Id,f=>Check(page,f.Name+"   /   "+f.Parts,hero.Fusions.Contains(f.Id)));
   ActionButton(page,"Apply Fusions",()=>{foreach(var (id,b) in fusions)if(b.ButtonPressed)hero.Fusions.Add(id);else if(id!=hero.CoreFusion)hero.Fusions.Remove(id);return "Fusions updated.";});
  }
  void Combat(){
   var page=Page("Combat");Header(page,"BATTLE RULES");
   var dmg=Number(page,"Damage ×","Damage",StacksValue(hero.ModDamage),0.1,1000,0.1);
   Steps10(dmg);
   var def=Number(page,"Defense ×","Defense",StacksValue(hero.ModDefense),0.1,1000,0.1);
   var speed=Number(page,"Combat speed ×","Speed",StacksValue(hero.ModSpeed),0.1,1000,0.1);
   double StacksValue(double v)=>v>0?v:1;
   var slay=Check(page,"One Hit Kill   /   direct hits deal extreme damage",hero.ModSlay);
   var crit=Check(page,"Always Critical   /   simulated ×2 damage",hero.ModCrit);
   var dodge=Check(page,"Always Dodge   /   standard hit checks",hero.ModDodge);
   var cooldown=Check(page,"No Soul or Natal Cooldowns",hero.ModRecharge);
   var infinite=Check(page,"Infinite combat Qi & Sense",hero.ModUnlimited);
   var win=Check(page,"Instant Win   /   opponents concede on the next round",hero.ModWin);
   Bind101(slay,()=>hero.ModSlay);Bind101(crit,()=>hero.ModCrit);Bind101(dodge,()=>hero.ModDodge);Bind101(cooldown,()=>hero.ModRecharge);Bind101(infinite,()=>hero.ModUnlimited);Bind101(win,()=>hero.ModWin);
   ActionButton(page,"Apply Combat Rules",()=>{
    hero.ModDamage=dmg.Value;hero.ModDefense=def.Value;hero.ModSpeed=speed.Value;hero.ModSlay=slay.ButtonPressed;hero.ModCrit=crit.ButtonPressed;
    hero.ModDodge=dodge.ButtonPressed;hero.ModRecharge=cooldown.ButtonPressed;hero.ModUnlimited=infinite.ButtonPressed;hero.ModWin=win.ButtonPressed;
    return "Combat rules applied to "+hero.FullName;
   });
   Note(page,"Speed affects combat initiative. Scripted damage, special moves and story outcomes may use separate rules. Create encounters in Events.");
  }
 }
}
