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

  string Owner9=>world.Seed+"-"+hero.Id;
  HashSet<int> Favorites9{get{if(!config.People.TryGetValue(Owner9,out var ids))config.People[Owner9]=ids=new();return ids;}}
  List<int> Trips9{get{if(!config.Routes.TryGetValue(Owner9,out var trips))config.Routes[Owner9]=trips=new();return trips;}}
  void Inspect9(Node p,Character c){
   var f=world.Factions.Values.FirstOrDefault(x=>x.Id==c.FactionId);
   Note(p,$"{world.LocationOf(c).Name}    •    {f?.Name??"Independent"}    •    {c.PhysiqueId}    •    {c.Bloodline}    •    {c.Techniques.Count} techniques");
   var bar=Row(p);
   ActionButton(bar,"Visit NPC",()=>{if(!c.Alive)return "Character unavailable.";Go(c.LocationId);return "Visited "+c.FullName;});
   ActionButton(bar,"Toggle Favorite NPC",()=>{var liked=Favorites9.Add(c.Id);if(!liked)Favorites9.Remove(c.Id);Store();return liked?"Saved under Teleport.":"Removed favorite.";},false);
   ActionButton(bar,"Inspect Inventory",()=>{var msg=string.Join(", ",c.Inventory.Take(12).Select(i=>i.Name+" ×"+i.Count));return msg.Length==0?"Empty inventory.":msg;},false);
   Go8(bar,"Relationships","Relationships");
  }
  Action routes9;
  void Travel9(Node p,OptionButton slot,Func<string> key){
   var title=Add(p,new LineEdit{PlaceholderText="Waypoint name",MaxLength=40});
   void ShowName()=>title.Text=config.Names.GetValueOrDefault(key(),"");
   void Labels(){for(int i=0;i<slot.ItemCount;i++)slot.SetItemText(i,config.Names.GetValueOrDefault(Owner9+"-"+i,"Slot "+(i+1)));}
   slot.ItemSelected+=_=>ShowName();Labels();ShowName();
   ActionButton(p,"Name Waypoint",()=>{if(title.Text.Trim().Length==0)config.Names.Remove(key());else config.Names[key()]=title.Text.Trim();Labels();Store();return "Waypoint renamed.";},false);
   Risk(p,"Delete Waypoint",()=>{config.Marks.Remove(key());config.Names.Remove(key());Labels();ShowName();Store();return "Waypoint removed.";});
   var sorted=Fold102(p,"Saved locations · alphabetical");
   void Populate102(){
    Empty(sorted);
    var saved=Enumerable.Range(0,slot.ItemCount).Select(i=>Owner9+"-"+i).Where(config.Marks.ContainsKey)
     .Select(k=>(name:config.Names.GetValueOrDefault(k,""),site:world.Map.Locations.FirstOrDefault(x=>x.Id==config.Marks[k])))
     .Where(x=>x.site!=null).OrderBy(x=>x.name.Length>0?x.name:x.site.Name);
    foreach(var s in saved)ActionButton(sorted,s.name.Length>0?s.name+" · "+s.site.Name:s.site.Name,()=>{Go(s.site.Id);return s.site.Name;});
   }
   sorted.VisibilityChanged+=()=>{if(sorted.IsVisibleInTree())Populate102();};
   var panel=Add(p,new VBoxContainer());
   routes9=()=>{
    Empty(panel);
    if(sorted.IsVisibleInTree())Populate102();
    if(hero.ModLast>0&&world.Map.Locations.FirstOrDefault(x=>x.Id==hero.ModLast-1) is Location prev)Note(panel,"Previous location · "+prev.Name);
    if(Favorites9.Count>0)Header(panel,"FAVORITE PEOPLE");
    foreach(var id in Favorites9)if(world.Find(id) is Character c&&c.Alive)ActionButton(panel,"Visit "+Who(c),()=>{if(!c.Alive)return "Character unavailable.";Go(c.LocationId);return c.FullName;});
    if(Trips9.Count>0)Header(panel,"RECENT LOCATIONS");
    foreach(var id in Trips9.ToArray())if(world.Map.Locations.FirstOrDefault(x=>x.Id==id) is Location dest)
     ActionButton(panel,"Return to "+dest.Name,()=>{Go(dest.Id);return dest.Name;});
   };
  }
  Action bulkRefresh9;
  void Bulk9(){
   var p=Page("Bulk Inventory");Header(p,"STACKABLE ITEMS");
   Note(p,"Filter by name or type. Changes affect selected stacks only. Equipped, linked and protected items are excluded.");
   var search=Add(p,new LineEdit{Name="BulkQuery9",PlaceholderText="Filter carried stacks…",ClearButtonEnabled=true});
   var amount=Number(p,"Units per stack","Units9",10,1,99999);
   var bar=Row(p);var list=new VBoxContainer();var selected=new HashSet<Item>();
   bool Eligible(Item i)=>i.Keepsake==null&&!config.Protected.Contains(i.Name)&&i.Stackable&&!i.Equippable&&i.Count>0&&i.SpiritId==null&&i.NatalBond<=0&&i.Sealed==null&&i.Egg==null&&i.BoundSouls==0&&i.TotemSoul==null&&(i.Souls?.Count??0)==0&&Inventory.CannotPart(hero,i,"edit")==null;
   var order=Pick(p,"Sort stacks",new[]{"Inventory order","Name","Grade","Quantity"},0);int offset=0;
   var filters=Fold102(p,"Filter type and quality");
   var kinds=hero.Inventory.Where(Eligible).Select(x=>x.Kind.ToString()).Distinct().Order().Prepend("All").ToArray();
   var kind=Pick(filters,"Item type",kinds,0);var quality=Number(filters,"Minimum quality (%)","MinQuality102",0,0,100);
   IEnumerable<Item> Matches()=>hero.Inventory.Where(i=>Eligible(i)&&(kind.Selected==0||i.Kind.ToString()==kinds[kind.Selected])&&(quality.Value==0||i.Quality*100>=quality.Value)&&($"{i.Kind} {i.Name} G{i.Grade} #{i.Id}").Contains(search.Text.Trim(),StringComparison.OrdinalIgnoreCase));
   Item[] Shown(){var all=Matches();return (order.Selected switch{1=>all.OrderBy(i=>i.Name),2=>all.OrderByDescending(i=>i.Grade),3=>all.OrderByDescending(i=>i.Count),_=>all}).Skip(offset).Take(100).ToArray();}
   var count=Add(p,Text("","9dd5c0"));
   void Draw(){
    Empty(list);var rows=Shown();selected.IntersectWith(rows);
    void Info()=>count.Text=$"{selected.Count} selected    /    {rows.Length} shown    •    Page {1+offset/100}";
    foreach(var i in rows){var b=Check(list,$"{i.Kind}    /    {i.Name}    ×{i.Count}",selected.Contains(i));b.Toggled+=v=>{if(v)selected.Add(i);else selected.Remove(i);pending=null;Info();};}Info();
   }
   Add(bar,Btn("Select Shown",()=>{pending=null;selected.UnionWith(Shown());Draw();}));Add(bar,Btn("Clear Picks",()=>{pending=null;selected.Clear();Draw();}));
   foreach(var op in new[]{"Add","Set","Remove"})Risk(bar,op+" Units",()=>{
    var targets=Shown().Where(selected.Contains).ToArray();if(targets.Length==0)return "Select one or more stacks.";
    int n=(int)amount.Value;if(op=="Add"&&targets.Any(i=>i.Count>int.MaxValue-n))return "Stack limit reached.";
    foreach(var i in targets){if(op=="Remove")Inventory.Take(world,hero.Inventory,i,Math.Min(n,i.Count));else i.Count=op=="Add"?i.Count+n:n;}
    Draw();return targets.Length+" stacks updated.";});
   var pager=Row(p);
   void ChangePage(int n){offset=n;selected.Clear();pending=null;Draw();}
   Add(pager,Btn("Previous Stacks",()=>ChangePage(Math.Max(0,offset-100))));
   Add(pager,Btn("Next Stacks",()=>{if(Matches().Skip(offset+100).Any())ChangePage(offset+100);}));
   order.ItemSelected+=_=>ChangePage(0);kind.ItemSelected+=_=>ChangePage(0);quality.ValueChanged+=_=>ChangePage(0);
   Add(p,list);bulkRefresh9=Draw;search.TextChanged+=_=>{offset=0;pending=null;Draw();};amount.ValueChanged+=_=>pending=null;
  }
  sealed record Change9(string Label,string Data);
  sealed class History9{public List<Change9> Past=new(),Future=new();}
  static readonly System.Runtime.CompilerServices.ConditionalWeakTable<Character,History9> changes9=new();
  History9 Log9=>changes9.GetOrCreateValue(hero);
  Action displayHistory9;
  void Remember9(string caption,string old){
   Log9.Past.Add(new(DateTime.Now.ToString("HH:mm")+"  "+caption,old));if(Log9.Past.Count>25)Log9.Past.RemoveAt(0);Log9.Future.Clear();displayHistory9?.Invoke();
  }
  string Undo9(bool redo){
   var a=redo?Log9.Future:Log9.Past;var b=redo?Log9.Past:Log9.Future;
   if(a.Count==0)return redo?"Nothing to redo.":"No recorded build edits.";
   var item=a[^1];var now=CaptureBuild();var result=RestoreBuild(item.Data);a.RemoveAt(a.Count-1);b.Add(new(item.Label,now));return result;
  }
  public bool HistoryTest101(){
   if(!OS.GetCmdlineUserArgs().Contains("--modtest"))return false;
   Log9.Past.Clear();Log9.Future.Clear();int start=hero.Attributes.Luck;
   for(int i=1;i<=25;i++){Remember9("test",CaptureBuild());hero.Attributes.Luck=start+i;}
   for(int i=24;i>=0;i--){Undo9(false);if(hero.Attributes.Luck!=start+i)return false;}
   for(int i=1;i<=25;i++){Undo9(true);if(hero.Attributes.Luck!=start+i)return false;}
   return Log9.Future.Count==0&&Log9.Past.Count==25;
  }
  void HistoryPanel9(Node p){
   Header(p,"BUILD HISTORY    /    LAST 25");
   Note(p,"Undo restores a full build snapshot including cultivation progress. It can rewind progress earned after that edit. Excludes items, money, world, relationships and cheat switches.");
   var bar=Row(p);ActionButton(bar,"Undo Last Build Edit",()=>Undo9(false));ActionButton(bar,"Redo Build Edit",()=>Undo9(true));
   var label=Add(p,Text(""));label.AutowrapMode=TextServer.AutowrapMode.WordSmart;
   Add(bar,Btn("Clear History",()=>{Log9.Past.Clear();Log9.Future.Clear();displayHistory9();}));
   displayHistory9=()=>{bar.GetChild<Button>(0).Disabled=Log9.Past.Count==0;bar.GetChild<Button>(1).Disabled=Log9.Future.Count==0;label.Text="Undo    "+string.Join("   ·   ",Log9.Past.AsEnumerable().Reverse().Select(x=>x.Label).DefaultIfEmpty("Empty"))+"\nRedo    "+string.Join("   ·   ",Log9.Future.AsEnumerable().Reverse().Select(x=>x.Label).DefaultIfEmpty("Empty"));};displayHistory9();
  }
  void Library9(Node p,OptionButton slot,Func<string> path){
   var title=Add(p,new LineEdit{PlaceholderText="Build name",MaxLength=40});
   var preview=Add(p,Text("","97d3bc"));preview.AutowrapMode=TextServer.AutowrapMode.WordSmart;
   string Key(int i)=>"Build-"+world.Seed+"-"+i;
   void Draw(){
    for(int i=0;i<slot.ItemCount;i++)slot.SetItemText(i,config.Names.GetValueOrDefault(Key(i),"Build "+(i+1)));
    title.Text=config.Names.GetValueOrDefault(Key(slot.Selected),"");
    if(!File.Exists(path())){preview.Text="Empty slot";return;}
    try{var d=JsonSerializer.Deserialize<Dictionary<string,JsonElement>>(File.ReadAllText(path()));var st=d["Cultivation"].Deserialize<CultivationState>(json);var a=d["Attributes"].Deserialize<Attr>(json);
     preview.Text=$"{st.Title}    •    {d["PhysiqueId"]}    •    {d["Bloodline"]}\n"+string.Join("   ",Attr.Names.Select(k=>k+" "+a.Get(k)));
    }catch{preview.Text="Could not preview this build.";}
   }
   slot.ItemSelected+=_=>Draw();Draw();
   ActionButton(p,"Save Build",()=>{File.WriteAllText(path(),CaptureBuild());config.Names[Key(slot.Selected)]=string.IsNullOrWhiteSpace(title.Text)?"Build "+(slot.Selected+1):title.Text.Trim();Store();Draw();return "Build saved.";},false);
   Risk(p,"Load Build",()=>File.Exists(path())?RestoreBuild(File.ReadAllText(path())):"Empty slot.");
   Go8(p,"Import or export character","Interface|Export Character");HistoryPanel9(p);
  }
 }
}
