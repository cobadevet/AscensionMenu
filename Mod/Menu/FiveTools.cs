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
  
  string CaptureBuild()=>Pack7(hero);
  string RestoreBuild(string data){
   var d=JsonSerializer.Deserialize<Dictionary<string,JsonElement>>(data);
   if(fields.Any(n=>!d.ContainsKey(n)))throw new InvalidOperationException("Incomplete build.");var undo101=CaptureBuild();try{Read7(hero,data);}catch{Read7(hero,undo101);throw;}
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
   if(config.Automatic&&!backed){
    var dir=Directory.CreateDirectory(Path.Combine(Storage,"Snapshots"));
    var prefix="auto-"+world.Seed+"-";
    var path=Path.Combine(dir.FullName,prefix+DateTime.UtcNow.ToString("yyyyMMddHHmmssffff")+".json");
    File.WriteAllText(path,SaveSystem.Serialize(world));backed=true;
    foreach(var old in dir.EnumerateFiles(prefix+"*.json").Where(f=>f.Name.Length==prefix.Length+23&&f.Name.Substring(prefix.Length,18).All(char.IsDigit)).OrderByDescending(f=>f.Name).Skip(config.Retain))old.Delete();
   }
  }
  ConfirmationDialog dialog101;string confirmed101;string pending;
  void Risk(Node p,string label,Func<string> act){
   ActionButton(p,label,()=>{
    if(confirmed101!=label){
     if(OS.GetCmdlineUserArgs().Contains("--modtest")&&dialog101!=null&&pending==label){dialog101.EmitSignal(AcceptDialog.SignalName.Confirmed);return "Confirmed.";}
     pending=label;
     if(dialog101!=null&&GodotObject.IsInstanceValid(dialog101))return "Finish the current confirmation first.";
     var dlg=new ConfirmationDialog{Title="Confirm change",DialogText=label+"?\nThis can change saved data. Create a backup before proceeding.",OkButtonText="Confirm",CancelButtonText="Cancel",Exclusive=true};dialog101=dlg;
     tabs.AddChild(dlg);dlg.AddButton("Create Backup",true,"backup");
     dlg.CustomAction+=id=>{if(id=="backup"){try{dlg.DialogText=Backup()+"\n"+label+"?";}catch(Exception ex){dlg.DialogText=ex.Message;}}};
     dlg.Canceled+=()=>{dialog101=null;dlg.Hide();dlg.QueueFree();};
     dlg.Confirmed+=()=>{dialog101=null;dlg.Hide();dlg.QueueFree();confirmed101=label;try{var target=p.GetChildren().OfType<Button>().FirstOrDefault(b=>b.Text==label);target?.EmitSignal(BaseButton.SignalName.Pressed);}finally{confirmed101=null;}};
     dlg.PopupCentered();return "Review the change before applying.";
    }
    pending=null;return act();
   });
   var b=p.GetChild<Button>(-1);b.Modulate=new Color("ffad98");b.TooltipText="Changes persistent world or character data. Review before applying.";
  }
  Label indicator,overview;
  IEnumerable<string> Active(){
   foreach(var p in powers)if((bool)p.GetValue(hero))yield return Words(p.Name.Replace("Mod","").Replace("Ascension",""));
   if(hero.Body.ModBones)yield return "Bone protection";if(hero.Body.ModOrgans)yield return "Organ protection";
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
   syncControls101?.Invoke();ReadSix();var a=Active().ToArray();if(indicator!=null)indicator.Text=a.Length+" active";if(overview!=null)overview.Text=a.Length==0?"No active overrides.":a.Length+" enabled";if(activeList9?.IsVisibleInTree()==true)Sync9();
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
   Risk(p,"Disable All Player Cheats",()=>{
    paused10.Remove(hero);foreach(var x in powers)x.SetValue(hero,false);hero.ModFive=null;hero.Body.AscensionShield=false;
    hero.ModDamage=hero.ModDefense=hero.ModSpeed=hero.AscensionRate=1;hero.ModProduction=hero.ModProjection=hero.ModShare=0;
    hero.Body.ModBones=hero.Body.ModOrgans=false;close();return "Player overrides cleared.";});
   Note(p,"Clears player switches, monthly locks and player-held world rules. Item wards, estate limits and permanent edits stay intact.");
   Header(p,"MAX EVERYTHING   /   SELECT CATEGORIES");
   var row=Row(p);var stats=Check(row,"Attributes",true);var dao=Check(row,"Dao",false);var qi=Check(row,"Foundation & Qi",false);var skills=Check(row,"Professions",false);
   Risk(p,"Max Selected Categories",()=>{
    if(stats.ButtonPressed)foreach(var n in Attr.Names)typeof(Attr).GetProperty(n).SetValue(hero.Attributes,999999);
    if(dao.ButtonPressed){hero.ModNoLimit=true;DaoConcepts.OpenEvery(hero);foreach(var d in Enum.GetValues<DaoPath>())hero.SetDao(d,100);}
    if(qi.ButtonPressed)foreach(var x in hero.AllPaths){x.State.Foundation=100;x.State.Qi=x.State.QiRequired;}
    if(skills.ButtonPressed)foreach(var s in Enum.GetValues<Profession>())hero.Skill(s).Level=100;
    return "Selected categories raised.";});
   Go8(p,"Configure F2 and hotkeys","Settings|Apply Controls");
   Pause10(p);Active9(p);p=Page("Builds");Library10(p);Header(p,"CHARACTER BUILDS   /   "+world.Seed);
   Note(p,"Includes attributes, traits, roots, gifts, Dao and cultivation paths. Builds stay in this world. Items, techniques and relationships are separate.");
   var slot=Pick(p,"Slot",Enumerable.Range(1,5).Select(i=>"Build "+i),0);
   string PathFive()=>Path.Combine(Directory.CreateDirectory(Storage).FullName,"build-"+world.Seed+"-"+slot.Selected+".json");
   Library9(p,slot,PathFive);
   Note(p,"Undo covers supported player build changes only. Automatic archives are separate JSON snapshots taken before the first action per session. Adjust retention in Settings.");
   var auto=Check(p,"Automatic archive before editing",config.Automatic);auto.Toggled+=x=>{config.Automatic=x;Store();};
  }
 }
}
