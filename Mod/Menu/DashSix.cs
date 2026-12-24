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

  Action<string> jump;
  public Label HeroTitle;
  readonly List<Action> readings=new();
  void ReadSix(){foreach(var a in readings)a();if(HeroTitle!=null)HeroTitle.Text=hero.FullName+"    •    "+hero.RealmTitle;}
  static readonly Queue<string> recent=new();
  void DashSix(){
   var p=Page("Overview");Header(p,"YOUR JOURNEY    /    "+world.Date);
   var bio=Row(p);bio.AddThemeConstantOverride("separation",15);Face8(bio,hero,4);
   var summary=Add(bio,new GridContainer{Columns=3});Grow(summary);summary.AddThemeConstantOverride("h_separation",22);
   foreach(var (label,get) in new (string,Func<string>)[]{("REALM",()=>hero.RealmTitle),("LOCATION",()=>world.LocationOf(hero).Name),("SPIRIT STONES",()=>hero.SpiritStones.ToString("N0")),("AVATARS",()=>hero.Avatars.Count.ToString()),("DAO SEATS",()=>hero.SeatsHeld.ToString()),("ACTIVE POWERS",()=>Active().Count().ToString())}){
    var box=Add(summary,new VBoxContainer());Grow(box);Add(box,Text(label,"d5ae63")).AddThemeFontSizeOverride("font_size",14);var v=Add(box,Text(get()));v.AutowrapMode=TextServer.AutowrapMode.WordSmart;v.AddThemeFontSizeOverride("font_size",19);readings.Add(()=>v.Text=v.TooltipText=get());
   }
   var bars=Row(p);bars.AddThemeConstantOverride("separation",16);
   foreach(var path in new[]{CultivationPath.Qi,CultivationPath.Body,CultivationPath.Soul}){
    var col=Add(bars,new VBoxContainer());Grow(col);
    var label=Add(col,Text(""));label.AutowrapMode=TextServer.AutowrapMode.WordSmart;
    var bar=Add(col,new ProgressBar{ShowPercentage=false,CustomMinimumSize=new Vector2(0,6)});
    bar.AddThemeStyleboxOverride("background",new StyleBoxFlat{BgColor=new Color("38313f")});
    bar.AddThemeStyleboxOverride("fill",new StyleBoxFlat{BgColor=new Color(path==CultivationPath.Qi?"72c9be":path==CultivationPath.Body?"ed9875":"b49be1")});
    void UpdatePath(){var st=hero.StateOf(path);label.Text=label.TooltipText=path+"\n"+(st?.Title??"Dormant");bar.Value=st==null?0:100.0*st.Stage/Math.Max(1,st.Info.Stages);}
    UpdatePath();readings.Add(UpdatePath);
   }
   Quick8(p);var line=Row(p);
   foreach(var (key,title) in new[]{("Automation","Monthly Care"),("Profiles","Cheat Profiles"),("Items","Inventory Items"),("Settings","Quick Setup")})Grow(Add(line,Btn(title,()=>jump?.Invoke(key))));
   
   actionsPanel=Add(p,new VBoxContainer());recentPanel=Add(p,new VBoxContainer());RefreshShortcuts();
   p=Page("Profiles");Profiles9(p);Header(p,"POWER PROFILES");
   var profile=Pick(p,"Play style",new[]{"Vanilla+","Talented Cultivator","Heavenly Genius","Immortal Emperor","God Mode","Sandbox"},0);
   var hint=Add(p,Text("","a4cfbd"));hint.AutowrapMode=TextServer.AutowrapMode.WordSmart;
   void Guide()=>hint.Text=new[]{"Unlock crafting recipes.","Raise all attributes to at least 100.","Max roots, blood purity, Dao concepts and all compatible extra gifts.","Raise active path to Golden Immortal and perfect Dao.","Protect life, health and Qi. Enable one-hit attacks.","Enable free shopping, recipes, avatars, formations and companion ascension."}[profile.Selected];
   profile.ItemSelected+=_=>Guide();Guide();
   Note(p,"Profiles add powers to your current build. Permanent edits require a separate save.");
   Risk(p,"Apply Profile",()=>{
    switch(profile.Selected){
     case 0:hero.ModRecipes=true;break;
     case 1:foreach(var n in Attr.Names)typeof(Attr).GetProperty(n).SetValue(hero.Attributes,Math.Max(100,hero.Attributes.Get(n)));break;
     case 2:foreach(var a in hero.Root.Affinities)a.Purity=100;hero.BloodlinePurity=100;hero.AscensionLines=Bloodlines.All.Select(x=>x.Species).Where(x=>x!=hero.Bloodline).ToArray();hero.AscensionBodies=GameData.Physiques.Where(x=>x.Id!="ordinary"&&x.Id!=hero.PhysiqueId&&(!SecretBodies.IsSecret(x.Id)||SecretBodies.Of(x.Id)!=null)).Select(x=>x.Id).ToArray();PerfectSix(hero,Enum.GetValues<DaoPath>());Stacks.Recompute(hero);break;
     case 3:SetRealm(hero,MajorRealm.GoldenImmortal,1);PerfectSix(hero,Enum.GetValues<DaoPath>());hero.ModSurvive=true;break;
     case 4:hero.AscensionImmortal=hero.AscensionQi=hero.ModSlay=hero.ModUnlimited=hero.Body.AscensionShield=true;break;
     case 5:hero.ModRecipes=true;hero.ModFive=(hero.ModFive??[]).Concat(new[]{"Free Shopping","Unlimited Avatars","Unlimited Formations","Free Companion Ascension"}).Distinct().ToArray();break;
    }return "Profile applied. Reopen to refresh fields.";});
   Header(p,"PORTABLE PRESETS");
   var slot=Pick(p,"Slot",Enumerable.Range(1,5).Select(i=>"Preset "+i),0);
   string PathSix()=>Path.Combine(Directory.CreateDirectory(Path.Combine(Storage,"Exchange")).FullName,"preset-"+(slot.Selected+1)+".json");
   Note(p,"Exchange portable stats and basic protection flags using Mod / Exchange. For paths and gifts use world-specific Builds.");
   ActionButton(p,"Export Preset",()=>{var d=Attr.Names.ToDictionary(n=>n,n=>hero.Attributes.Get(n));foreach(var power in powers)d[power.Name]=(bool)power.GetValue(hero)?1:0;d["Shield"]=hero.Body.AscensionShield?1:0;File.WriteAllText(PathSix(),JsonSerializer.Serialize(d));return "Exported "+Path.GetFileName(PathSix());},false);
   Risk(p,"Import Preset",()=>{var file=PathSix();if(!File.Exists(file)||new FileInfo(file).Length>16384)return "Missing or oversized preset.";var d=JsonSerializer.Deserialize<Dictionary<string,int>>(File.ReadAllText(file));if(d==null||!Attr.Names.All(n=>d.TryGetValue(n,out var v)&&v>=1&&v<=999999))return "Invalid attributes.";foreach(var n in Attr.Names)typeof(Attr).GetProperty(n).SetValue(hero.Attributes,d[n]);foreach(var flag in powers)if(d.TryGetValue(flag.Name,out var x))flag.SetValue(hero,x==1);hero.Body.AscensionShield=d.GetValueOrDefault("Shield")==1;return "Imported preset.";});
   p=Page("Archives");Header(p,"LOCAL BACKUPS");var dir=Path.Combine(Storage,"Snapshots");
   IEnumerable<string> Archives(){
    if(!Directory.Exists(dir))yield break;
    foreach(var path in Directory.EnumerateFiles(dir,"*.json").OrderByDescending(File.GetLastWriteTimeUtc))yield return path;
   }
   var file=Search(p,"ArchiveSix","Find a snapshot…",Archives(),x=>Path.GetFileName(x)+"   /   "+(new FileInfo(x).Length/1048576d).ToString("0.0")+" MB");
   Risk(p,"Restore to Empty Slot",()=>Restore10(Require(file())));
   Note(p,"Writes a separate, empty native slot for the same world. Open Save Slots to load it. Existing slots stay intact.");
   ActionButton(p,"Verify Snapshot",()=>{var w=SaveSystem.Deserialize(File.ReadAllText(Require(file())));return "Readable archive   /   "+w.Player?.FullName+"   •   "+w.Date;},false);
   ActionButton(p,"Open Backup Folder",()=>{OS.ShellOpen(Directory.CreateDirectory(dir).FullName);return "Opened backup folder.";},false);
   Note(p,"Backup creates a JSON archive. Use native slots for playable saves. Reopen to refresh the list.");
  }
  VBoxContainer actionsPanel,recentPanel;
  void RefreshShortcuts(){
   if(actionsPanel==null)return;
   Empty(actionsPanel);Empty(recentPanel);
   if(config.Pins.Count>0)Header(actionsPanel,"PINNED ACTIONS");foreach(var tag in config.Pins){var pair=tag.Split('|',2);if(pair.Length==2)Add(actionsPanel,Btn(pair[1]+"   /   "+pair[0],()=>Pinned9(tag)));}
   if(recent.Count>0){var head=Row(recentPanel);Name(head,"RECENTLY USED");Add(head,Btn("Clear Recent",()=>{recent.Clear();RefreshShortcuts();}));}
   var strip=Row(recentPanel);foreach(var tag in recent.Reverse().Distinct().Take(5)){var bits=tag.Split('|',2);var b=Add(strip,Btn("›  "+bits[1],()=>Pinned9(tag)));Grow(b);b.ClipText=true;b.TooltipText=bits[0]+"  •  "+Hint106(bits[1]);b.SetMeta("recent10",true);}
  }
  void TrackSix(Button b,string caption){
#if ASCENSION_MOBILE
   b.SetMeta("mobile_action",true);
#endif
   string Tag(){for(int i=0;i<tabs.GetTabCount();i++)if(tabs.GetTabControl(i).IsAncestorOf(b))return tabs.GetTabTitle(i)+"|"+caption;return null;}
   b.Pressed+=()=>{var tag=Tag();if(tag==null)return;recent.Enqueue(tag);if(recent.Count>20)recent.Dequeue();RefreshShortcuts();};
   b.GuiInput+=e=>{if(e is InputEventMouseButton{Pressed:true,ButtonIndex:MouseButton.Right}&&Tag() is string tag){
    if(((InputEventMouseButton)e).ShiftPressed){
     int id=Array.IndexOf(Actions9,caption=="Restore Health"?"Heal Body":caption);
     if(id<=0){Status.Text="Only supported quick actions can be assigned.";return;}
     var q=Bindings9();if(!q.Contains(id)){int free=Array.IndexOf(q,0);if(free<0){Status.Text="All slots are full. Choose a replacement in Settings.";return;}q[free]=id;config.Quick=q;Store();}
     Status.Text="Available in Quick Menu.";return;}
    if(!config.Pins.Add(tag))config.Pins.Remove(tag);Store();Status.Text=config.Pins.Contains(tag)?"Pinned to Overview.":"Shortcut removed.";RefreshShortcuts();
   }};
  }
 }
}
