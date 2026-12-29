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
 public sealed class LaunchSix{
  public bool Enabled{get;set;}
  public Dictionary<string,int> Numbers{get;set;}=new();
  public Dictionary<string,string> Picks{get;set;}=new();
  public HashSet<string> Flags{get;set;}=new();
 }
 Func<LaunchSix> Starting(Node p){
  var w=Field<World>("world");var l=o.Journey??new();
  var n=new Dictionary<string,SpinBox>();var picks=new Dictionary<string,OptionButton>();var flags=new Dictionary<string,CheckBox>();
  var enabled=Check(p,"Apply journey setup after world placement",l.Enabled);
  Add(p,Text("Zero keeps the normal value. World-specific names must exist in this world.","94c9ba"));
  void Number(string name,int max){var row=Row(p);Name(row,name);n[name]=Num(row,l.Numbers.GetValueOrDefault(name),0,max);}
  void Choice(string name,IEnumerable<string> input){
   var names=input.Distinct().OrderBy(x=>x).Prepend("Unchanged").ToArray();
   var b=Pick(p,name,names,Math.Max(0,Array.IndexOf(names,l.Picks.GetValueOrDefault(name))));b.FitToLongestItem=false;b.ClipText=true;b.CustomMinimumSize=new Vector2(290,32);picks[name]=b;
  }
  void Flag(Node row,string name)=>flags[name]=Check(row,name,l.Flags.Contains(name));
  Number("Age",9999);Number("Lifespan",999999);Number("Spirit stones",1000000000);Number("Avatars",100);
  try{Choice("Hybrid template",Library111().Keys);}catch(System.Exception){Godot.GD.PrintErr("Hybrid templates unavailable.");}Choice("Location",w.Map.Locations.Where(x=>!x.Upper&&x.Type is not (LocationType.InnerWorld or LocationType.RealmChamber)).Select(x=>x.Name));
  Choice("House",w.Factions.Values.Where(x=>x.Active&&!x.Above).Select(x=>x.Name));Choice("Rank",Enum.GetNames<FactionRank>());
  var line=Row(p);foreach(var key in new[]{"Qi","Body","Soul"})Flag(line,key);
  Choice("Perfect Dao",Enum.GetNames<DaoPath>().Append("All"));Choice("Golden Core",Enum.GetNames<CoreKind>().Except(new[]{"Fused"}));
  Choice("Spirit flame",Enum.GetNames<FlameNature>().Append("All"));Choice("Technique",w.Techniques.Values.Select(x=>x.Name));
  Choice("Beast",Beasts.Kinds.Select(x=>x.Name));Choice("Material",GameData.Materials.Select(x=>x.Name));Number("Material quantity",9999);
  Number("Equipment grade",7);Flag(p,"Learn all available techniques");
  return ()=>new LaunchSix{Enabled=enabled.ButtonPressed,Numbers=n.ToDictionary(x=>x.Key,x=>(int)x.Value.Value),Picks=picks.Where(x=>x.Value.Selected>0).ToDictionary(x=>x.Key,x=>x.Value.GetItemText(x.Value.Selected)),Flags=flags.Where(x=>x.Value.ButtonPressed).Select(x=>x.Key).ToHashSet()};
 }
 static void PerfectSix(Character c,IEnumerable<DaoPath> paths){
  c.ModNoLimit=true;foreach(var d in paths){DaoConcepts.OpenEvery(c,d);c.SetDao(d,100);for(int i=0;i<5;i++)c.SetConcept(d,i,100);}
 }
 public static void StartSix(object screen){Begin110(screen);
  if(!screens.TryGetValue(screen,out var e)||e.o.Journey is not {Enabled:true} l)return;
  var w=e.Field<World>("world");var c=w.Player;if(c==null||c.IsBeast||c!=e.Field<Character>("current"))return;
  int N(string name,int max)=>Math.Clamp(l.Numbers.GetValueOrDefault(name),0,max);
  string P(string name)=>l.Picks.GetValueOrDefault(name);
  if(N("Spirit stones",1000000000)>0)c.SpiritStones=N("Spirit stones",1000000000);
  if(N("Age",9999)>0)c.BirthDate=w.Date.AddYears(-N("Age",9999));
  if(N("Lifespan",999999)>0||c.AgeYears(w.Date)>=c.Lifespan)c.BonusLifespan+=Math.Max(c.AgeYears(w.Date)+1,N("Lifespan",999999)>0?N("Lifespan",999999):c.Lifespan)-c.Lifespan;
  StartHybrid111(c,P("Hybrid template"));var f=w.Factions.Values.FirstOrDefault(x=>x.Name==P("House")&&x.Active&&!x.Above);
  if(f!=null){
   if(c.FactionId!=f.Id){if(c.FactionId!=null)FactionSystem.Leave(w,c,true);FactionSystem.Join(w,c,f,true);}
   if(c.FactionId==f.Id&&Enum.TryParse<FactionRank>(P("Rank"),out var rank)&&Enum.IsDefined(rank)){
    if(rank==FactionRank.Leader){if(w.Find(f.LeaderId) is Character old&&old!=c)old.Rank=FactionRank.Elder;f.LeaderId=c.Id;f.LeaderSince=w.Date.Year;}c.Rank=rank;
   }
  }
  if(w.Map.Locations.FirstOrDefault(x=>!x.Upper&&x.Name==P("Location")&&x.Type is not (LocationType.InnerWorld or LocationType.RealmChamber)) is Location where){c.LocationId=where.Id;c.InUpperRealm=false;}
  foreach(var path in new[]{CultivationPath.Qi,CultivationPath.Body,CultivationPath.Soul})
   if(l.Flags.Contains(path.ToString())&&c.StateOf(path)==null&&!c.Physique.Closes(path)&&(path!=CultivationPath.Qi||c.Root.Affinities.Count>0))c.ExtraPaths.Add(new PathProgress{Path=path,State=new CultivationState{Realm=c.Cultivation.Realm,Stage=1}});
  if(P("Perfect Dao") is string dao)PerfectSix(c,Enum.GetValues<DaoPath>().Where(x=>dao=="All"||dao==x.ToString()));
  if(Enum.TryParse<CoreKind>(P("Golden Core"),out var core)&&Enum.IsDefined(core)&&core!=CoreKind.Fused){c.GoldenCore=c.CoreAim=core;c.CoreQuality=1;c.Cultivation.Quality[MajorRealm.GoldenCore]=1;}
  if(P("Spirit flame") is string flame&&c.Flame==null){var fire=SpiritFlames.Give(w,c,7);var list=Enum.GetValues<FlameNature>().Where(x=>flame=="All"||x.ToString()==flame).ToList();if(list.Count>0)fire.Natures=list;}
  foreach(var t in w.Techniques.Values.Where(t=>l.Flags.Contains("Learn all available techniques")||t.Name==P("Technique")).ToArray())if(c.Knows(t.Id)==null)FactionSystem.Learn(c,t,false,100);
  if(GameData.Materials.FirstOrDefault(x=>x.Name==P("Material")) is MaterialDef m)Inventory.Add(w,c.Inventory,m.CreateItem(Math.Max(1,N("Material quantity",9999)),1));
  if(N("Equipment grade",7) is int grade&&grade>0)foreach(var weapon in new[]{true,false}){
   var i=new Item{Name=weapon?"Dawnblade":"Dawn Mantle",Grade=grade,Quality=1,Kind=weapon?ItemKind.Weapon:ItemKind.Armor,WeaponForm=weapon?TechniqueForm.Sword:null,Slot=weapon?null:GearSlot.Chest};
   i.Effects.Add(new Effect{Type=weapon?EffectType.Damage:EffectType.Defense,Magnitude=grade*20});i=Inventory.Add(w,c.Inventory,i);if(weapon)c.WeaponId=i.Id;else c.ArmorId=i.Id;
  }
  if(Beasts.Kinds.FirstOrDefault(x=>x.Name==P("Beast")) is BeastKind k){
   var (b,t)=Beasts.Create(w.Rng,w.Date,MajorRealm.QiCondensation,k);w.Add(b);w.AddTechnique(t);FactionSystem.Learn(b,t,false,80);b.LocationId=c.LocationId;b.InUpperRealm=c.InUpperRealm;
   typeof(Companions).GetMethods(BindingFlags.NonPublic|BindingFlags.Static).First(x=>x.Name=="Tame"&&x.GetParameters().Length==5).Invoke(null,new object[]{w,c,b,t,true});
  }
  if(N("Avatars",100)>Avatars.Max(c))c.ModFive=(c.ModFive??[]).Append("Unlimited Avatars").Distinct().ToArray();
  while(c.Avatars.Count<N("Avatars",100)){int id=c.Avatars.Select(a=>a.Id).DefaultIfEmpty().Max()+1;c.Avatars.Add(new Avatar{Id=id,Name=Avatars.NameFor(id),Task=AvatarTask.Cultivate,LocationId=c.LocationId,Created=w.Date});}
 }
}
