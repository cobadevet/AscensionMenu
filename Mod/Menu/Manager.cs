using System.Reflection;
using Godot;
using Cultivation.Sim;
using Cultivation.Sim.Characters;
using Cultivation.Sim.Cultivation;
using Cultivation.Sim.Core;
using Cultivation.Sim.Items;
using Cultivation.Sim.Arts;
using Cultivation.Sim.Professions;
using Cultivation.Sim.Worlds;
using Cultivation.Sim.Systems;
using Cultivation.Sim.Persistence;
using Attr=Cultivation.Sim.Characters.Attributes;
namespace AscensionMenu;
public sealed partial class Editor {
 sealed partial class Manager(Control game,Character hero,TabContainer tabs,Action close){
  readonly World world=(World)game.GetType().GetProperty("World").GetValue(game);
  public Label Status;
  VBoxContainer Page(string title){
   if(building9!=null)return building9;
   var scroll=Add(tabs,new ScrollContainer{Name=title,HorizontalScrollMode=ScrollContainer.ScrollMode.Disabled});
   var page=Add(scroll,new VBoxContainer());Grow(page);page.AddThemeConstantOverride("separation",7);return page;
  }
  static void Header(Node p,string text)=>Add(p,Text(text,"ffda89"));
  static void Note(Node p,string text)=>Add(p,Text(text,"a1cbbd")).AutowrapMode=TextServer.AutowrapMode.WordSmart;
  static SpinBox Number(Node p,string title,string id,double value,double low,double high,double step=1){
   var row=Row(p);Name(row,title);return Add(row,new SpinBox{Name=id,MinValue=low,MaxValue=high,Step=step,Value=value,CustomMinimumSize=new Vector2(158,0)});
  }
  static string Words(object value)=>System.Text.RegularExpressions.Regex.Replace(value.ToString(),"(?<=[a-z])(?=[A-Z])"," ");
  void Refresh()=>game.GetType().GetMethod("Refresh",Type.EmptyTypes).Invoke(game,null);
  void ActionButton(Node page,string caption,Func<string> action,bool update=true){
   var actionControl=Add(page,Btn(caption,()=>{
    try{
     if(SaveSystem.WritingOut){Status.Text="Saving in progress. Please retry.";return;}
     if(world.Player!=hero||!hero.Alive){close();return;}
     if(caption!="Backup"&&caption!="Create World Snapshot")BeforeEdit();
     bool track=caption is "Apply Attributes and Protection" or "Apply Copied NPC Build" or "Apply Roots" or "Apply Attributes" or "Apply Cultivation" or "Instant Breakthrough" or "Apply Golden Core" or "Apply Concepts" or "Max All Daos" or "Set Realm & Stage" or "Max Selected Categories" or "Load Build" or "Apply Profile" or "Import Preset" or "Perfect All Daos & Fusions";
     var old=track?CaptureBuild():null;
     var result=action();
     if(track&&old!=CaptureBuild())Remember9(caption,old);
     CountFive();
     if(update)Refresh();
     Status.Text=result;Status.TooltipText=result;Flash8();Invalidate9(caption);
    }catch(InvalidOperationException ex){Status.Text=Status.TooltipText=ex.Message;}catch(Exception ex){Status.Text=ex.GetBaseException().Message;GD.PrintErr(ex.ToString());}
   }));

   actionControl.TooltipText+="\nRight-click to pin to Home."+(Array.IndexOf(Actions9,caption=="Restore Health"?"Heal Body":caption)>0?"  Shift + right-click for Quick Menu.":"");
   TrackSix(actionControl,caption);
  }
  Action Stats(Node p,Character actor,string prefix){
   var inputs=Attr.Names.Select(n=>Number(p,n,prefix+n,actor.Attributes.Get(n),Math.Min(1,actor.Attributes.Get(n)),Math.Max(999999,actor.Attributes.Get(n)))).ToArray();
   var preview=Add(p,Text("No pending stat changes","94c9ba"));preview.AutowrapMode=TextServer.AutowrapMode.WordSmart;
   void Preview(){var changes=Attr.Names.Select((n,i)=>(n,old:actor.Attributes.Get(n),v:(int)inputs[i].Value)).Where(x=>x.old!=x.v).Select(x=>x.n+" "+x.old+" → "+x.v+" ("+(x.v-x.old).ToString("+0;-0;0")+")").ToArray();preview.Text=changes.Length==0?"No pending stat changes":string.Join("   •   ",changes);}
   foreach(var field in inputs)field.ValueChanged+=_=>Preview();
   var original102=inputs.Select(x=>x.Value).ToArray();
   var edits102=Row(p);
   Add(edits102,Btn("Discard Changes",()=>{for(int i=0;i<inputs.Length;i++)inputs[i].Value=actor.Attributes.Get(Attr.Names[i]);Preview();}));
   Add(edits102,Btn("Reset to Original",()=>{for(int i=0;i<inputs.Length;i++)inputs[i].Value=original102[i];Preview();})).TooltipText="Stage the values from when this editor opened. Apply to commit.";
   AttributeTools10(p,actor,inputs);
   return ()=>{
    for(int i=0;i<inputs.Length;i++){
     string n=Attr.Names[i];int v=(int)inputs[i].Value;
     if(actor.Attributes.Get(n)!=v)typeof(Attr).GetProperty(n).SetValue(actor.Attributes,v);
    }Preview();
   };
  }
  static void SetRealm(Character actor,MajorRealm realm,int stage){
   var state=actor.ActiveState;
   int level=Math.Clamp(stage,1,Realms.Get(realm).Stages);
   if(state.Realm==realm&&state.Stage==level)return;
   state.Realm=realm;state.Stage=level;state.Qi=0;state.StageNeck=0;state.StageAsk=null;
   state.FailedBreakthroughs=0;state.BottleneckNotified=false;state.PendingQuality=null;
  }
  static Func<MajorRealm> Realm(Node page,Character actor,string id,out SpinBox stage){
   var pick=Pick(page,"Realm",Realms.All.Select(r=>r.Name),(int)actor.ActiveState.Realm);pick.Name=id+"Realm";
   var input=Number(page,"Stage",id+"Stage",actor.ActiveState.Stage,1,actor.ActiveState.Info.Stages);
   stage=input;pick.ItemSelected+=i=>{input.MaxValue=Realms.Get((MajorRealm)i).Stages;input.Value=1;};
   return ()=>(MajorRealm)pick.Selected;
  }
  void CharacterPage(){
   var page=Page("Character");
   Header(page,"PLAYER PROTECTION");Go8(page,"Monthly locks and automatic care","Automation");
   var god=Check(page,"God Mode   /   block physical and spiritual damage",hero.Body.AscensionShield);
   var qi=Check(page,"Infinite Qi   /   keep combat Qi full",hero.AscensionQi);
   var immortal=Check(page,"Immortality   /   prevent death and lifespan expiry",hero.AscensionImmortal);
   Bind101(god,()=>hero.Body.AscensionShield);Bind101(qi,()=>hero.AscensionQi);Bind101(immortal,()=>hero.AscensionImmortal);
   ActionButton(page,"Apply Protection",()=>{
    hero.Body.AscensionShield=god.ButtonPressed;hero.AscensionQi=qi.ButtonPressed;hero.AscensionImmortal=immortal.ButtonPressed;
    return "Protection settings saved for this character.";
   });
   Conditions102(page);Header(page,"RESOURCES");
   var money=Number(page,"Spirit stones","Stones",hero.SpiritStones,0,Math.Max(999999999999L,hero.SpiritStones));
   var age=Number(page,"Age in years","Years",hero.AgeYears(world.Date),0,2000000);
   ActionButton(page,"Apply Resources",()=>{
    hero.SpiritStones=(long)money.Value;
    hero.BirthDate=hero.BirthDate.AddYears(hero.AgeYears(world.Date)-(int)age.Value);
    return "Updated age and spirit stones.";
   });
   ActionButton(page,"Heal Body",()=>{hero.Body.Heal(10000);return "Healed injuries and bleeding. Lost parts stay lost.";});
   Header(page,"ATTRIBUTES");
   Note(page,"Values include current equipment and gift bonuses.");
   Risk(page,"Apply Copied NPC Build",()=>Replace101(hero,copiedBuild101));var stats=Stats(page,hero,"Player");
   ActionButton(page,"Apply Attributes",()=>{stats();return "Updated player attributes.";});
   var combined=Fold102(page,"Review and apply together");
   var summary=Add(combined,Text("","94c9ba"));summary.AutowrapMode=TextServer.AutowrapMode.WordSmart;
   string Changes102()=>string.Join("   •   ",new[]{
    $"Shield {hero.Body.AscensionShield} → {god.ButtonPressed}",$"Qi {hero.AscensionQi} → {qi.ButtonPressed}",$"Immortality {hero.AscensionImmortal} → {immortal.ButtonPressed}"});
   combined.VisibilityChanged+=()=>{if(combined.IsVisibleInTree())summary.Text=Changes102();};
   foreach(var b in new[]{god,qi,immortal})b.Toggled+=_=>summary.Text=Changes102();
   Note(combined,"Applies the attribute changes above and protection switches. Undo covers attributes only. Resources stay separate.");
   ActionButton(combined,"Apply Attributes and Protection",()=>{stats();hero.Body.AscensionShield=god.ButtonPressed;hero.AscensionQi=qi.ButtonPressed;hero.AscensionImmortal=immortal.ButtonPressed;summary.Text=Changes102();return "Applied attributes and protection.";});
  }
  void CultivationPage(){
   var page=Page("Cultivation");Martial106(page);var state=hero.ActiveState;
   Header(page,"ACTIVE PATH   /   "+Words(hero.ActivePath));
   var rate=Number(page,"Cultivation speed  ×","Rate",hero.AscensionRate>0?hero.AscensionRate:1,0.1,1000,0.1);
   var foundation=Number(page,"Dao foundation","Foundation",state.Foundation,0,100,0.1);
   var progress=Number(page,"Stage Qi  (%)","Progress",state.Progress*100,0,100,0.1);
   ActionButton(page,"Apply Cultivation",()=>{
    hero.AscensionRate=rate.Value;state.Foundation=foundation.Value;state.Qi=state.QiRequired*progress.Value/100;
    return $"Cultivation ×{rate.Value:0.#}   /   {state.Progress:P0} stage Qi";
   });
   Note(page,"Speed scales monthly Qi gain. A cultivation method and a viable path are still required.");
   Header(page,"REALM & STAGE");
   var realm=Realm(page,hero,"Player",out var stage);
   var pick=page.FindChildren("*","OptionButton",true,false).OfType<OptionButton>().First();
   void Sync(){
    pick.Selected=(int)state.Realm;stage.MaxValue=state.Info.Stages;stage.Value=state.Stage;
    progress.Value=state.Progress*100;foundation.Value=state.Foundation;
   }
   ActionButton(page,"Set Realm & Stage",()=>{SetRealm(hero,realm(),(int)stage.Value);Sync();return "Active path set to "+state.Title;});
   Note(page,"Direct changes reset stage Qi and skip advancement events. Use a separate save before editing realms.");
   ActionButton(page,"Instant Breakthrough",()=>{
    if(Realms.IsMax(state.Realm))return "Already at the highest realm.";
    var before=state.Realm;
    typeof(CultivationSystem).GetMethod("Advance",BindingFlags.Static|BindingFlags.NonPublic).Invoke(null,new object[]{world,hero,1d,null});
    Sync();return before==state.Realm?"No realm change.":"Breakthrough complete: "+state.Title;
   });
   Note(page,"Moves up one major realm on your current path using the game's success routine. Skips the attempt and tribulation.");
  }
  // Keep large worlds responsive by populating a limited, searchable page.
  static Func<T> Search<T>(Node page,string id,string hint,IEnumerable<T> data,Func<T,string> label,Action<T> changed=null) where T:class{
   var entries=data.Select(v=>(v,text:label(v))).ToArray();
   if(id!="ArchiveSix")entries=entries.OrderBy(x=>x.text).ToArray();
   var filter=Add(page,new LineEdit{Name=id+"Search",PlaceholderText=hint,ClearButtonEnabled=true});
   var pick=Add(page,new OptionButton{Name=id+"Pick",FitToLongestItem=false,ClipText=true});
   var footer=Row(page);var count=Add(footer,Text("","94c9ba"));Grow(count);
   int offset=0;var found=entries;
   T Current()=>pick.Selected>=0&&offset+pick.Selected<found.Length?found[offset+pick.Selected].v:null;
   void Draw(){
    pick.Clear();foreach(var entry in found.Skip(offset).Take(80))pick.AddItem(entry.text);
    pick.Disabled=found.Length==0;pick.Selected=found.Length==0?-1:0;
    count.Text=found.Length==0?"No results":$"{offset+1}–{offset+pick.ItemCount} of {found.Length}";
    changed?.Invoke(Current());
   }
   Add(footer,Btn("Previous",()=>{offset=Math.Max(0,offset-80);Draw();}));
   Add(footer,Btn("Next",()=>{if(offset+80<found.Length){offset+=80;Draw();}}));
   filter.TextChanged+=q=>{if(id is "WhichAvatar" or "Estate" or "Machine" or "TreasureFive" or "GuEdit" or "WildFire" or "GateSix" or "StormSix" or "RingSix" or "Captive")entries=data.Select(v=>(v,text:label(v))).OrderBy(x=>x.text).ToArray();found=entries.Where(x=>x.text.Contains(q.Trim(),StringComparison.OrdinalIgnoreCase)).ToArray();offset=0;Draw();};
   if(id=="ArchiveSix"){
    void RefreshArchives(){
     entries=data.Select(v=>(v,text:label(v))).ToArray();
     found=entries.Where(x=>x.text.Contains(filter.Text.Trim(),StringComparison.OrdinalIgnoreCase)).ToArray();
     offset=0;Draw();
    }
    filter.VisibilityChanged+=()=>{if(filter.IsVisibleInTree())RefreshArchives();};
    Add(footer,Btn("Refresh Archives",RefreshArchives));
   }
   pick.ItemSelected+=_=>changed?.Invoke(Current());Draw();return Current;
  }
  sealed record Product(string Title,Func<double,Item> Make);
  static readonly Lazy<Product[]> materials102=new(()=>Materials102().ToArray());
  static IEnumerable<Product> Materials102(){
   foreach(var m in GameData.Materials)
    yield return new($"Material   /   {m.Name}   •   G{m.Grade}",q=>new Item{MaterialId=m.Id,Name=m.Name,Grade=m.Grade,Quality=q,Element=m.Element,Kind=ItemKind.Material});
  }
  IEnumerable<Product> Catalog(){
   foreach(var m in materials102.Value)yield return m;
   foreach(var d in world.Designs.Values.Where(d=>d.Output!=ItemKind.Material||d.ProductMaterialId!=null))
    yield return new($"{Words(d.Output)}   /   {d.Name}   •   G{d.Grade}",q=>CraftingRules.MakeItem(d,q,null));
   foreach(var t in world.Techniques.Values)yield return new($"Manual   /   {t.Name}   •   G{t.Grade}",q=>ItemUse.MakeManual(t));
  }
  void ItemPage(){
   var page=Page("Items");Materials106(page);Keeps104(page);Header(page,"ITEM SPAWNER");Go8(page,"Manage multiple stacks","Bulk Inventory");Inventory10(page);
   ActionButton(page,"Repair Equipped",()=>{int count=0;foreach(var it in hero.Equipped){it.Integrity=100;count++;}return "Repaired "+count+" equipped items.";});
   var select=Search(page,"Item","Search name, type or grade…",Catalog(),x=>x.Title);
   var amount=Number(page,"Quantity","Quantity",Math.Clamp(config.Quantity,1,999),1,999);
   var quality=Number(page,"Quality (%)","Quality",100,1,100);
   ActionButton(page,"Spawn Item",()=>{
    var entry=select();if(entry==null)return "Select an item.";
    int n=(int)amount.Value;var first=entry.Make(quality.Value/100);
    if(!first.Stackable&&n>50)return "Choose 50 or fewer individual items.";
    if(first.Stackable)first.Count=n;
    Inventory.Add(world,hero.Inventory,first);
    if(!first.Stackable)for(int i=1;i<n;i++)Inventory.Add(world,hero.Inventory,entry.Make(quality.Value/100));
    config.Quantity=n;config.LastItem=entry.Title;config.RecentItems.Remove(entry.Title);config.RecentItems.Insert(0,entry.Title);config.RecentItems=config.RecentItems.Take(6).ToList();Store();return $"Added {n} × {first.Name}.";
   });
   if(config.RecentItems.Count>0){
    var recentItems=Pick(page,"Recently spawned",config.RecentItems,0);
    Add(page,Btn("Find Recent Item",()=>{var q=page.FindChild("ItemSearch",true,false) as LineEdit;if(q!=null){q.Text=config.RecentItems[recentItems.Selected];q.EmitSignal(LineEdit.SignalName.TextChanged,q.Text);}}));
   }
   ActionButton(page,"Spawn Again",()=>{
    var product=Catalog().FirstOrDefault(x=>x.Title==config.LastItem);if(product==null)return "Spawn a catalog item first.";
    var item=product.Make(quality.Value/100);var qty=Math.Clamp(config.Quantity,1,item.Stackable?999:50);
    if(item.Stackable)item.Count=qty;Inventory.Add(world,hero.Inventory,item);
    if(!item.Stackable)for(int k=1;k<qty;k++)Inventory.Add(world,hero.Inventory,product.Make(quality.Value/100));
    return "Added "+qty+" × "+item.Name;});
   Note(page,"Includes materials, recipes in this world and technique manuals. Manuals keep the original art quality. Individual gear is limited to 50 per batch.");
  }
  void SkillPage(){
   var page=Page("Skills");Header(page,"TECHNIQUES");
   var knownInfo=Text("","94c9ba");
   void Describe(Technique value){
    var k=value==null?null:hero.Knows(value.Id);
    knownInfo.Text=value==null?"":k==null?"Not learned":$"Known   /   mastery {k.Mastery:0.##}";
   }
   var art=Search(page,"Art","Search technique, kind or grade…",world.Techniques.Values,x=>$"{x.Kind}   /   {x.Name}   •   G{x.Grade}   #{x.Id}",Describe);
   Add(page,knownInfo);
   var mastery=Number(page,"Mastery","Mastery",100,0,100);
   ActionButton(page,"Learn / Set Mastery",()=>{
    var chosen=art();if(chosen==null)return "Choose an art.";
    var known=hero.Knows(chosen.Id);
    if(known==null){known=new KnownTechnique{TechniqueId=chosen.Id};hero.Techniques.Add(known);}
    known.Mastery=mastery.Value;Describe(chosen);
    return chosen.Name+"   /   mastery "+known.Mastery;
   });
   ActionButton(page,"Master Known Techniques",()=>{foreach(var k in hero.Techniques)k.Mastery=100;Describe(art());return $"Mastered {hero.Techniques.Count} known techniques.";});
   Header(page,"PROFESSIONS");
   var skills=Enum.GetValues<Profession>();
   var job=Pick(page,"Profession",skills.Select(x=>Words(x)),0);
   var currentLevel=Add(page,Text("","94c9ba"));
   void Level()=>currentLevel.Text=$"Current skill: {hero.SkillLevel(skills[job.Selected]):0.##}";
   job.ItemSelected+=_=>Level();Level();
   var level=Number(page,"Skill level","SkillLevel",100,0,100);
   ActionButton(page,"Set Skill Level",()=>{var selected=skills[job.Selected];hero.Skill(selected).Level=level.Value;Level();return $"{selected} set to {level.Value}.";});
   Note(page,"Teaching an art does not equip it. Realm, equipment and path requirements still apply to its use.");
  }
  void NpcPage(){
   var page=Page("NPCs");Header(page,"LIVING CHARACTERS");
   var fields=new VBoxContainer();
   void Show(Character npc){
    foreach(Node child in fields.GetChildren()){fields.RemoveChild(child);child.QueueFree();}
    if(npc==null)return;
    var card=Row(fields);Face8(card,npc);var info=Add(card,new VBoxContainer());Grow(info);
    Header(info,npc.FullName+"   /   "+npc.RealmTitle);
    Note(info,$"Age {npc.AgeYears(world.Date)}    •    {npc.Race}    •    {npc.SpiritStones:N0} stones    •    {npc.Inventory.Count} items");
    Inspect9(fields,npc);Npc10(fields,npc);NpcTools101(fields,npc);var opinion=Number(fields,"Their opinion of you","Opinion",npc.OpinionOf(hero.Id),-100,100);
    var trust=Number(fields,"Their trust in you","Trust",npc.Relations.GetValueOrDefault(hero.Id)?.Trust??0,0,100);
    var money=Number(fields,"Spirit stones","NpcStones",npc.SpiritStones,0,Math.Max(999999999999L,npc.SpiritStones));
    var realm=Realm(fields,npc,"Npc",out var stage);
    ActionButton(fields,"Apply NPC",()=>{
     if(!npc.Alive)return "This character is no longer alive.";
     var relation=npc.RelationTo(hero.Id);relation.Opinion=(int)opinion.Value;relation.Trust=(int)trust.Value;
     npc.SpiritStones=(long)money.Value;SetRealm(npc,realm(),(int)stage.Value);
     return "Updated "+npc.FullName+" (#"+npc.Id+").";
    });
    var stats=Stats(fields,npc,"Npc");
    ActionButton(fields,"Apply NPC Attributes",()=>{stats();return "Updated attributes for "+npc.FullName;});
   }
   Search(page,"Npc","Name, ID, family, nearby, sect, friend, enemy or favorite…",world.Living.Where(x=>x!=hero&&!x.IsBeast&&x.ActiveState!=null),Describe101,Show);
   Add(page,fields);
  }
  void WorldPage(){
   var page=Page("World & Time");Header(page,"WORLD   /   "+world.Date);Edge110(page);
   var eras=Enum.GetValues<QiEra>();
   var era=Pick(page,"Qi era",eras.Select(x=>Words(x)),(int)world.QiEra);era.Name="Era";
   ActionButton(page,"Apply Qi Era",()=>{world.QiEra=eras[era.Selected];world.EraLevel=(int)world.QiEra;return $"World Qi: {world.QiEra}   /   ×{world.QiMultiplier:0.##}";});
   Note(page,"Affects the entire world. Its natural era cycle can change this later.");
   Header(page,"ADVANCE TIME");
   var months=Number(page,"Months","Months",1,1,120);
   var mode=Pick(page,"Activity",new[]{"Rest","Cultivate"},0);
   ActionButton(page,"Advance Time",()=>{
    close();
    var activity=mode.Selected==0?Activity.Rest:Activity.Cultivate;
    game.GetType().GetMethod("Time",Flags).Invoke(game,new object[]{(int)months.Value,activity,false});
    return "Time started.";
   },false);
   Note(page,"Runs the normal world simulation. Events may interrupt it. Passing time can affect quests, ageing and autosaves.");
  }
  public void Build(){CharacterPage();CultivationPage();Lazy9("Items",ItemPage);Lazy9("Skills",SkillPage);Lazy9("NPCs",NpcPage);WorldPage();ExtraPages();}
 }
}
