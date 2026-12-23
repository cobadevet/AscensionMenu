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
public static partial class Stacks {
 public static int Opinion102(Character toward,int delta){
  if(delta<=0||toward?.ModFive==null)return delta;
  double rate=SixValue(toward,"Relationship gain");
  return rate==1?delta:(int)Math.Clamp(Math.Round(delta*rate),0,1000);
 }
 public static double Dharma102(Character c,double xp)=>xp>0?xp*SixValue(c,"Dharma XP"):xp;
 public static double Weapon102(Character c,double months)=>months>0?months*SixValue(c,"Weapon training"):months;
 public static Item Output102(Item item,Character c){
  if(item!=null&&Has(c,"Perfect craft quality"))item.Quality=1;
  if(c?.ModFive==null||item==null||!item.Stackable||item.Masterpiece||item.Equippable||item.Count<1)return item;
  var rate=SixValue(c,"Crafting output");
  if(rate!=1&&item.Count<=99999)item.Count=(int)Math.Clamp(Math.Round(item.Count*rate),1,99999);
  return item;
 }
 public static bool Freeze102(Character c)=>Has(c,"Sustain pill buffs");
 public static int PillSpend102(int months,Character c)=>Freeze102(c)?0:months;
 static void Maintain102(World w,Character c){
  if(!c.ModFreezeAge)foreach(var tag in c.ModFive)
   if(tag.StartsWith("Keep age #",StringComparison.Ordinal)&&int.TryParse(tag.AsSpan(10),out var id)&&w.Find(id) is Character n&&n!=c&&n.Alive)n.BirthDate=n.BirthDate.AddMonths(1);
 
 }
}
public sealed partial class Editor {
 internal static bool FavoriteShield102(World w,Character n)=>w.Player is Character c&&Stacks.Has(c,"Protect favorite NPCs")&&config.People.TryGetValue(w.Seed+"-"+c.Id,out var people)&&people?.Contains(n.Id)==true;
 static VBoxContainer Fold102(Node p,string caption){
  var toggle=Check(p,caption,false);
  var panel=Add(p,new VBoxContainer{Visible=false});
  toggle.Toggled+=on=>panel.Visible=on;
  toggle.TooltipText=Explain106(caption)??("Show or hide "+caption+".");
  return panel;
 }
 sealed partial class Manager {
  string Destination102(string key){
   if(key=="Supply maintenance")return "Bulk Inventory";
   if(key.StartsWith("Event107|"))return "Events";
   if(key is "Never miss" or "Guaranteed escape" or "Full robbery loot" or "Win simulated battles" or "Battle epiphany" or "Prevent enemy escape" or "Refresh quick actions")return "Combat";
   if(key.StartsWith("Keep age #"))return "NPCs";
   if(key.StartsWith("Gather x"))return "World Editor";
   if(key.StartsWith("Auto ")||key.StartsWith("Minimum #")||key.StartsWith("Lock ")||key is "Protect favorite NPCs" or "Care for Favorites" or "Maintain Lifespan" or "Pause Automation")return "Automation";
   if(key is Stacks.Tolerance105 or Stacks.Toxin105 or "Sustain pill buffs" or "Immortal" or "Qi" or "Damage shield")return "Character";
   if(key is "Damage" or "Speed" or "Defense" or "Dodge" or "Crit" or "Slay" or "Recharge" or "Win")return "Combat";
   if(key=="Cultivation speed")return "Cultivation";
   var term=key.Split(" = ")[0];
   if(term is "Ledger income" or "Profession XP" or "Combat material loot" or "Art learning" or "Recovery" or "Craft quality" or "Damage taken" or "Breakthrough chance" or "Travel speed" or "Material discovery" or "Crafting speed" or "Relationship gain" or "Dharma XP" or "Weapon training" or "Crafting output")return "Automation";
   return groups.SelectMany(g=>g.pages.Split('|')).FirstOrDefault(n=>n.Length>0&&n!="Active Cheats"&&SearchCatalog.Terms(n).Contains(term,StringComparison.OrdinalIgnoreCase));
  }
  public void HistoryKey102(bool redo){
   if(SaveSystem.WritingOut||world.Player!=hero||!hero.Alive)return;
   try{BeforeEdit();Status.Text=Undo9(redo);displayHistory9?.Invoke();CountFive();Refresh();}
   catch(Exception ex){Status.Text=ex.Message;}
  }
  void Conditions102(Node page){
   var box=Fold102(page,"Status effects and recovery");
   var status=Add(box,Text("","94c9ba"));status.AutowrapMode=TextServer.AutowrapMode.WordSmart;
   void Draw(){
    var items=new List<string>();
    if(hero.ImmortalPillMonths>0)items.Add("Immortal pill · "+hero.ImmortalPillMonths+" mo");
    if(hero.InsightPillMonths>0)items.Add("Insight pill · "+hero.InsightPillMonths+" mo");
    if(hero.EnlightenedCultivationMonths>0)items.Add("Cultivation enlightenment · "+hero.EnlightenedCultivationMonths+" mo");
    if(hero.Body.Bleeding>0)items.Add("Bleeding");
    if(hero.Body.Blood<100)items.Add("Blood loss");
    if(hero.Body.IsInjured)items.Add("Injuries");
    status.Text=items.Count==0?"No tracked conditions":string.Join("   •   ",items);
   }
   Draw();box.VisibilityChanged+=()=>{if(box.IsVisibleInTree())Draw();};
   Pills105(page);
   var pick=Pick(box,"Recovery",new[]{"Bleeding","Blood loss","Injuries","All three"},0);
   ActionButton(box,"Treat Selected",()=>{
    if(pick.Selected is 0 or 3)hero.Body.Bleeding=0;
    if(pick.Selected is 1 or 3)hero.Body.Blood=100;
    if(pick.Selected is 2 or 3)hero.Body.Heal(10000);
    Draw();return "Treatment applied.";
   });
  }
  void Help102(Node p){
   var box=Fold102(p,"Controls and keyboard shortcuts");
   Note(box,"F1   Point-buy editor\nInsert   Main menu   ·   "+(config.ShiftQuick?"Shift + F2":"F2")+"   Quick Menu\nCtrl + F   Search   ·   Enter   Open result\nCtrl + Z / Y   Undo / redo supported edits outside text fields\nRight-click   Pin to Home   ·   Shift + right-click   Add to Quick Menu");
   foreach(var (id,key) in config.CustomKeys)if(id>0&&id<Actions9.Length)Note(box,key+"   "+Actions9[id]);
   foreach(var (key,id) in config.Shortcuts)if(id>0&&id<Actions9.Length)Note(box,((config.Modifier&2)>0?"Ctrl + ":"")+((config.Modifier&1)>0?"Shift + ":"")+((config.Modifier&4)>0?"Alt + ":"")+key+"   "+Actions9[id]);
   Risk(box,"Reset Menu Layout",()=>{config.X=config.Y=0;config.Layout=0;config.Compact=false;config.Width=1080;config.Font=17;config.QuickX=config.QuickY=0;config.Remember=false;config.Expanded=false;config.Start="Overview";Store();close();return "Layout restored.";});
  }
  string Diff102(Profile9 pr){
   static IEnumerable<string> Values(Profile9 p){
    foreach(var s in p.Flags.Concat(p.Tags))yield return s;
    if(p.Shield)yield return "Shield";if(p.Bones)yield return "Bones";if(p.Organs)yield return "Organs";
    string[] names=["Damage","Defense","Speed","Cultivation","Production","Projection","Share"];
    for(int i=0;i<7;i++)yield return names[i]+" "+p.Rates[i].ToString("0.##");
   }
   var a=Values(Current10()).ToHashSet();var b=Values(pr).ToHashSet();
   return string.Join("   •   ",b.Except(a).Select(s=>"+ "+s).Concat(a.Except(b).Select(s=>"− "+s)).DefaultIfEmpty("Matches current overrides"));
  }
 }
}