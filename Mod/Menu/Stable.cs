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
 static void Atomic101(string path,string data){
  var temp=path+Guid.NewGuid().ToString("N")+".tmp";
  try{
   File.WriteAllText(temp,data);
   if(!File.Exists(path)){File.Move(temp,path);return;}
   bool good=true;try{using var doc=JsonDocument.Parse(File.ReadAllText(path));}catch{good=false;}
   File.Replace(temp,path,good?path+".bak":null);
  }finally{if(File.Exists(temp))File.Delete(temp);}
 }
 static string Chord101(InputEventKey k)=>(k.CtrlPressed?"Ctrl+":"")+(k.ShiftPressed?"Shift+":"")+(k.AltPressed?"Alt+":"")+k.Keycode;
 static int Capture101;
 static Button Recording101;
 static bool Listen101(InputEventKey k){
  if(!GodotObject.IsInstanceValid(Recording101)||!Recording101.IsVisibleInTree()){Capture101=0;return false;}
  if(k.Keycode is Key.Shift or Key.Alt or Key.Ctrl or Key.Meta)return true;
  var key=Chord101(k);var target=Capture101;
  if(k.Keycode==Key.Escape){Recording101.Text=config.CustomKeys.GetValueOrDefault(target,"Bind");Capture101=0;return true;}
  if(k.Keycode==MenuKey||k.Keycode is Key.Insert or Key.F2 or Key.None||k.MetaPressed||key is "Ctrl+Z" or "Ctrl+Y" or "Ctrl+F"||config.CustomKeys.Any(x=>x.Key!=target&&x.Value==key)||config.Shortcuts.ContainsKey(k.Keycode)&&((k.ShiftPressed?1:0)+(k.CtrlPressed?2:0)+(k.AltPressed?4:0))==config.Modifier){
   Recording101.Text="In use · retry";return true;}
  config.CustomKeys[target]=key;Recording101.Text=key;Capture101=0;Store();return true;
 }
 internal static void Care101(World w,Character c){if(config.People.TryGetValue(w.Seed+"-"+c.Id,out var ids)&&ids!=null)foreach(var id in ids)if(w.Find(id) is Character n&&n.Alive){n.Body.Heal(10000);n.Body.Bleeding=0;}}
 sealed partial class Manager {
  static string Terms101(string name)=>name switch{
   "Cultivation"=>"martial arts drills joining shaman rootless road manifestation rival deeds tier",
   "Character"=>"status effects buffs debuffs bleeding injury heal freeze pills pill management overview reset pill tolerance purge pill toxicity toxin potency discard undo",
   "Settings"=>"help controls keys keyboard shortcuts hotkeys reset layout",
   "Events"=>"mourning inspiration occasions hosting joy gifts",
   "Sect Empire"=>"recruitment tournament protector house consort",
   "Simulation"=>"simple lives houses travel waits",
   "Dao"=>"mastery discussion concepts queue",
   "Avatars"=>"realm orders queue gu",
   "Items"=>"custom material maker ore herb aspects elements grade keepsakes money spawn item quantity quality repeat spawn again gear repair materials loot favorite",
   "Skills"=>"mastery techniques learn profession experience xp",
   "NPCs"=>"age freeze aging restore friends enemy family nearby inspector edit trust opinion npc visit teleport gift copy stats heal",
   "Equipment"=>"duplicate stack max stack repair quality durability weapons armor integrity gear compare inventory",
   "Teleport"=>"location city home sect family travel map history return waypoint favorite",
   "Crafting"=>"recipes design materials treasures helper assistant quality element",
   "Technique Forge"=>"art create manual skill",
   "Relationships"=>"friends intimacy marriage rivals family pins envy closeness secrets sworn circle reunion",
   "Sects"=>"leadership contribution rank join",
   "Beasts"=>"pet tame companion",
   "Automation"=>"money income speed rate experience healing resources crafting output dharma weapon training relationships xp loot protection favorites",
   _=>""
  };
  Action syncControls101;
  void Bind101(CheckBox b,Func<bool> get){
   bool old=get();syncControls101+=()=>{bool now=get();if(old!=now)b.SetPressedNoSignal(now);old=now;};
  }
  string copiedBuild101;
  void NpcTools101(Node p,Character npc){
   var more=Check(p,"Advanced character and inventory tools",false);
   var box=Add(p,new VBoxContainer{Visible=false});bool ready=false;
   more.Toggled+=v=>{
    box.Visible=v;if(!v||ready)return;ready=true;
    ActionButton(box,"Restore Selected NPC",()=>{if(!npc.Alive)return "Choose a living NPC.";npc.Body.Heal(10000);npc.Body.Blood=100;npc.Body.Bleeding=0;return "Health restored.";});
    if(npc!=hero)Switch(box,"Keep age #"+npc.Id,"Prevent aging for "+npc.FullName+" at monthly ticks. Applies to this character ID.");
    var age=Number(box,"Age in years","Age101",npc.AgeYears(world.Date),0,100000);
    var life=Number(box,"Bonus lifespan","Life101",npc.BonusLifespan,-10000,100000);
    Risk(box,"Apply NPC Age",()=>{
     int delta=npc.AgeYears(world.Date)-(int)age.Value;
     if((int)age.Value>=npc.Lifespan-npc.BonusLifespan+(int)life.Value)return "Age must be below lifespan.";
     npc.BirthDate=npc.BirthDate.AddYears(delta);npc.BonusLifespan=(int)life.Value;return "Age updated.";});
    var row=Row(box);ActionButton(row,"Copy NPC Build",()=>{copiedBuild101=Pack7(npc);return "Copied character fields for this menu session.";},false);
    Risk(row,"Apply Player Build to NPC",()=>Replace101(npc,Pack7(hero)));
    Risk(box,"Apply Copied Build to NPC",()=>Replace101(npc,copiedBuild101));
    Note(box,"Builds include cultivation, gifts and attributes. Inventory, identity and relationships stay with the recipient.");
    RootFields(box,npc,"Update Selected Roots");
    var lines=Bloodlines.All.OrderBy(x=>x.Name).ToList();
    var types=GameData.Physiques.OrderBy(x=>x.Name).ToList();
    var line=Pick(box,"Bloodline",new[]{"None"}.Concat(lines.Select(x=>x.Name)),lines.FindIndex(x=>x.Species==npc.Bloodline)+1);
    var type=Pick(box,"Physique",types.Select(x=>x.Name),Math.Max(0,types.FindIndex(x=>x.Id==npc.PhysiqueId)));
    var purity=Number(box,"Purity (%)","NPCPurity",npc.BloodlinePurity,1,100);
    Risk(box,"Update Selected Gifts",()=>{
     var next=types[type.Selected];if(next.Id!=npc.PhysiqueId&&SecretBodies.IsSecret(next.Id))return "Choose a standard physique.";
     npc.Bloodline=line.Selected==0?null:lines[line.Selected-1].Species;npc.BloodlinePurity=(int)purity.Value;npc.PhysiqueId=next.Id;
     npc.AscensionLines=npc.AscensionLines?.Where(x=>x!=npc.Bloodline).ToArray();npc.AscensionBodies=npc.AscensionBodies?.Where(x=>x!=npc.PhysiqueId).ToArray();Stacks.Recompute(npc);return "Gifts updated.";});
    var product=Search(box,"Gift101","Search catalog…",Catalog(),x=>x.Title);
    ActionButton(box,"Give NPC Item",()=>{var it=Require(product()).Make(1);Inventory.Add(world,npc.Inventory,it);return "Gave "+it.Name;});
    var owned=Search(box,"Owned101","Find carried stack…",npc.Inventory.Where(x=>x.Stackable&&!x.Equippable),x=>x.Name+" #"+x.Id);
    Risk(box,"Remove One NPC Item",()=>{var it=Require(owned());if(!npc.Inventory.Contains(it)||it.Count<1||it.NatalBond>0||it.SpiritId!=null||it.Egg!=null||it.Sealed!=null||Inventory.CannotPart(npc,it,"edit")!=null)return "Unavailable or protected.";Inventory.Take(world,npc.Inventory,it,1);return "Removed one "+it.Name;});
   };
  }
  string Replace101(Character target,string data){
   if(data==null)return "Copy a build first.";
   if(!target.Alive||target.IsGhost||target.IsBeast||target.IsArtifactSpirit)return "Choose a living human character.";
   if(target==hero&&copiedBuild101==null)return "Copy an NPC build first.";var old=Pack7(target);try{Read7(target,data);}catch{Read7(target,old);throw;}
   close();return "Build applied.";
  }
  bool Family101(Character n)=>hero.FatherId==n.Id||hero.MotherId==n.Id||hero.SpouseId==n.Id||n.FatherId==hero.Id||n.MotherId==hero.Id;
  string Describe101(Character n)=>n.FullName+"   •   "+n.RealmTitle+"   #"+n.Id+(Family101(n)?" Family":"")+(n.LocationId==hero.LocationId?" Nearby":"")+(hero.FactionId!=null&&n.FactionId==hero.FactionId?" Sect":"")+(Favorites9.Contains(n.Id)?" Favorite":"")+(n.OpinionOf(hero.Id)>30?" Friend":n.OpinionOf(hero.Id)<-30?" Enemy":"");
  void Gear101(Node p,Item it){
   var bar=Row(p);
   var favorite=Check(bar,"Favorite · protect in bulk edits",config.Protected.Contains(it.Name));
   favorite.Toggled+=on=>{if(on)config.Protected.Add(it.Name);else config.Protected.Remove(it.Name);Store();};
   if(it.Stackable&&!it.Equippable&&it.Kind==ItemKind.Material){
    string StackEdit(bool max){
     if(!hero.Inventory.Contains(it)||it.Count<1||it.Count>=99999||it.Masterpiece||it.TotemSoul!=null||it.BoundSouls>0||it.SpiritId!=null||it.Egg!=null||it.Sealed!=null||it.NatalBond>0||Inventory.CannotPart(hero,it,"edit")!=null)return "Protected or unavailable stack.";
     it.Count=max?99999:Math.Min(99999,it.Count*2);return "Stack size: "+it.Count;
    }
    var stack=Row(p);ActionButton(stack,"Duplicate Stack",()=>StackEdit(false));Risk(stack,"Max Stack",()=>StackEdit(true));
   }
   if(!it.Equippable)return;
   ActionButton(bar,"Repair Selected",()=>{if(!hero.Inventory.Contains(it))return "Item unavailable.";it.Integrity=100;return "Integrity restored.";});
   var other=hero.Equipped.Where(x=>x!=it&&x.Kind==it.Kind&&x.Equippable).OrderByDescending(x=>x.Grade).ThenByDescending(x=>x.Quality).FirstOrDefault();
   if(other!=null)Note(p,$"Equipped: {other.Name}   /   Grade {it.Grade-other.Grade:+0;-0;0}   •   Quality {(it.Quality-other.Quality)*100:+0;-0;0} points");
  }
  void Destinations101(Node p){
   var row=Row(p);
   var here=world.LocationOf(hero);
   var sites=world.Map.Locations.Where(x=>x.Id!=here.Id&&x.Upper==here.Upper&&x.Type is not(LocationType.InnerWorld or LocationType.RealmChamber)).ToArray();
   var gates=Houses().Select(x=>x.HomeLocationId).ToHashSet();
   foreach(bool sect in new[]{false,true}){
    var dest=sites.Where(x=>sect?gates.Contains(x.Id):x.Type==LocationType.City).MinBy(x=>WorldMap.Distance(here,x));
    if(dest!=null)ActionButton(row,(sect?"Nearest sect · ":"Nearest city · ")+dest.Name,()=>{Go(dest.Id);return dest.Name;});
   }
   var family=world.Living.Where(x=>x!=hero&&Family101(x)).ToArray();
   if(family.Length>0){var rel=Pick(p,"Family",family.Select(x=>x.FullName+" · "+world.LocationOf(x).Name),0);
    ActionButton(p,"Visit Family",()=>{var c=family[rel.Selected];if(!c.Alive)return "Unavailable.";Go(c.LocationId);return c.FullName;});}
   ActionButton(p,"Clear Travel History",()=>{Trips9.Clear();hero.ModLast=0;Store();routes9?.Invoke();return "Travel history cleared.";},false);
  }
  void ProfileTools101(Node p,Func<string> path,Func<Profile9> read,Action draw,LineEdit title){
   var extra=Check(p,"Manage and exchange profiles",false);var box=Add(p,new VBoxContainer{Visible=false});extra.Toggled+=v=>box.Visible=v;
   var row=Row(box);
   ActionButton(row,"Rename",()=>{var pr=read();Atomic101(path(),JsonSerializer.Serialize(pr with{Name=title.Text.Trim()}));draw();return "Profile renamed.";},false);
   ActionButton(row,"Duplicate",()=>{var copy=read();for(int i=0;i<8;i++){var dest=Path.Combine(Storage,"cheats-"+i+".json");if(File.Exists(dest))continue;Atomic101(dest,JsonSerializer.Serialize(copy with{Name=copy.Name+" copy"}));return "Copied to slot "+(i+1);}return "No empty slots.";},false);
   Risk(row,"Archive Profile",()=>{if(!File.Exists(path()))return "Empty slot.";File.Move(path(),path()+"."+DateTime.UtcNow.Ticks+".archive");draw();return "Archived.";});
   string exchange=Path.Combine(Storage,"profile-exchange.json");
   ActionButton(box,"Export Profile",()=>{Atomic101(exchange,JsonSerializer.Serialize(read()));return "Saved profile-exchange.json";},false);
   Risk(box,"Import Profile",()=>{
    if(!File.Exists(exchange)||new FileInfo(exchange).Length>65536)return "File unavailable or too large.";
    var pr=JsonSerializer.Deserialize<Profile9>(File.ReadAllText(exchange));
    if(pr==null||pr.Name==null||pr.Name.Length>64||pr.Rates?.Length!=7||pr.Rates.Any(r=>!double.IsFinite(r)||r<0||r>1000)||pr.Flags==null||pr.Flags.Any(k=>!powers.Any(x=>x.Name==k))||pr.Tags==null||pr.Tags.Length>256||pr.Tags.Any(x=>string.IsNullOrWhiteSpace(x)||x.Length>100))return "Incompatible profile.";
    Atomic101(path(),JsonSerializer.Serialize(pr));draw();return "Imported. Review before loading.";});
   var ui=Path.Combine(Storage,"appearance.json");
   ActionButton(box,"Save Appearance",()=>{Atomic101(ui,JsonSerializer.Serialize(new[]{config.Width,config.Font,config.Accent,config.Layout,config.Shade}));return "Saved appearance.json";},false);
   ActionButton(box,"Load Appearance",()=>{if(!File.Exists(ui))return "Save appearance first.";var a=JsonSerializer.Deserialize<int[]>(File.ReadAllText(ui));if(a?.Length!=5)return "Invalid appearance.";config.Width=Math.Clamp(a[0],930,1600);config.Font=Math.Clamp(a[1],14,20);config.Accent=Math.Clamp(a[2],0,3);config.Layout=Math.Clamp(a[3],0,3);config.Shade=Math.Clamp(a[4],35,95);Store();return "Reopen to see changes.";},false);
  }
  void Monthly101(Node p){
   var exp=Check(p,"Advanced monthly rules",false);var box=Add(p,new VBoxContainer{Visible=false});exp.Toggled+=v=>box.Visible=v;
   Switch(box,"Maintain Lifespan","Offsets one month of aging per tick.");
   Switch(box,"Protect favorite NPCs","Block ordinary death through the game's Kill routine for living favorites. Does not revive anyone.");
   Switch(box,"Care for Favorites","Heal living favorite NPCs at the monthly tick.");
   var things=hero.Inventory.Where(x=>x.Stackable&&!x.Equippable&&x.Kind==ItemKind.Material).ToArray();
   if(things.Length>0){
    var obj=Pick(box,"Material stack",things.Select(x=>x.Name+" #"+x.Id),0);var n=Number(box,"Minimum units","Min101",10,1,99999);
    ActionButton(box,"Maintain Stack",()=>{var key="Minimum #"+things[obj.Selected].Id+" = ";hero.ModFive=(hero.ModFive??[]).Where(x=>!x.StartsWith(key)).Append(key+(int)n.Value).ToArray();return "Refills existing stack monthly.";});}
   Risk(box,"Reset Monthly Rules",()=>{hero.ModFive=(hero.ModFive??[]).Where(x=>!(x.StartsWith("Lock ")||x.StartsWith("Keep age #")||x.StartsWith("Minimum #")||x.StartsWith("Supply107|")||x is "Auto Heal" or "Auto Refill Qi" or "Auto Restore Dao Heart" or "Pause Automation" or "Auto Stop Bleeding" or "Auto Repair Equipment" or "Maintain Lifespan" or "Care for Favorites")).ToArray();close();return "Monthly rules reset.";});
  }
  void Settings101(Node p){
   Help102(p);
   var fold=Check(p,"Advanced controls and recovery",false);
   var box=Add(p,new VBoxContainer{Visible=false});fold.Toggled+=on=>box.Visible=on;
   var remember=Check(box,"Remember last visited page",config.Remember);
   var compact=Check(box,"Compact Quick Menu",config.Compact);
   var dim=Number(box,"Quick Menu dimming (%)","Dim101",Math.Round(config.QuickDim*100),10,95);
   var limit=Number(box,"Automatic snapshots per world","Limit101",config.Retain,1,30);
   ActionButton(box,"Save Preferences",()=>{config.Remember=remember.ButtonPressed;config.Compact=compact.ButtonPressed;config.QuickDim=(float)dim.Value/100;config.Retain=(int)limit.Value;Store();return "Preferences saved.";},false);
   if(config.Searches.Count>0){Header(box,"RECENT SEARCHES");foreach(var term in config.Searches.Take(5)){
    Add(box,Btn(term,()=>{var root=game.GetType().GetField("overlay",Flags).GetValue(game) as Control;if(root==null||!root.HasMeta("search10"))return;var input=root.GetMeta("search10").As<LineEdit>();input.Text=term;input.EmitSignal(LineEdit.SignalName.TextChanged,term);}));}
    Add(box,Btn("Clear Search History",()=>{config.Searches.Clear();Store();close();}));}
   Header(box,"CUSTOM SHORTCUTS");
   Note(box,"Choose Bind and press a key combination. Esc cancels. Unmodified keys may override game actions. Use Ctrl, Shift or Alt to avoid conflicts.");
   for(int j=1;j<Actions9.Length;j++){
    int i=j;var row=Row(box);Name(row,Actions9[i]);var b=Add(row,Btn(config.CustomKeys.GetValueOrDefault(i,"Bind"),()=>{}));
    b.Pressed+=()=>{Capture101=i;Recording101=b;b.Text="Press a key";};
    Add(row,Btn("Clear",()=>{Capture101=0;config.CustomKeys.Remove(i);b.Text="Bind";Store();}));
   }
   Risk(box,"Reset Shortcuts",()=>{config.CustomKeys.Clear();config.Shortcuts.Clear();config.Hotkey=Key.Insert;config.ShiftQuick=true;Store();close();return "Reset.";});
   Risk(box,"Reset Appearance",()=>{config.X=config.Y=0;config.Layout=config.Accent=0;config.Font=17;config.Width=1080;config.Shade=75;config.Compact=false;config.Motion=true;config.QuickDim=.48f;Store();close();return "Reset.";});
   Risk(box,"Clear Pinned Actions",()=>{config.Pins.Clear();Store();RefreshShortcuts();return "Pins cleared.";});
#if ASCENSION_MOBILE
   Header(box,"TOUCH CONTROLS");
   var sz=Row(box);Name(sz,"AM button size");var diameter=Num(sz,config.TouchSize,56,108);
   var op=Row(box);Name(op,"Button opacity (%)");var opacity=Num(op,config.TouchOpacity,30,100);
   ActionButton(box,"Apply touch settings",()=>{
    config.TouchSize=(int)diameter.Value;config.TouchOpacity=(int)opacity.Value;Store();
    if(game.HasMeta("mobile_fit"))game.GetMeta("mobile_fit").AsCallable().Call();
    return "Touch settings saved.";},false);
#else
   ActionButton(box,"Check Installed Files",()=>{
    var dir=Path.Combine(folder,"..","data_SandboxCultivation_windows_x86_64");
    foreach(var (file,stamp) in new[]{("Cultivation.Sim.dll","simulation.txt"),("SandboxCultivation.dll","installed.txt")}){
     using var stream=File.OpenRead(Path.Combine(dir,file));if(!string.Equals(Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(stream)),File.ReadAllText(Path.Combine(folder,stamp)).Trim(),StringComparison.OrdinalIgnoreCase))return "Changed assembly · "+file;
    }
    return "Both installed assemblies match the 0.14.13 patch records.";},false);
#endif
   Add(box,Btn("Check for Updates",()=>OS.ShellOpen("https://github.com/cobadevet/AscensionMenu/releases")));
  }
 }
}
