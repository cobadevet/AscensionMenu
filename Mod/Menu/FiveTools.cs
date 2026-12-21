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

  static readonly PropertyInfo[] powers=typeof(Character).GetProperties().Where(x=>x.PropertyType==typeof(bool)&&(x.Name.StartsWith("Mod")||x.Name is "AscensionImmortal" or "AscensionQi")).ToArray();
  static readonly string[] fields="Attributes Root Dao Concepts DevotedDao Path FocusPath ExtraPaths Cultivation BattleTalent Traits Bloodline BloodlinePurity PhysiqueId AscensionBodies AscensionLines".Split(' ');
  static readonly JsonSerializerOptions json=new(){IgnoreReadOnlyProperties=true,IncludeFields=true};
  static readonly System.Runtime.CompilerServices.ConditionalWeakTable<Character,List<string>> history=new();
  string CaptureBuild()=>JsonSerializer.Serialize(fields.ToDictionary(n=>n,n=>typeof(Character).GetProperty(n).GetValue(hero)),json);
  string RestoreBuild(string data){
   var d=JsonSerializer.Deserialize<Dictionary<string,JsonElement>>(data);
   var values=fields.Select(n=>typeof(Character).GetProperty(n)).ToDictionary(p=>p,p=>d[p.Name].Deserialize(p.PropertyType,json));
   foreach(var pair in values)pair.Key.SetValue(hero,pair.Value);
   hero.Attributes.AscensionBonus=null;Stacks.Recompute(hero);close();return "Build restored.";
  }
  string Storage=>OS.GetCmdlineUserArgs().Contains("--modtest")?Path.Combine(folder,"Test","v05"):folder;
  string Backup(){
   var dir=Directory.CreateDirectory(Path.Combine(Storage,"Snapshots"));
   var path=Path.Combine(dir.FullName,DateTime.Now.ToString("yyyyMMdd-HHmmss-ffff")+".json");
   File.WriteAllText(path,SaveSystem.Serialize(world));return "Archived "+Path.GetFileName(path);
  }
  bool backed;
  public void BeforeEdit(){
   if(config.Automatic&&!backed){Backup();backed=true;}
  }
  string pending;ulong until;
  void Risk(Node p,string label,Func<string> act){
   ActionButton(p,label,()=>{
    if(pending!=label||Godot.Time.GetTicksMsec()>until){pending=label;until=Godot.Time.GetTicksMsec()+6000;return "Confirm by pressing "+label+" again within 6 seconds.";}
    pending=null;return act();
   });
   var b=p.GetChild<Button>(-1);b.Modulate=new Color("ffad98");b.TooltipText="Changes persistent world or character data. Press twice to confirm.";
  }
  Label indicator,overview;
  IEnumerable<string> Active(){
   foreach(var p in powers)if((bool)p.GetValue(hero))yield return Words(p.Name.Replace("Mod","").Replace("Ascension",""));
   if(hero.Body.AscensionShield)yield return "Damage shield";
   foreach(var k in hero.ModFive??[])yield return k;
   if(hero.ModShare>0)yield return "Avatar Qi";if(hero.ModProjection>0)yield return "Avatar realm";
   if(hero.ModProduction>1)yield return "Plot growth";
   if(hero.AscensionRate>0&&hero.AscensionRate!=1)yield return "Cultivation speed";
   if(hero.ModSpeed>0&&hero.ModSpeed!=1)yield return "Speed";
   if(hero.ModDamage>0&&hero.ModDamage!=1)yield return "Damage";
   if(hero.ModDefense>0&&hero.ModDefense!=1)yield return "Defense";
  }
  void CountFive(){
   ReadSix();var a=Active().ToArray();if(indicator!=null)indicator.Text=a.Length+" active";if(overview!=null)overview.Text=a.Length==0?"No active overrides.":string.Join("   •   ",a);
  }
  public void Footer(Node b){
   indicator=Add(b,Text("","8de0ac"));CountFive();ActionButton(b,"Backup",Backup,false);
   foreach(var x in tabs.FindChildren("*","Button",true,false).OfType<Button>())if(x.TooltipText==""&&x is not OptionButton)x.TooltipText=x.Text switch{
    "Create Free Avatar Instantly"=>"Skip stone, Qi and time costs. Raise the cap first if you have no slots.",
    "Bind Selected Item"=>"Choose the treasure that initiates your combat ability.",
    "Apply Gu Effects"=>"An extra bond lends combat power from your inventory while Unlimited Gu Capacity is on.",
    "Apply Gathering Yield"=>"Multiplies materials collected per successful find.",
    "God Mode"=>"Enables physical protection, immortality, Qi, combat resources, evasion, one-hit damage and breakthrough survival.",
    "Backup"=>"Export this world as JSON without overwriting a game slot.",
    "Spawn Puppet"=>"Create a custom puppet with a standard frame. Graft individual parts below.",
    "Undo Last Build Edit"=>"Restore the last recorded character build in this session.",
    _=>x.Text+"   /   "+tabs.GetTabTitle(Enumerable.Range(0,tabs.GetTabCount()).FirstOrDefault(i=>tabs.GetTabControl(i).IsAncestorOf(x)))};
  }
  void Utilities(){
   var p=Page("Active Cheats");Header(p,"ACTIVE OVERRIDES");overview=Add(p,Text("","91deb2"));overview.AutowrapMode=TextServer.AutowrapMode.WordSmart;
   ActionButton(p,"God Mode",()=>{hero.ModUnlimited=hero.ModDodge=hero.ModSlay=hero.ModSurvive=hero.AscensionImmortal=hero.AscensionQi=hero.Body.AscensionShield=true;return "God Mode enabled. Reopen to sync controls.";});
   ActionButton(p,"Disable All Player Cheats",()=>{
    foreach(var x in powers)x.SetValue(hero,false);hero.ModFive=null;hero.Body.AscensionShield=false;
    hero.ModDamage=hero.ModDefense=hero.ModSpeed=hero.AscensionRate=1;hero.ModProduction=hero.ModProjection=hero.ModShare=0;
    foreach(var i in hero.Inventory)i.ModGuard=0;close();return "Player overrides cleared.";});
   Note(p,"Clearing overrides leaves world edits, items and permanent character changes intact.");
   Header(p,"MAX EVERYTHING   /   SELECT CATEGORIES");
   var row=Row(p);var stats=Check(row,"Attributes",true);var dao=Check(row,"Dao",false);var qi=Check(row,"Foundation & Qi",false);var skills=Check(row,"Professions",false);
   Risk(p,"Max Selected Categories",()=>{
    if(stats.ButtonPressed)foreach(var n in Attr.Names)typeof(Attr).GetProperty(n).SetValue(hero.Attributes,999999);
    if(dao.ButtonPressed){hero.ModNoLimit=true;DaoConcepts.OpenEvery(hero);foreach(var d in Enum.GetValues<DaoPath>())hero.SetDao(d,100);}
    if(qi.ButtonPressed)foreach(var x in hero.AllPaths){x.State.Foundation=100;x.State.Qi=x.State.QiRequired;}
    if(skills.ButtonPressed)foreach(var s in Enum.GetValues<Profession>())hero.Skill(s).Level=100;
    return "Selected categories raised.";});
   Header(p,"QUICK TOGGLES   /   JOURNEY SCREEN");
   var opts=new[]{"Disabled","Immortality","Infinite Qi","Damage shield","One hit kill","Instant win","No cooldowns"};
   var keys=new[]{Key.F6,Key.F7,Key.F8,Key.F9};
   var picks=keys.ToDictionary(k=>k,k=>Pick(p,k.ToString(),opts,config.Shortcuts.GetValueOrDefault(k)));
   ActionButton(p,"Save Shortcuts",()=>{foreach(var k in keys)config.Shortcuts[k]=picks[k].Selected;Store();return "Menu hotkey takes priority.";},false);
   p=Page("Builds");Header(p,"CHARACTER BUILDS   /   "+world.Seed);
   Note(p,"Includes attributes, traits, roots, gifts, Dao and cultivation paths. Builds stay in this world. Items, techniques and relationships are separate.");
   var slot=Pick(p,"Slot",Enumerable.Range(1,5).Select(i=>"Build "+i),0);
   string PathFive()=>Path.Combine(Directory.CreateDirectory(Storage).FullName,"build-"+world.Seed+"-"+slot.Selected+".json");
   ActionButton(p,"Save Build",()=>{File.WriteAllText(PathFive(),CaptureBuild());return "Build saved.";},false);
   Risk(p,"Load Build",()=>File.Exists(PathFive())?RestoreBuild(File.ReadAllText(PathFive())):"Empty slot.");
   Note(p,"Undo keeps the last ten supported build changes for this character until you reload. World edits and item changes are separate.");
   ActionButton(p,"Undo Last Build Edit",()=>{var h=history.GetOrCreateValue(hero);if(h.Count==0)return "No supported change in this session.";var result=RestoreBuild(h[^1]);h.RemoveAt(h.Count-1);return result;});
   Note(p,"Undo covers supported player build changes only. Automatic archives are separate JSON snapshots taken before the first action in each menu session.");
   var auto=Check(p,"Automatic archive before editing",config.Automatic);auto.Toggled+=x=>{config.Automatic=x;Store();};
  }
 }
}




