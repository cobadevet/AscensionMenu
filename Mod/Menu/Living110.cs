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
 static readonly System.Runtime.CompilerServices.ConditionalWeakTable<object,SpinBox> starts110=new();
 public static void PlantStart110(object screen){
  var box=(VBoxContainer)screen.GetType().GetField("plantOptions",Flags).GetValue(screen);
  var field=screen.GetType().GetField("plantGift",Flags);
  var row=Add(box,new HFlowContainer());row.Name="Plant110";
  var gifts=Enum.GetValues<PlantGift>();
  var gift=Add(row,new OptionButton{TooltipText="Choose your first gift without replaying the three seasons."});
  foreach(var g in gifts)gift.AddItem(g==PlantGift.None?"No gift":PlantPlay.GiftName(g));
  gift.Selected=Array.IndexOf(gifts,(PlantGift)field.GetValue(screen));
  gift.ItemSelected+=i=>{field.SetValue(screen,gifts[i]);screen.GetType().GetMethod("FillPlant",Flags).Invoke(screen,null);};
  Add(row,Text("Herb years"));
  starts110.TryGetValue(screen,out var old);
  var years=Add(row,new SpinBox{MinValue=0,MaxValue=10000000,Value=GodotObject.IsInstanceValid(old)?old.Value:0,TooltipText="Zero keeps the natural starting age. Growth marks are processed by the game."});
  starts110.Remove(screen);starts110.Add(screen,years);
 }
 static void Begin110(object screen){
  if(!starts110.TryGetValue(screen,out var years)||!GodotObject.IsInstanceValid(years)||years.Value<=0)return;
  var c=(Character)screen.GetType().GetField("current",Flags).GetValue(screen);
  if(c?.Plant!=null)c.Plant.Age=years.Value;
 }
 sealed class GardenOptions{public double Speed=1;public bool Limit,Hide,Safe,Shield,Roots;public int Depth;}
 static readonly System.Runtime.CompilerServices.ConditionalWeakTable<Character,GardenOptions> gardens=new();
 public static double Growth110(double x,World w,Character c){
  if(x<=0||c!=w.Player||!gardens.TryGetValue(c,out var o))return x;
  return x*o.Speed*(o.Limit&&c.Plant?.Age>=PlantPlay.Holds(c.Realm)?10:1);
 }
 public static double Scent110(double x,World w,Character c)=>c==w.Player&&gardens.TryGetValue(c,out var o)&&o.Hide?0:x;
 public static double Hunt110(double x,World w,Character c)=>c==w.Player&&gardens.TryGetValue(c,out var o)&&o.Safe?0:x;
 public static bool Shield110(World w,Character c)=>c==w.Player&&gardens.TryGetValue(c,out var o)&&o.Shield;
 sealed partial class Manager {
  void Garden110(Node p){
   var a=hero.Plant;var o=gardens.GetOrCreateValue(hero);
   Header(p,"SPIRITUAL PLANT");
   Note(p,$"{PlantPlay.KindName(hero)} · {PlantPlay.DaoOf(hero)} · {a.Age:0.0} herb years · {Plants.GrowthPerMonth(world,hero):0.00}/mo · depth {PlantPlay.Depth(world,hero)}");
   More104(p,"Growth & roots",b=>{
    var age=Number(b,"Herb years","HerbAge110",a.Age,0,10000000);
    var fruit=Number(b,"Fruit","Fruit110",a.Fruit,0,999);
    var gift=EnumField(b,"First gift",a.Gift);
    ActionButton(b,"Apply Plant Growth",()=>{a.Age=age.Value;a.Fruit=(int)fruit.Value;a.Gift=gift();return "Growth updated. Existing marks are retained.";});
    ActionButton(b,"Reach Next Age Mark",()=>{if(a.Marks>=PlantPlay.Marks.Length)return "All marks reached.";a.Age=Math.Max(a.Age,PlantPlay.Marks[a.Marks]);return "Advance a month to resolve the mark.";});
    ActionButton(b,"Max Root Depth",()=>{if(!a.Rooted)return "Root first.";a.RootedOn=world.Date.TotalMonths-2400;return "Roots fully established.";});
    ActionButton(b,"Feed Roots for Ten Years",()=>{a.FedUntil=Math.Max(a.FedUntil,world.Date.TotalMonths+120);return "Root feeding extended.";});
    if(world.Abodes.TryGetValue(a.RootPlace,out var soil)){
     var fertility=Number(b,"Spirit soil","Soil110",soil.SpiritSoil,0,100);
     ActionButton(b,"Set Soil Fertility",()=>{soil.SpiritSoil=fertility.Value;return "Garden soil updated.";});
    }
    Native108(b,"Uproot",()=>Plants.CannotUproot(world,hero),()=>{o.Depth=world.Date.TotalMonths-a.RootedOn;return Plants.Uproot(world,hero);},true);
    Native108(b,"Root Here",()=>Plants.CannotRoot(world,hero),()=>{var msg=Plants.Root(world,hero);if(o.Roots&&a.Rooted&&o.Depth>0)a.RootedOn=world.Date.TotalMonths-o.Depth;return msg;},true);
   });
   More104(p,"Plant survival",b=>{
    Note(b,"Session options last until this character is reloaded. They never affect wild plants.");
    var rate=Number(b,"Growth multiplier","Speed110",o.Speed,0,100,.1);
    rate.ValueChanged+=v=>o.Speed=v;
    void Flag(string text,bool val,Action<bool> set,string hint){var cb=Check(b,text,val);cb.TooltipText=hint;cb.Toggled+=x=>set(x);}
    Flag("Ignore age slowdown",o.Limit,x=>o.Limit=x,"Remove the tenfold slowdown at the realm age threshold.");
    Flag("Keep root depth",o.Roots,x=>o.Roots=x,"Use Uproot and Root Here in this menu to preserve depth.");
    Flag("Suppress scent",o.Hide,x=>o.Hide=x,"Reduce your scent to zero for plant hunters.");
    Flag("Prevent annual hunts",o.Safe,x=>o.Safe=x,"Stop new yearly hunts. Existing events continue.");
    Flag("Prevent plant injury",o.Shield,x=>o.Shield=x,"Block injury through the plant damage system. Does not stop direct felling.");
    ActionButton(b,"Restore True Body",()=>{a.BodyHurt=0;a.Suspicion=0;a.Stirred=0;return "Body hurt, suspicion and disturbance cleared.";});
    if(a.Silent)ActionButton(b,"End Plant Recovery",()=>{a.SilentUntil=world.Date.TotalMonths;return "Recovery due on the next tick.";});
    if(!a.Parted&&!a.Silent&&!a.Cut&&a.Rooted&&a.RootPlace==hero.LocationId)
     Risk(b,"Start Spirit Walking",()=>{
      if(hero.Plant!=a||a.Parted||a.Cut||a.Silent||!a.Rooted||a.RootPlace!=hero.LocationId||world.PendingEvent!=null)return "Return to an intact rooted body first.";
      typeof(Plants).GetMethod("Part",BindingFlags.NonPublic|BindingFlags.Static).Invoke(null,new object[]{world,hero});
      close();return "Spirit released. Your true body remains here.";
     });
    if(!PlantPlay.IsTree(hero)&&!a.Silent&&!a.Cut){
     var form=EnumField(b,"Override shape",PlantShape.Bird);
     Risk(b,"Set Herb Shape",()=>{if(a.Parted||form()==PlantShape.None)return "Choose a small shape before spirit walking.";a.Shape=form();return "Small shape set.";});
    }
    Native108(b,"Set Rebirth Seed",()=>Plants.CannotSetSeed(world,hero),()=>Plants.SetSeed(world,hero));
    Native108(b,"Root Cutting",()=>Plants.CannotSetCutting(world,hero),()=>Plants.SetCutting(world,hero),true);
    Native108(b,"Ward True Body",()=>Plants.CannotWard(world,hero),()=>Plants.Ward(world,hero));
    var shape=EnumField(b,"Small shape",PlantShape.Rabbit);
    Native108(b,"Choose Small Shape",()=>Plants.CannotChooseShape(world,hero),()=>shape()==PlantShape.None?"Select a shape.":Plants.ChooseShape(world,hero,shape()),true);
    Native108(b,"Take Human Form",()=>Plants.CannotTakeHumanForm(world,hero),()=>Plants.TakeHumanForm(world,hero),true);
   });
  }
  void Edge110(Node p){
   More104(p,"NPC difficulty",b=>{
    Note(b,"Affects all NPCs including allies, but not beasts or your character.");
    var original=world.PeopleEdge?.Copy();
    var e=original?.Copy()??new EdgeSettings();
    var edits=PeopleEdge.Parts.Select((x,i)=>Number(b,x.Name,"Edge110"+i,x.Get(e),0,x.Most,x.Step)).ToArray();
    foreach(var preset in PeopleEdge.Presets)Add(b,Btn(preset.Name,()=>{for(int i=0;i<edits.Length;i++)edits[i].Value=PeopleEdge.Parts[i].Get(preset.Edge);})).TooltipText=preset.Words;
    ActionButton(b,"Apply NPC Difficulty",()=>{for(int i=0;i<edits.Length;i++)PeopleEdge.Parts[i].Set(e,(int)edits[i].Value);world.PeopleEdge=PeopleEdge.Settle(e);return "World difficulty updated.";});
    ActionButton(b,"Restore Previous Difficulty",()=>{
     world.PeopleEdge=original?.Copy();
     for(int i=0;i<edits.Length;i++)edits[i].Value=original==null?0:PeopleEdge.Parts[i].Get(original);
     return "Restored the settings from when this section opened.";
    });
   });
  }

  void Art110(Node p,Func<Technique> pick){
   More104(p,"Traits, moves & scriptures",b=>{
    var t=Require(pick());
    Note(b,t.Name+" · Changes affect all holders. Reopen this section after changing selection.");
    void Edit(string name,Func<string> action)=>Risk(b,name,()=>{
     if(pick()!=t||!world.Techniques.ContainsKey(t.Id))return "Reopen this section for the selected art.";
     string result=action();TechniqueForge.Redescribe(t);MethodTraits.Refresh(world,hero);return result;
    });
    if(t.Kind==TechniqueKind.Method){
     Edit("Convert to Demonic Method",()=>{t.Demonic=true;return "Demonic traits enabled.";});
     Edit("Purify Method",()=>{t.MethodTraits.RemoveAll(x=>MethodTraits.IsDemonicOnly(x.Kind));t.Demonic=false;return "Demonic traits removed.";});
     var kind=EnumField(b,"Trait",MethodTraitKind.Strength);
     var power=Number(b,"Trait strength (%)","Trait110",100,1,150);
     Edit("Set Method Trait",()=>{if(MethodTraits.IsDemonicOnly(kind())&&!t.Demonic)return "Convert to a demonic method first.";var x=t.MethodTraits.FirstOrDefault(x=>x.Kind==kind());if(x==null){x=new MethodTrait{Kind=kind()};t.MethodTraits.Add(x);}x.Roll=power.Value/100;return "Trait updated.";});
     Edit("Remove Method Trait",()=>{t.MethodTraits.RemoveAll(x=>x.Kind==kind());return "Trait removed.";});
     Edit("Perfect Existing Traits",()=>{foreach(var x in t.MethodTraits)x.Roll=1.5;return "Trait rolls set to 150%.";});
    }
    if(t.Kind==TechniqueKind.Craft&&t.Profession is Profession prof){
     var arts=CraftArts.For(prof).Where(k=>k!=CraftArtKind.None).ToArray();
     if(arts.Length>0){
      var art=Pick(b,"Scripture art",arts.Select(x=>Words(x)),Array.IndexOf(arts,t.CraftArt??CraftArtKind.None));
      var roll=Number(b,"Art strength (%)","Craft110",100,1,150);
      var skill=Number(b,"Craft bonus","Skill110",t.CraftBonus,0,100);
      Edit("Apply Scripture",()=>{var k=arts[art.Selected];if(k!=t.CraftArt){t.CraftArtRests=null;t.CraftArtForged=false;}t.CraftArt=k;t.CraftArtRoll=roll.Value/100;t.CraftBonus=skill.Value;return CraftArts.Describe(t);});
     }
    }
    if(t.Moves is {Count:>0} moves){
     var move=Pick(b,"Move",moves.Select(x=>x.Name),0);
     var trait=EnumField(b,"Effect",moves[0].Trait);
     var concept=EnumField(b,"Concept",moves[0].Concept??default(ConceptId));
     var effect=Check(b,"Replace effect",false);var use=Check(b,"Replace concept",false);
     var power=Number(b,"Move power","Power110",moves[0].Power,0,1000);
     var acc=Number(b,"Accuracy","Acc110",moves[0].Accuracy,0,100);
     move.ItemSelected+=i=>{power.Value=moves[(int)i].Power;acc.Value=moves[(int)i].Accuracy;};
     Edit("Apply Selected Move",()=>{var x=moves[move.Selected];x.Power=power.Value;x.Accuracy=acc.Value;if(effect.ButtonPressed)x.Trait=trait();if(use.ButtonPressed)x.Concept=concept();return "Move updated.";});
    }
    var codes=ArtDaos.CodesOf(t);
    if(codes.Count>=2){
     var nums=codes.Select((d,i)=>Number(b,"Dao "+(i+1)+" weight","Share110"+i,Math.Max(1,(t.DaoShares?.ElementAtOrDefault(i)??1d/codes.Count)*100),1,100)).ToArray();
     Note(b,"Relative weights are normalized to 100%. Each Dao needs at least 10%.");
     Edit("Distribute Dao Weights",()=>{
      var sum=nums.Sum(x=>x.Value);var shares=nums.Select(x=>x.Value/sum).ToArray();
      var reason=ArtDaos.Uneven(shares,ArtDaos.CodesOf(t).Count);
      if(reason!=null)return reason;
      t.DaoShares=ArtDaos.Kept(shares);return "Dao weights updated.";
     });
    }
    if(t.Kind!=TechniqueKind.Method&&t.Kind!=TechniqueKind.Craft&&t.Moves is not {Count:>0}&&codes.Count<2)Note(b,"Choose a method, craft scripture, multi-Dao art or art with named moves.");
   });
  }
  void War110(Node p){
   More104(p,"War score & peace",b=>{
    var ban=Check(b,"Prevent new wars between peoples",world.NoPeopleWars);
    ban.Toggled+=v=>world.NoPeopleWars=v;
    ActionButton(b,"Reset People War Cooldowns",()=>{world.PeopleWarEnds.Clear();return "Interracial war cooldowns reset.";});
    var wars=world.WarCourses.Where(x=>WarCourses.Sides(world,x)!=null).ToArray();
    if(wars.Length==0){Note(b,"No active house wars.");return;}
    var war=Pick(b,"War",wars.Select(x=>WarCourses.House(world,x,x.A).Name+" vs "+WarCourses.House(world,x,x.B).Name),0);
    var score=Number(b,"Score for first side","Score110",wars[0].Score,-100,100);
    var wa=Number(b,"First side weariness","WearyA110",wars[0].ForA.Weary,0,100);
    var wb=Number(b,"Second side weariness","WearyB110",wars[0].ForB.Weary,0,100);
    war.ItemSelected+=i=>{var w=wars[(int)i];score.Value=w.Score;wa.Value=w.ForA.Weary;wb.Value=w.ForB.Weary;};
    Risk(b,"Apply War Balance",()=>{var w=wars[war.Selected];if(!world.WarCourses.Contains(w))return "War ended.";w.Score=score.Value;w.ForA.Weary=wa.Value;w.ForB.Weary=wb.Value;return "War balance changed.";});
    void Victory(bool first){
     score.Value=first?100:-100;wa.Value=first?0:100;wb.Value=first?100:0;
    }
    Add(b,Btn("Favor First Side",()=>Victory(true))).TooltipText="Preview maximum score and enemy exhaustion. Apply War Balance to commit.";
    Add(b,Btn("Favor Second Side",()=>Victory(false))).TooltipText="Preview maximum score and enemy exhaustion. Apply War Balance to commit.";
    var second=Check(b,"Negotiate for second side",false);
    var demand=Check(b,"Demand a concession",false);var term=EnumField(b,"Peace term",default(PeaceTerm));
    Risk(b,"Force Surrender",()=>{
     var w=wars[war.Selected];if(!world.WarCourses.Contains(w)||WarCourses.Sides(world,w) is not {} pair)return "War ended.";
     var us=second.ButtonPressed?pair.B:pair.A;var them=second.ButtonPressed?pair.A:pair.B;
     if(!WarPeace.Terms(w.Realms).Contains(term()))return "Select a valid concession for the winner.";
     var why=WarPeace.CannotGive(world,them,us,term());if(why!=null)return why;
     return WarPeace.Make(world,us,them,[term()],[]);
    });
    Risk(b,"Negotiate Peace",()=>{var w=wars[war.Selected];if(!world.WarCourses.Contains(w)||WarCourses.Sides(world,w) is not {} pair)return "War ended.";
     var us=second.ButtonPressed?pair.B:pair.A;var them=second.ButtonPressed?pair.A:pair.B;
     if(demand.ButtonPressed&&!WarPeace.Terms(w.Realms).Contains(term()))return "Term unavailable for this type of war.";
     PeaceTerm[] ask=demand.ButtonPressed?[term()]:[];
     return WarPeace.Refuses(world,us,them,ask,[])??WarPeace.Make(world,us,them,ask,[]);
    });
   });
   More104(p,"Council & stability",b=>{
    if(hero.FactionId is int id&&world.Factions.TryGetValue(id,out var house)){
     Note(b,house.Name+" · "+(house.Camps?.Count??0)+" camps");
     if(house.Camps is {Count:>0} camps){
      var camp=Pick(b,"Camp",camps.Select(x=>world.Find(x.HeadId)?.FullName??"Camp #"+x.HeadId),0);
      var weight=Number(b,"Camp strength (%)","Camp110",100,0,100);
      Risk(b,"Scale Camp Strength",()=>{
       if(house.Camps!=camps||camp.Selected<0||camp.Selected>=camps.Count)return "Reopen the council section.";
       camps[camp.Selected].Strength*=weight.Value/100;return "Current camp strength reduced. Annual changes still apply.";
      });
     }
     ActionButton(b,"Reset House Council Year",()=>{house.CouncilYear=world.Date.Year-1;return "Year requirement reset.";});
     var favour=Number(b,"House favour","Favor110",house.Favour,0,100);
     ActionButton(b,"Set House Favour",()=>{house.Favour=(int)favour.Value;return "Favour set.";});
    }
    if(hero.Mission is {} task){
     Note(b,"Active mission · "+task.Name);
     Risk(b,"Complete Active Mission",()=>{
      if(hero.Mission!=task||world.PendingEvent!=null)return "Mission changed or an event is pending.";
      return (string)typeof(MissionsAfield).GetMethod("Complete",BindingFlags.NonPublic|BindingFlags.Static).Invoke(null,new object[]{world,hero,task});
     });
    }
    var kingdoms=world.Kingdoms.ToArray();
    if(kingdoms.Length>0){
     var realm=Pick(b,"Kingdom",kingdoms.Select(x=>x.Name),0);
     var stability=Number(b,"Stability","Stability110",kingdoms[0].Stability,0,100);
     realm.ItemSelected+=i=>stability.Value=kingdoms[(int)i].Stability;
     ActionButton(b,"Set Kingdom Stability",()=>{kingdoms[realm.Selected].Stability=stability.Value;return "Kingdom stability set.";});
    }
    foreach(var session in world.Councils.Where(x=>x.Options.Count>0&&Councils.House(world,x)!=null)){
     var h=Councils.House(world,session);
     More104(b,h.Name+" · "+Words(session.Question),v=>{
      var options=session.Options.ToArray();var target=Pick(v,"Support",options.Select(x=>Councils.OptionName(world,session,x)),0);
      var voices=Councils.Voices(world,session).Where(x=>x.Who!=null&&!x.Player).ToArray();
      if(voices.Length==0)return;
      Risk(v,"Rally All Voters",()=>{
       if(!world.Councils.Contains(session))return "Council ended.";
       foreach(var voice in voices){
        session.Sways.RemoveAll(x=>x.VoterId==voice.Who.Id);
        session.Sways.Add(new CouncilSway{VoterId=voice.Who.Id,Option=options[target.Selected],Way=SwayWay.Talk,By=100});
       }
       return "All non-player voters influenced. The council still resolves on its scheduled date.";
      });
      var who=Pick(v,"Voter",voices.Select(x=>x.Name),0);
      var strength=Number(v,"Influence","Influence110",10,0,100);
      Risk(v,"Set Voter Support",()=>{if(!world.Councils.Contains(session))return "Council ended.";var voter=voices[who.Selected].Who.Id;
       session.Sways.RemoveAll(x=>x.VoterId==voter);if(strength.Value>0)session.Sways.Add(new CouncilSway{VoterId=voter,Option=options[target.Selected],Way=SwayWay.Talk,By=strength.Value});return "Vote influence updated.";});
     });
    }
   });
  }
  void Rival110(Node fields,Character c){
   if(c==hero||!c.Alive)return;
   More104(fields,"Rivals & gatherings",b=>{
    Note(b,"Current rival: "+(hero.WayRivalId is int id?world.Find(id)?.FullName??"Unknown":"None"));
    ActionButton(b,"Choose Rival",()=>{hero.NoRival=false;hero.WayRivalId=c.Id;return c.FullName+" is now your rival. The game can reevaluate rivals each year.";});
    ActionButton(b,"Remove Rival",()=>{hero.WayRivalId=null;return "Rival cleared.";});
    Risk(b,"Record Victory Over Rival",()=>{if(hero.WayRivalId!=c.Id)return "Choose this rival first.";Victories.Note(world,hero,c);return "Victory recorded for this year.";});
    Risk(b,"Clear Mutual Victory Records",()=>{hero.Victories?.Remove(c.Id);c.Victories?.Remove(hero.Id);return "Both ranking records cleared. Opinions unchanged.";});
    var block=Check(b,"Disable automatic rivals",hero.NoRival);block.Toggled+=v=>hero.NoRival=v;
    ActionButton(b,"Discuss Dao Now",()=>DaoTalks.CannotDiscuss(world,hero,c)??DaoTalks.Discuss(world,hero,c));
    var gathering=Occasions.Offers(world,hero).FirstOrDefault(x=>x.Kind==OccasionKind.DaoGathering);
    if(gathering!=null)Native108(b,"Host Dao Gathering",()=>Occasions.CannotHold(world,hero,gathering),()=>Occasions.Call(world,hero,gathering),true);
    else Note(b,"Dao gatherings require Golden Core and a deeply understood Dao.");
    foreach(var o in world.Occasions.Where(o=>o.HostId==hero.Id&&!o.Sent)){
     Note(b,Words(o.Kind));
     if(Occasions.PeopleToAdd(world,hero,o).Contains(c))Native108(b,"Invite "+c.FullName,()=>Occasions.CannotAdd(world,hero,o),()=>Occasions.AddPerson(world,hero,o,c));
     ActionButton(b,"Fund Lavish "+Words(o.Kind),()=>{var cost=Occasions.ExpectedSpend(world,o)*3;if(hero.SpiritStones<cost)hero.SpiritStones=cost;return "Host funded. Choose your budget in the game.";});
    }
    if(c.IsBeast){
     var years=Number(b,"Bonus lifespan","BeastYears110",c.BonusLifespan,0,100000);
     ActionButton(b,"Set Beast Lifespan",()=>{c.BonusLifespan=(int)years.Value;return $"Lifespan: {c.Lifespan}";});
    }
   });
  }
  void Market110(Node p){
   More104(p,"Local market stock",b=>{
    Risk(b,"Restock Annual Markets",()=>{int n=world.MarketSold.Count;world.MarketSold.Clear();return $"Restored {n} sold listings worldwide. Reopen the market.";});
    var tier=Number(b,"Supply grade","Ink110",1,1,Item.TopGrade);
    var amount=Number(b,"Sets","Sets110",10,1,9999);
    ActionButton(b,"Give Talisman Paper & Ink",()=>{
     var mats=new[]{MaterialKind.Paper,MaterialKind.Ink}.Select(k=>GameData.Materials.FirstOrDefault(x=>x.Kind==k&&x.Grade==(int)tier.Value)).ToArray();
     if(mats.Any(x=>x==null))return "No complete set at this grade.";
     foreach(var mat in mats)Give(mat.CreateItem((int)amount.Value,1));return "Paper and ink added.";
    });
    var shops=world.NpcShops.Where(s=>s.LocationId==hero.LocationId).ToArray();
    if(shops.Length==0)Note(b,"Visit a location with an NPC shop.");
    foreach(var shop in shops)More104(b,shop.Name,v=>{
     var items=shop.Wares.Where(i=>i.Count>0&&i.Kind==ItemKind.Material).ToArray();
     if(items.Length==0){Note(v,"No materials in stock.");return;}
     var choice=Pick(v,"Material",items.Select(x=>x.Name),0);
     var count=Number(v,"Quantity","Stock110",items[0].Count,1,999999);
     choice.ItemSelected+=i=>count.Value=items[(int)i].Count;
     ActionButton(v,"Set Shop Stock",()=>{var item=items[choice.Selected];if(!shop.Wares.Contains(item))return "Stock changed. Reopen this shop.";item.Count=(int)count.Value;return "Material stock changed.";});
    });
   });
  }
 }
}

