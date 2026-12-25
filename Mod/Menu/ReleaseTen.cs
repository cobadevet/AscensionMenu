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

  static readonly System.Runtime.CompilerServices.ConditionalWeakTable<Character,Profile9> paused10=new();
  Profile9 Current10()=>new("Paused",powers.Where(x=>(bool)x.GetValue(hero)).Select(x=>x.Name).ToArray(),hero.ModFive?.ToArray()??[],hero.Body.AscensionShield,hero.Body.ModBones,hero.Body.ModOrgans,[hero.ModDamage,hero.ModDefense,hero.ModSpeed,hero.AscensionRate,hero.ModProduction,hero.ModProjection,hero.ModShare]);
  void ResetRates10(){
   hero.ModDamage=hero.ModDefense=hero.ModSpeed=hero.AscensionRate=1;
   hero.ModProduction=hero.ModProjection=hero.ModShare=0;
   hero.ModFive=(hero.ModFive??[]).Where(t=>!t.StartsWith("Gather x")&&!t.Contains(" = ")||t.StartsWith("Minimum #")||t.StartsWith("Lock ")).ToArray();
  }
  void Presets10(Node p){
   Header(p,"QUICK PROFILES");
   var pick=Pick(p,"Replace overrides",new[]{"Vanilla","Quality of Life","Fast Progression","Combat Focus","Sandbox","God Mode"},0);
   var note=Add(p,Text("","a1dccc"));note.AutowrapMode=TextServer.AutowrapMode.WordSmart;
   void Hint()=>note.Text=new[]{"Clear profile switches, rates and monthly rules.","Monthly healing, Qi, Dao Heart and equipment repair.","5× cultivation, 3× profession XP and art learning.","Double damage and defense, no cooldowns.","Free shopping, unlocked recipes and unlimited avatars.","Immortality, shield, infinite Qi, dodge, survival and one-hit attacks."}[pick.Selected];
   pick.ItemSelected+=_=>Hint();Hint();
   Risk(p,"Replace Cheat Settings",()=>{
    paused10.Remove(hero);foreach(var x in powers)x.SetValue(hero,false);
    hero.ModFive=[];ResetRates10();hero.Body.AscensionShield=hero.Body.ModBones=hero.Body.ModOrgans=false;
    switch(pick.Selected){
     case 1:hero.ModFive=["Auto Heal","Auto Refill Qi","Auto Restore Dao Heart","Auto Repair Equipment"];break;
     case 2:hero.AscensionRate=5;hero.ModFive=["Profession XP = 300","Art learning = 300"];break;
     case 3:hero.ModDamage=hero.ModDefense=2;hero.ModRecharge=true;break;
     case 4:hero.ModRecipes=true;hero.ModFive=["Free Shopping","Unlimited Avatars"];break;
     case 5:hero.AscensionImmortal=hero.AscensionQi=hero.ModDodge=hero.ModSlay=hero.ModSurvive=hero.Body.AscensionShield=true;break;
    }
    close();return "Profile applied.";});
  }
  void Pause10(Node p){
   var bar=Row(p);
   ActionButton(bar,"Pause Cheats",()=>{
    if(paused10.TryGetValue(hero,out _))return "Already paused.";
    paused10.Add(hero,Current10());ResetRates10();
    foreach(var x in powers)x.SetValue(hero,false);
    hero.ModFive=[];hero.Body.AscensionShield=hero.Body.ModBones=hero.Body.ModOrgans=false;
    return "Paused for this session. Resume before reloading.";});
   ActionButton(bar,"Resume Cheats",()=>{
    if(!paused10.TryGetValue(hero,out var pr))return "Nothing paused this session.";
    foreach(var x in powers)x.SetValue(hero,pr.Flags.Contains(x.Name));
    hero.ModFive=pr.Tags;hero.Body.AscensionShield=pr.Shield;hero.Body.ModBones=pr.Bones;hero.Body.ModOrgans=pr.Organs;
    var r=pr.Rates;(hero.ModDamage,hero.ModDefense,hero.ModSpeed,hero.AscensionRate,hero.ModProduction,hero.ModProjection,hero.ModShare)=(r[0],r[1],r[2],r[3],r[4],r[5],r[6]);paused10.Remove(hero);
    return "Previous profile restored. Reopen to refresh editors.";});
   Note(p,"Pause keeps player overrides in memory until reload. Resume replaces current overrides. Save a profile first for longer sessions.");
  }
  static void Steps10(SpinBox spin){
   var row=Row(spin.GetParent().GetParent());
   foreach(double n in new[]{.5,1,2,5,10,100})Add(row,Btn(n.ToString("0.#",System.Globalization.CultureInfo.InvariantCulture)+"×",()=>spin.Value=n));
  }
  void Multipliers10(Node p){
   var r=Row(p);Go8(r,"Combat rates","Combat");Go8(r,"Cultivation rates","Cultivation");
   Risk(p,"Reset Player Rates",()=>{ResetRates10();close();return "Player rates restored.";});
  }
  static int[] copied10;
  void AttributeTools10(Node p,Character actor,SpinBox[] inputs){
   var bar=Row(p);
   for(int i=0;i<inputs.Length;i++){
    int index=i;var field=inputs[i];string n=Attr.Names[i];
    var reset=Add(field.GetParent(),Btn("Reset",()=>field.Value=actor.Attributes.Get(n)));
    reset.TooltipText="Return to the current "+n+" value";
   }
   Add(bar,Btn("Discard Changes",()=>{for(int i=0;i<inputs.Length;i++)inputs[i].Value=actor.Attributes.Get(Attr.Names[i]);}));
   Add(bar,Btn("Copy Stats",()=>{copied10=inputs.Select(b=>(int)b.Value).ToArray();Status.Text="Attributes copied for this session."; }));
   var choice=Pick(p,"Paste target",new[]{"All attributes"}.Concat(Attr.Names),0);
   Add(bar,Btn("Paste Stats",()=>{if(copied10==null){Status.Text="Copy attributes first.";return;}for(int i=0;i<inputs.Length;i++)if(choice.Selected==0||i==choice.Selected-1)inputs[i].Value=copied10[i];}));
   Add(bar,Btn("Normalize",()=>{foreach(var b in inputs)b.Value=Math.Clamp(b.Value,20,100);})).TooltipText="Clamp pending values to 20–100";
  }
  void Inventory10(Node p){
   var tools=Row(p);Go8(tools,"Gear details","Equipment");
   ActionButton(tools,"Repair All Gear",()=>{int n=0;foreach(var i in hero.Inventory.Where(i=>i.Equippable&&i.Integrity<100)){i.Integrity=100;n++;}return n+" items repaired.";});
   var carried=hero.Inventory.Select(x=>x.Name).Distinct().OrderBy(x=>x).ToArray();
   if(carried.Length==0)return;
   var pick=Pick(p,"Protect by name",carried,0);
   var b=Add(p,Btn("",()=>{}));
   void Update()=>b.Text=config.Protected.Contains(carried[pick.Selected])?"Allow Bulk Changes":"Protect from Bulk Changes";
   b.Pressed+=()=>{var name=carried[pick.Selected];if(!config.Protected.Add(name))config.Protected.Remove(name);Store();Update();};pick.ItemSelected+=_=>Update();Update();
   b.TooltipText="Applies to matching names across saves in Bulk Inventory only.";
  }
  void Npc10(Node p,Character c){
   var bar=Row(p);
   ActionButton(bar,"Heal Selected NPC",()=>{if(!c.Alive)return "Unavailable.";Heal(c);return c.FullName+" healed.";});
   ActionButton(bar,"Copy NPC Stats",()=>{copied10=Attr.Names.Select(c.Attributes.Get).ToArray();return "Paste into Character to preview.";},false);
   Risk(p,"Bring NPC Here",()=>{
    if(!c.Alive||c.HeldIn!=null||hero.HeldIn!=null||InnerWorld.InPocket(world,c)||InnerWorld.InPocket(world,hero)||world.LocationOf(hero).Type is LocationType.InnerWorld or LocationType.RealmChamber||world.LocationOf(c).Type is LocationType.InnerWorld or LocationType.RealmChamber||c.InUpperRealm!=hero.InUpperRealm)return "Choose a free character in the same world.";
    c.LocationId=hero.LocationId;return c.FullName+" arrived.";});
   ActionButton(bar,"Visit NPC",()=>{if(!c.Alive)return "Unavailable.";Go(c.LocationId);return world.LocationOf(hero).Name;});
  }
  void Library10(Node p){
   Header(p,"LIBRARY");var row=Row(p);
   Go8(row,"Cheat Profiles","Profiles");Go8(row,"Presets & Tools","Presets");Go8(row,"Snapshots","Archives");Go8(row,"Import / Export","Interface");
  }
  string Restore10(string file){
   var w=SaveSystem.Deserialize(File.ReadAllText(file));var actor=w.Player;
   if(actor==null||w.Seed!=world.Seed||w.Ironman||world.Ironman)return "Select a standard snapshot from this world.";
   var host=game.GetType().Assembly.GetType("SandboxCultivation.GameSession");
   const BindingFlags flags=BindingFlags.Static|BindingFlags.NonPublic|BindingFlags.Public;
   bool trial=OS.GetCmdlineUserArgs().Contains("--modtest");
   string slot=trial?"recovery":host.GetProperty("Slot",flags)?.GetValue(null) as string;
   if(!trial&&(string.IsNullOrWhiteSpace(slot)||(bool)host.GetProperty("SavingDisabled",flags).GetValue(null)))return "Saving unavailable.";
   foreach(int n in Enumerable.Range(1,3)){
    string Path10(string method,string ext)=>trial?Path.Combine(Path.GetDirectoryName(Config),slot+ext):(string)host.GetMethod(method,flags).Invoke(null,new object[]{n});
    var dest=Path10("SlotFile",".sav");var meta=Path10("SlotMetaFile",".json");
    if(!trial&&(File.Exists(dest)||File.Exists(meta)))continue;
    var temp=dest+"."+Guid.NewGuid().ToString("N");
    SaveSystem.Save(w,temp);var check=SaveSystem.Load(temp);
    if(check.Seed!=w.Seed||check.Player?.Id!=actor.Id)return "Snapshot verification failed.";
    var data=JsonSerializer.Serialize(new{Slot=slot,Character=actor.FullName,Realm=actor.RealmTitle,WorldName=w.Name,Year=w.Date.Year,Generation=w.PlayerLineage.Count,Alive=actor.Alive,Saved=DateTime.Now});
    var stage=temp+".metadata";bool moved=false;
    try{File.WriteAllText(stage,data);File.Move(temp,dest,trial);moved=true;File.Move(stage,meta,trial);}
    catch{if(moved&&!trial&&File.Exists(dest))File.Move(dest,temp);throw;}
    finally{if(File.Exists(stage))File.Delete(stage);if(File.Exists(temp))File.Delete(temp);}
    return "Restored to slot "+n+". Open Save Slots to load.";
   }
   return "No empty slots. Existing saves were left intact.";
  }
  void Diagnostics10(Node p){
   Header(p,"COMPATIBILITY");
   string Report(){
    
#if ASCENSION_MOBILE
    return "Ascension Menu Mobile 1.0.8 Beta 1 • Android ARM64 • Game 0.14.13\nDisplay "+DisplayServer.WindowGetSize()+" • DPI "+DisplayServer.ScreenGetDpi();
#else
    return "Ascension Menu 1.0.8   /   Target 0.14.13 Windows x64\nWindow "+DisplayServer.WindowGetSize()+"   /   "+DisplayServer.WindowGetMode()+"   /   DPI "+DisplayServer.ScreenGetDpi()+"\nOriginal assemblies present "+new[]{"SandboxCultivation.dll","Cultivation.Sim.dll"}.All(f=>File.Exists(Path.Combine(folder,"Original",f)))+"   /   Settings saved "+File.Exists(Config);
#endif
   }
   Note(p,Report());
   ActionButton(p,"Export Diagnostics",()=>{File.WriteAllText(Path.Combine(Path.GetDirectoryName(Config),"diagnostics.txt"),Report());return "Saved diagnostics.txt beside settings.";},false);
   Add(p,Btn("Open Mod Folder",()=>OS.ShellOpen(folder)));
   var bar=Row(p);Go8(bar,"Save Manager","Save Manager");Go8(bar,"Backups","Archives");
   Add(bar,Btn("GitHub",()=>OS.ShellOpen("https://github.com/cobadevet/AscensionMenu")));
   Add(bar,Btn("Public Releases",()=>OS.ShellOpen("https://github.com/cobadevet/AscensionMenu/releases")));
  }
 }
}
