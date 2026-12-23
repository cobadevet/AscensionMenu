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
  // Each page creates only its heading. Long forms live only while expanded.
  static readonly Dictionary<string,(string title,string terms,Action<Manager,Node> draw)> Sections107=new(){
   ["Bloodlines"]=("Custom Bloodline Creator","Combine bloodlines purity inheritance healing travel",(m,p)=>m.Design107(p,true)),
   ["Physiques"]=("Custom Physique Creator","Merge physique gifts lifespan template",(m,p)=>m.Design107(p,false)),
   ["Bulk Inventory"]=("Bulk Material Spawner","Add all materials grade element type refill supplies manuals",(m,p)=>m.Bulk107(p)),
   ["Equipment"]=("Advanced Forge","Masterpiece heaven tempered tool accessory poison pill blueprint",(m,p)=>m.Forge107(p)),
   ["Cultivation"]=("Enlightenment & Three Bodies","Grant enlightenment fill bottleneck advanced roads",(m,p)=>m.Progress107(p)),
   ["Golden Core"]=("Dharma Image","Dharma stage peak",(m,p)=>m.Image107(p)),
   ["Dao"]=("Insight rules","Instant insight speed devotion",(m,p)=>m.Insight107(p)),
   ["Skills"]=("Arts & profession rules","Stay Saint masterpiece tempering forget grade quality",(m,p)=>m.Arts107(p)),
   ["Combat"]=("Advanced combat rules","Never miss escape loot epiphany off-screen combat",(m,p)=>m.Fight107(p)),
   ["Inner World"]=("Land development","Fill lands balance wards veins devotion growth",(m,p)=>m.Lands107(p)),
   ["Events"]=("Rare events","Fate trigger chances ring hidden cave",(m,p)=>m.Events107(p)),
   ["Identity"]=("Titles, vows & destinies","Epithet difficulty wake dormant physique toxicity afflictions destiny",(m,p)=>m.Identity107(p)),
   ["Relationships"]=("Advanced bonds","Mutual opinion rival lover sworn enemies",(m,p)=>m.Bonds107(p)),
   ["NPCs"]=("Character target","Edit another character give items roots dao skills",(m,p)=>m.Npc107(p)),
   ["Sects"]=("Standing & exchanges","Face mandate contribution free trials",(m,p)=>m.Sect107(p)),
   ["Minigames"]=("Result mode","Assisted perfect result manual drills",(m,p)=>m.Mini107(p)),
   ["Interface"]=("Compatibility report","Diagnostics Meridian conflicts version",(m,p)=>m.Check107(p))
  };
  Button giftButton107;
  bool HasWorkshop107()=>tabs.GetTabControl(tabs.CurrentTab).GetChildren().OfType<CheckBox>().Any(x=>x.HasMeta("expand107")&&x.ButtonPressed);
  bool Available107(string name)=>name switch{"Sects"=>world.FactionOf(hero)!=null,"Inner World"=>hero.InnerWorld!=null,"Bloodlines" or "Physiques"=>!hero.IsGhost&&!hero.IsBeast,_=>true};
  static string Terms107(string n)=>Sections107.TryGetValue(n,out var x)?x.title+" "+x.terms:"";
  void Section107(string name,string query){
   if(!Sections107.TryGetValue(name,out var spec))return;
   var page=tabs.GetTabControl(tabs.CurrentTab);
   bool gifts=name=="Bloodlines"||name=="Physiques";
   var p=gifts?page:page.GetChildren().OfType<VBoxContainer>().FirstOrDefault();
   if(p==null)return;
   var open=p.GetChildren().OfType<CheckBox>().FirstOrDefault(z=>z.HasMeta("expand107"));
   if(open==null){
    open=Check(p,spec.title,false);open.SetMeta("expand107",true);
    open.TooltipText="Expand "+spec.title+" to edit "+name+".\n"+spec.terms;
    var box=Add(p,new VBoxContainer{Visible=false});
    p.MoveChild(open,0);
    if(gifts){var scroll=Add(p,new ScrollContainer{Visible=false,SizeFlagsVertical=Control.SizeFlags.ExpandFill,HorizontalScrollMode=ScrollContainer.ScrollMode.Disabled});box.Reparent(scroll,false);Grow(box);p.MoveChild(scroll,1);}
    else p.MoveChild(box,1);
    open.Toggled+=on=>{
     if(gifts){
      foreach(var child in p.GetChildren().OfType<Control>().Skip(1)){
       if(child==box.GetParent())child.Visible=on;
       else if(on){child.SetMeta("shown107",child.Visible);child.Visible=false;}
       else child.Visible=child.GetMeta("shown107",true).AsBool();
      }
      if(giftButton107!=null)giftButton107.Visible=!on;
     }
     box.Visible=on;Empty(box);if(!on)return;
     try{spec.draw(this,box);}catch(Exception ex){Empty(box);Note(box,"Unavailable here · "+ex.GetBaseException().Message);}
    };
   }
   bool available=Available107(name);open.Visible=!config.Available107||available;
   if(!available)open.TooltipText=name=="Sects"?"Join a sect or clan first.":name=="Inner World"?"Create an inner world first.":"Requires a living human body.";
   if(!open.Visible&&open.ButtonPressed)open.ButtonPressed=false;
   if(open.Visible&&query.Trim().Length>=3&&Terms107(name).Contains(query.Trim(),StringComparison.OrdinalIgnoreCase))open.ButtonPressed=true;
  }
  void Run107(Node p,string title,string help,Func<string> act){
   ActionButton(p,title,act);p.GetChild<Button>(-1).TooltipText=help;
  }
  static SpinBox Field107(Node p,string title,string id,double value,double low,double high,string help,double step=1){
   var b=Number(p,title,id,value,low,high,step);
   b.TooltipText=b.GetLineEdit().TooltipText=help+$"\n{low:g} – {high:g}";return b;
  }
  string Slot107(string name,int slot)=>System.IO.Path.Combine(Storage,name+"107-"+slot+".json");
  void Design107(Node p,bool blood){
   if(hero.IsBeast||hero.IsGhost){Note(p,"Requires a living human body.");return;}
   int index=0;var id=blood?"Line107":"Body107";var bodies=GameData.Physiques.Where(x=>x.Id!="ordinary").OrderBy(x=>x.Name).ToArray();
   var pool=Bloodlines.All.ToArray();
   var name=InputLine(p,"Name",hero.Surname+(blood?" Legacy":" Constitution"));name.Name=id+"Name";
   var source=Pick(p,"Merge from",blood?pool.Select(x=>x.Name):bodies.Select(x=>x.Name),0);
   var merge=Row(p);var used=new HashSet<string>();
   var values=Attr.Names.ToDictionary(n=>n,n=>Field107(p,n,id+n,0,0,9999,"Bonus to "+n+" at full strength."));
   SpinBox F(string k,double v=0,int max=10000)=>Field107(p,k,id+(index++),v,0,max,"Custom "+k+" for this "+(blood?"lineage.":"body."));
   var life=F("Extra years",0,100000);var rate=F("Cultivation bonus (%)",0,9900);
   var el=Pick(p,"Element",Enum.GetNames<Element>().Prepend("None"),0);
   var left=F(blood?"Healing bonus (%)":"Breakthrough bonus (%)");var right=F(blood?"Travel bonus (%)":"Tribulation bonus (%)");
   var power=blood?F("Art power (%)"):null;var purity=blood?F("Purity (%)",100,100):null;
   var dao=blood?Pick(p,"Dao",Enum.GetNames<DaoPath>().Prepend("None"),0):null;
   var insight=blood?F("Insight bonus (%)"):null;
   var inherited=blood?Pick(p,"Inherited physique",bodies.Select(x=>x.Name).Prepend("None"),0):null;
   var tags=new HashSet<string>();var gifts=bodies.SelectMany(x=>x.Tags).Where(Stacks.Positive).Distinct().Order().ToArray();
   if(!blood){var tag=Pick(p,"Special gift",gifts,0);Run107(p,"Include gift","Add this passive once to the draft.",()=>tags.Add(gifts[tag.Selected])?"Gift added.":"Already included.");}
   var preview=Add(p,Text("","a8dfc3"));preview.AutowrapMode=TextServer.AutowrapMode.WordSmart;
   string Preview()=>preview.Text=name.Text+" · "+string.Join(" / ",values.Where(k=>k.Value.Value>0).Select(k=>k.Key+" +"+k.Value.Value))+
    $" · Life +{life.Value} · Cultivation +{rate.Value}% · "+(blood?$"Healing +{left.Value}% · Travel +{right.Value}% · Arts +{power.Value}% · Insight +{insight.Value}%":$"Breakthrough +{left.Value}% · Tribulation +{right.Value}% · "+string.Join(", ",tags));
   void Fill(PhysiqueDef d){
    foreach(var k in values)k.Value.Value+=Math.Max(0,(int)typeof(PhysiqueDef).GetProperty(k.Key).GetValue(d));
    rate.Value+=Math.Max(0,(d.CultivationMultiplier-1)*100);life.Value+=d.LifespanYears;left.Value+=d.BreakthroughBonus*100;right.Value+=d.TribulationBonus*100;
    if(d.Affinity is Element e)el.Selected=Array.IndexOf(Enum.GetValues<Element>(),e)+1;
    tags.UnionWith(d.Tags.Where(Stacks.Positive));
   }
   void Blend(BloodlineDef d){
    foreach(var k in values)k.Value.Value+=d.Attributes.GetValueOrDefault(k.Key);
    life.Value+=d.Lifespan;left.Value+=(d.Healing-1)*100;right.Value+=(d.Travel-1)*100;power.Value+=d.ArtPower*100;insight.Value+=d.DaoInsight*100;
    if(d.ArtElement is Element e)el.Selected=Array.IndexOf(Enum.GetValues<Element>(),e)+1;
    if(d.Dao is DaoPath path)dao.Selected=Array.IndexOf(Enum.GetValues<DaoPath>(),path)+1;
   }
   Run107(merge,"Merge","Add the selected source's bonuses once. The latest element and Dao win.",()=>{
    if(blood){var d=pool[source.Selected];if(used.Add(d.Species))Blend(d);}else{var d=bodies[source.Selected];if(used.Add(d.Id))Fill(d);}Preview();return "Draft updated.";});
   Run107(merge,"Use current","Add primary bonuses from your current character once.",()=>{
    if(blood){var d=Bloodlines.Of(hero);if(d==null)return "No current lineage.";if(used.Add(d.Species))Blend(d);}
    else if(used.Add(hero.PhysiqueId))Fill(hero.BornPhysique);Preview();return "Draft updated.";});
   Run107(merge,"Clear draft","Clear all numeric bonuses and merged gifts.",()=>{foreach(var b in p.FindChildren("*","SpinBox",true,false).OfType<SpinBox>())b.Value=0;if(blood)purity.Value=100;foreach(var b in p.FindChildren("*","OptionButton",true,false).OfType<OptionButton>())b.Selected=0;used.Clear();tags.Clear();Preview();return "Cleared.";});
   Run107(p,"Preview bonuses","Review combined numbers before replacing your primary gift.",()=>{Preview();return "Draft only.";});
   Templates107(p,id,name,tags,()=>Preview(),used);
   Note(p,"Replaces your primary gift. Additional gifts stay active. Do not merge bonuses you already have active as extras. Reopen the editor after applying.");
   Run107(p,blood?"Found & equip bloodline":"Forge & equip physique","Apply this custom primary gift to the player. Save to a separate slot first.",()=>{
    var title=name.Text.Trim();if(title.Length==0)return "Enter a name.";
    Element? e=el.Selected==0?null:Enum.GetValues<Element>()[el.Selected-1];
    if(blood){
     if(pool.Any(d=>d.Name.Equals(title,StringComparison.OrdinalIgnoreCase)||d.Species.Equals(title,StringComparison.OrdinalIgnoreCase)))return "Choose a unique name.";
     if(used.Overlaps(hero.AscensionLines??[]))return "Remove matching additional bloodlines first.";
     var stats=values.ToDictionary(k=>k.Key,k=>(int)k.Value.Value);
     var line=new FoundedBloodline{Name=title,FounderId=hero.Id,FounderName=hero.FullName,Tier=Math.Max(1,(int)hero.Realm-3),Attributes=stats,Healing=1+left.Value/100,Travel=1+right.Value/100,Lifespan=(int)life.Value,ArtElement=e,CoreElement=e,ArtPower=power.Value/100,InheritedDao=dao.Selected>0?Enum.GetValues<DaoPath>()[dao.Selected-1]:null,InheritedDaoInsight=insight.Value/100,PhysiqueId=inherited.Selected>0?bodies[inherited.Selected-1].Id:null,CoreAttributes=stats.OrderByDescending(x=>x.Value).Select(x=>x.Key).Take(2).ToList(),Gift=title};
     var sync=typeof(Bloodlines).GetMethod("Recompute",BindingFlags.Static|BindingFlags.NonPublic);if(sync==null)return "Unavailable on this build.";
     hero.FoundedLine=line;hero.Bloodline=title;hero.BloodlinePurity=purity.Value;sync.Invoke(null,[hero]);
     Stacks.Rate107(hero,"Line growth",1+rate.Value/100);
    }else{
     if(used.Overlaps(hero.AscensionBodies??[]))return "Remove matching additional physiques first.";
     var d=new PhysiqueDef{Id="asc107-"+Guid.NewGuid().ToString("N"),Name=title,Rarity="Forged",Weight=0,LifespanYears=(int)life.Value,CultivationMultiplier=1+rate.Value/100,Affinity=e,BreakthroughBonus=left.Value/100,TribulationBonus=right.Value/100,Tags=tags.ToList()};
     foreach(var k in values)typeof(PhysiqueDef).GetProperty(k.Key).SetValue(d,(int)k.Value.Value);
     if(hero.AllPaths.Any(x=>d.Closes(x.Path)))return "This would close an active path.";
     var before=Stacks.Stats(hero.BornPhysique);var after=Stacks.Stats(d);var original=Attr.Names.Select(n=>hero.Attributes.Own(n)).ToArray();
     world.ForgedPhysiques=world.ForgedPhysiques.Append(d).ToList();Constitutions.Become(world,hero,d.Id);MethodTraits.Refresh(world,hero);
     for(int i=0;i<original.Length;i++)typeof(Attr).GetProperty(Attr.Names[i]).SetValue(hero.Attributes,Math.Max(1,original[i]+after[i]-before[i]));
     PhysiqueCompose.Discover(hero,d.Id);
    }
    Stacks.Recompute(hero);return title+" equipped. Reopen the menu.";
   });
  }
  sealed record Draft107(string Name,double[] Values,string[] Choices,string[] Gifts,string[] Sources);
  void Templates107(Node p,string id,LineEdit title,HashSet<string> gifts,Action refresh,HashSet<string> sources=null){
   var numbers=p.FindChildren("*","SpinBox",true,false).OfType<SpinBox>().ToArray();
   var choices=p.FindChildren("*","OptionButton",true,false).OfType<OptionButton>().ToArray();
   var row=Row(p);var slot=Pick(row,"Blueprint",new[]{"1","2","3","4"},0);
   string Path()=>Slot107(id,slot.Selected);
   Run107(row,"Save draft","Replace this blueprint slot with your current settings.",()=>{
    Atomic101(Path(),JsonSerializer.Serialize(new Draft107(title.Text,numbers.Select(b=>b.Value).ToArray(),choices.Select(b=>b.Text).ToArray(),gifts.ToArray(),sources?.ToArray()??[])));return "Blueprint saved.";});
   Run107(row,"Load draft","Restore fields without changing the character.",()=>{
    if(!File.Exists(Path()))return "Empty slot.";
    var d=JsonSerializer.Deserialize<Draft107>(File.ReadAllText(Path()));
    if(d.Values.Length!=numbers.Length||d.Choices.Length!=choices.Length)return "Blueprint format mismatch.";
    int[] indexes=choices.Select((b,i)=>Enumerable.Range(0,b.ItemCount).FirstOrDefault(k=>b.GetItemText(k)==d.Choices[i],-1)).ToArray();
    if(indexes.Contains(-1))return "Some choices are unavailable.";
    title.Text=d.Name;for(int i=0;i<numbers.Length;i++)numbers[i].Value=d.Values[i];for(int i=0;i<choices.Length;i++)choices[i].Selected=indexes[i];
    gifts.Clear();gifts.UnionWith(d.Gifts);sources?.Clear();sources?.UnionWith(d.Sources??[]);refresh();return "Draft loaded.";});
  }
 }
}
public static partial class Stacks {
 public static void Rate107(Character c,string name,double n){
  string prefix=name+" = ";var list=(c.ModFive??[]).Where(t=>!t.StartsWith(prefix)).ToList();
  if(Math.Abs(n-1)>.0001)list.Add(prefix+(int)Math.Round(n*100));c.ModFive=list.ToArray();
 }
}
