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
  void Lands107(Node p){
   var iw=hero.InnerWorld;if(iw==null){Note(p,"Create an inner world below, then reopen this section.");return;}
   InnerWorld.SettleLands(hero);
   var summary=Add(p,Text("","a8dfc3"));summary.AutowrapMode=TextServer.AutowrapMode.WordSmart;
   void Draw()=>summary.Text=$"{iw.Lands.Count} lands · balance {InnerWorld.Balance(iw):P0} · era {iw.Era:0.0} · devotion {iw.Devotion:0}";
   Draw();
   void Apply(int op){
    foreach(var l in iw.Lands){
     if(op is 0 or 1)Array.Fill(l.Phases,l.Phases.Average());
     if(op is 0 or 2)l.Ward=InnerWorld.MaxWard;
     if(op is 0 or 3)l.Vein=true;
     if(op is 0 or 4)l.Qi=InnerWorld.QiCap(iw,l);
     if(op is 0 or 5){l.Plants=100;l.Grazers=80;l.Hunters=40;}
     if(op is 0 or 6)l.People=(long)Math.Max(0,InnerWorld.PeopleCap(iw,l));
    }
    if(op is 0 or 7)iw.Devotion=100;
    if(op==8)iw.Era=Math.Floor(iw.Era)+1;
    if(op==9)InnerWorld.TendYear(world,hero);
    Draw();
   }
   var names=new[]{"Perfect inner world","Balance elements","Max wards","Open veins","Fill land Qi","Restore wildlife","Populate to capacity","Max devotion","Next era","Simulate one year"};
   var help=new[]{"Apply land improvements and full devotion together. The era stays unchanged.","Even out each land's phases while keeping its total.","Set all defensive wards to their natural cap.","Give every land a spiritual vein.","Set Qi to each land's own capacity.","Restore vegetation, grazers and predators together.","Replace each population with the number the land can support.","Set devotion to 100.","Advance the inner world to the next era.","Run a year of land development without advancing the outer world."};
   var mode=Pick(p,"Land action",names,0);mode.Name="LandOp107";var desc=Add(p,Text("","a8dfc3"));desc.AutowrapMode=TextServer.AutowrapMode.WordSmart;
   void Explain()=>mode.TooltipText=desc.Text=help[mode.Selected];mode.ItemSelected+=_=>Explain();Explain();
   Run107(p,"Apply to all lands","Run the displayed operation once for your inner world.",()=>{if(hero.InnerWorld!=iw)return "Reopen this section.";Apply(mode.Selected);return names[mode.Selected]+" applied.";});
   Mult107(p,"Inner Qi growth","Scale positive Qi gains during yearly tending.",10);
   Mult107(p,"Inner population","Scale population growth during yearly tending.",10);
   Mult107(p,"Inner era","Multiply positive era progress per year.",10);
   Switch(p,"Prevent land disasters","Suppress disasters during yearly tending of your own world.");
   Switch(p,"Free inner feeding","Retain materials used to feed or pour into your inner world.");
   var amount=Field107(p,"Qi per land","Pour107",100,1,1000000,"Add this much Qi to each land, without consuming an item.");
   Run107(p,"Contribute Qi","Add Qi directly to every land. Normal yearly changes can reduce the surplus.",()=>{foreach(var l in iw.Lands)l.Qi+=amount.Value;return "Qi contributed.";});
  }
  static readonly string[] EventsList107=("remnant_soul|cave|map_fragment|hidden_master|more:sword|more:tomb|more:star|more:glimpse|more:fake_senior|more:debt|more:betrothal|proposal|more:covetous|heirloom|more:letter|disciple_seeker|more:auction_rival|more:young_master|more:imposter|more:tribulation|more:furnace|more:cub|more:petition|more:hunt_call|more:righteous_hunt|more:heavenly_envoy|more:assassins|more:nether_fiend|demonic_offer|sect_intrigue|elder_defects|usurper").Split('|');
  void Events107(Node p){
   string Tag(string id)=>"Event107|"+id+"|";
   var modified=Check(p,"Modified events only",false);var panel=Add(p,new VBoxContainer());
   void Build(){
    Empty(panel);var ids=EventsList107.Where(id=>!modified.ButtonPressed||(hero.ModFive??[]).Any(t=>t.StartsWith(Tag(id)))).ToArray();
    if(ids.Length==0){Note(panel,"No adjusted chances.");return;}
    var keys=new[]{0,1,2,5,10,25,1000};
    string Label(string id)=>id switch{"remnant_soul"=>"A Voice in the Ring","cave"=>"Hidden Cave","more:sword"=>"The Talking Sword","more:star"=>"A Falling Star","more:master"=>"Hidden Master",_=>System.Globalization.CultureInfo.InvariantCulture.TextInfo.ToTitleCase(id.Replace("more:","").Replace('_',' '))};
    var ev=Pick(panel,"Event",ids.Select(Label),0);ev.Name="Event107";
    var odds=Pick(panel,"Occurrence",new[]{"Never","Normal","×2","×5","×10","×25","Always when eligible"},1);odds.Name="Odds107";
    var summary=Add(panel,Text("","a8dfc3"));summary.AutowrapMode=TextServer.AutowrapMode.WordSmart;
    void Draw(){
     int value=Stacks.Odds107(hero,ids[ev.Selected]);odds.Selected=Math.Max(0,Array.IndexOf(keys,value));
     summary.Text="Current rule · "+odds.Text+" · Relative weight among eligible encounters. Forced events keep priority.";
    }
    ev.ItemSelected+=_=>Draw();Draw();
    string Save(int n){
     string prefix=Tag(ids[ev.Selected]);var list=(hero.ModFive??[]).Where(x=>!x.StartsWith(prefix)).ToList();if(n!=1)list.Add(prefix+n);hero.ModFive=list.ToArray();Draw();return "Event rule saved.";}
    var row=Row(panel);
    Run107(row,"Set odds","Change relative selection weight. Always takes priority when the event is eligible.",()=>Save(keys[odds.Selected]));
    Run107(row,"Reset odds","Return the selected event to its normal weight.",()=>Save(1));
    Run107(panel,"Trigger eligible event","Request this event through the game's encounter checks. Earlier story events take priority.",()=>{
     if(world.PendingEvent!=null||world.BusyDepth>0)return "Finish the active event or activity first.";
     if(hero.ModQuiet)return "Resume random player events first.";
     try{Stacks.Request107=ids[ev.Selected];EventCatalog.MaybeTrigger(world,hero,false,Activity.Busy);}
     finally{Stacks.Request107=null;}
     if(world.PendingEvent==null)return "Unavailable here. Check location, story progress and prerequisites.";
     Callable.From(()=>{close();game.GetType().GetMethod("AfterAction",Flags|BindingFlags.Public,null,Type.EmptyTypes,null)?.Invoke(game,null);}).CallDeferred();
     return "Opening encounter.";
    });
   }
   modified.Toggled+=_=>Build();Build();
  }
 }
}
public static partial class Stacks {
 [ThreadStatic] internal static string Request107;
 public static int Odds107(Character c,string id){
  string prefix="Event107|"+id+"|";
  foreach(string t in c.ModFive??[])if(t.StartsWith(prefix,StringComparison.Ordinal)&&int.TryParse(t.AsSpan(prefix.Length),out int v))return v;
  return 1;
 }
 public static bool Roll107(Rng rng,double chance,List<(string Id,double Weight)> options,Character c){
  if(Request107!=null){
   var id=Request107;options.RemoveAll(x=>x.Id!=id);return options.Count>0;
  }
  if(c.ModFive==null||!Array.Exists(c.ModFive,t=>t.StartsWith("Event107|",StringComparison.Ordinal)))return rng.Chance(chance);
  for(int i=options.Count-1;i>=0;i--){
   var entry=options[i];int n=Odds107(c,entry.Id);if(n==1)continue;
   if(n==1000){options.Clear();options.Add(entry);return true;}
   if(n==0)options.RemoveAt(i);else options[i]=(entry.Id,entry.Weight*n);
  }
  return rng.Chance(chance);
 }
 [ThreadStatic] static (InnerWorldState iw,double era,double qi,double people,double pace,bool protect,(double qi,long pop)[] values)? land107;
 public static void BeforeLand107(World w,Character c){
  land107=null;if(c.InnerWorld is not {} iw||c.ModFive==null||!w.IsPlayer(c))return;
  double qi=SixValue(c,"Inner Qi growth"),people=SixValue(c,"Inner population"),pace=SixValue(c,"Inner era");bool protect=Has(c,"Prevent land disasters");
  if(qi==1&&people==1&&pace==1&&!protect)return;
  land107=(iw,iw.Era,qi,people,pace,protect,iw.Lands.Select(l=>(l.Qi,l.People)).ToArray());
 }
 public static double Disaster107(double probability,InnerWorldState iw)=>land107 is {} a&&a.iw==iw&&a.protect?0:probability;
 public static void AfterLand107(World w,Character c){
  if(land107 is not {} a)return;land107=null;if(c.InnerWorld!=a.iw)return;
  var iw=a.iw;if(iw.Era>a.era)iw.Era=a.era+(iw.Era-a.era)*a.pace;
  for(int i=0;i<Math.Min(iw.Lands.Count,a.values.Length);i++){
   var old=a.values[i];var l=iw.Lands[i];
   if(a.qi!=1&&l.Qi>old.qi)l.Qi=Math.Max(old.qi,Math.Min(InnerWorld.QiCap(iw,l),old.qi+(l.Qi-old.qi)*a.qi));
   if(a.people!=1&&l.People>old.pop)l.People=Math.Max(old.pop,(long)Math.Min(InnerWorld.PeopleCap(iw,l),old.pop+(l.People-old.pop)*a.people));
  }
 }
 public static Item Feed107(World w,List<Item> bag,Item item,int n)=>w.Player is {} c&&c.Inventory==bag&&Has(c,"Free inner feeding")&&item.Kind==ItemKind.Material?item.CloneUnits(Math.Min(item.Count,n)):Inventory.Take(w,bag,item,n);
}
