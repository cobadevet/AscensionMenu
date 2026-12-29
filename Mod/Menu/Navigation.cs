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
 sealed class Settings {
#if ASCENSION_MOBILE
  public int TouchOpacity{get;set;}=85;
  public int TouchSize{get;set;}=68;
#endif
  public int Quantity{get;set;}=1;public string LastItem{get;set;}="";
  public int Schema{get;set;}=2;
  public int Retain{get;set;}=10;
  public bool Remember{get;set;}
  public bool Available107{get;set;}
  public string LastPage{get;set;}="Overview";
  public Dictionary<int,string> CustomKeys{get;set;}=new();
  public List<string> RecentItems{get;set;}=new();
  public float QuickDim{get;set;}=.48f;
  public bool Compact{get;set;}
  public float QuickX{get;set;}public float QuickY{get;set;}
  public List<string> Searches{get;set;}=new();
  public bool ShiftQuick{get;set;}=true;
  public int Modifier{get;set;}=1;
  public bool AutoClose{get;set;}
  public bool Motion{get;set;}=true;
  public int Shade{get;set;}=75;
  public int Layout{get;set;}
  public int QuickCount{get;set;}=6;
  public HashSet<string> Protected{get;set;}=new();
  public int[] Quick{get;set;}=[7,8,1,2,3,4];
  public Dictionary<string,string> Names{get;set;}=new();
  public Dictionary<string,List<int>> Routes{get;set;}=new();
  public Dictionary<string,HashSet<int>> People{get;set;}=new();
  public float X{get;set;} public float Y{get;set;}
  public bool Expanded{get;set;}
  public int Accent{get;set;}
  public int Width{get;set;}=1080;
#if ASCENSION_MOBILE
  public int Font{get;set;}=20;
  public bool MobileTextUpdated{get;set;}
#else
  public int Font{get;set;}=17;
#endif
  public HashSet<string> Pins{get;set;}=new();
  public bool Automatic{get;set;}
  public Dictionary<Key,int> Shortcuts{get;set;}=new();
  public Dictionary<string,int> Marks{get;set;}=new();
  public HashSet<string> Stars{get;set;}=new(){"Character","Cultivation","Teleport","Combat"};
  public Key Hotkey{get;set;}=Key.Insert;
  public string Start{get;set;}="Overview";
 }
 static string Config=>Path.Combine(OS.GetCmdlineUserArgs().Contains("--modtest")?Directory.CreateDirectory(Path.Combine(folder,"Test","v101")).FullName:folder,"settings.json");
 static Settings ReadOptions(){foreach(var path in new[]{Config,Config+".bak"})try{var raw=File.ReadAllText(path);var s=JsonSerializer.Deserialize<Settings>(raw)??new();
#if ASCENSION_MOBILE
   if(!s.MobileTextUpdated && s.Font==17)s.Font=20;
#endif
   if(!raw.Contains("\"Schema\"")){s.ShiftQuick=false;s.Modifier=0;}s.Searches??=new();s.CustomKeys??=new();s.Stars??=new();s.RecentItems??=new();s.Pins??=new();s.Marks??=new();s.People??=new();s.Routes??=new();s.Names??=new();s.Shortcuts??=new();s.Protected??=new();
    s.Modifier=Math.Clamp(s.Modifier,0,7);s.Layout=Math.Clamp(s.Layout,0,3);s.Retain=Math.Clamp(s.Retain,1,30);s.Schema=2;
    s.Shortcuts=s.Shortcuts.Where(x=>x.Value>0&&x.Value<13).ToDictionary();s.CustomKeys=s.CustomKeys.Where(x=>x.Key>0&&x.Key<13&&!string.IsNullOrWhiteSpace(x.Value)).ToDictionary();return s;}catch{}return new();}
 static Settings config=ReadOptions();
 static Key MenuKey=>config.Hotkey;
 static void Store(){
#if ASCENSION_MOBILE
  config.MobileTextUpdated=true;
#endif
  try{var data=JsonSerializer.Serialize(config);if(File.Exists(Config)&&File.ReadAllText(Config)==data)return;
   Atomic101(Config,data);}
  catch(Exception ex){GD.PushWarning("Settings could not be saved. "+ex.Message);}
 }
 sealed partial class Manager {
  static readonly (string label,string pages)[] groups=[
   ("Favorites",""),("Player","Overview|Current Form|Character|Identity|Hybrid Lab|Spirit Roots|Cultivation|Paths|Combat|Bonuses|Bloodlines|Physiques|Anatomy|Advanced Path|Automation"),("Powers","Spirit Flames|Dao Authority|Dao|Fusion Lab|Weapon Mastery|Golden Core|Avatars|Natal Treasures|Souls|Formations|Custom Dao|Art Workshop|Martial Arts"),
   ("Inventory","Items|Equipment|Gear & Helpers|Bulk Inventory|Crafting|Skills|Technique Forge|Storage Rings|Economy"),("World","Teleport|Realms & Travel|World & Time|Events|Inner World|World Editor|Kingdoms|Abodes|Crossings|Calamities|Simulation|Heaven & Abyss|Expeditions|Rumours & Quests|Ambush & Traps|World Conquest|Story Director"),
   ("People","NPCs|Relationships|Sects|Beasts|Dynasty|Seats & Bonds|Justice|NPC Studio|Sect Empire|Immortal Sects|Beast Ranch|Assassin Guild|Bandit Empire"),("More","Gu|Puppets|Minigames|Rebirth|Other Lives|Totem & Shaman|Estate Management|Town & Business|Advanced Seclusion"),("System","Active Cheats|Profiles|Archives|Builds|Presets|Settings|Save Manager|Interface")];
  public void Navigation(HBoxContainer category,VBoxContainer nav,LineEdit search,Button gifts){
   var pages=Enumerable.Range(0,tabs.GetTabCount()).ToDictionary(i=>tabs.GetTabTitle(i));
   var categories=new List<Button>();var refs=new Dictionary<string,Button>();
   var homeBar=Row(nav);var home=Add(homeBar,Btn("Home",()=>jump?.Invoke("Overview")));Grow(home);
   bool full=config.Expanded||!pages.ContainsKey("Overview");
   var mode=Add(nav,Btn("All Tools",()=>{}));mode.Visible=pages.ContainsKey("Overview");home.Visible=mode.Visible;
   Style8(home,false);Style8(mode,false);mode.Modulate=Tone8();var heading=Add(nav,new Label{Text="Player",ThemeTypeVariation="HeaderLabel"});heading.AddThemeFontSizeOverride("font_size",21);heading.Modulate=Tone8();
   var scroll=Add(nav,new ScrollContainer{SizeFlagsVertical=Control.SizeFlags.ExpandFill,HorizontalScrollMode=ScrollContainer.ScrollMode.Disabled});
   var list=Add(scroll,new VBoxContainer());Grow(list);
   var strip10=Row(nav);var star=Add(strip10,Btn("Pin page",()=>{}));Grow(star);star.ClipText=true;
   var back10=new Stack<string>();var next10=new Stack<string>();bool moving=false;
   void Travel10(Stack<string> from,Stack<string> to){if(from.Count==0)return;moving=true;to.Push(tabs.GetTabTitle(tabs.CurrentTab));jump?.Invoke(from.Pop());moving=false;}
   Add(strip10,Btn("‹",()=>Travel10(back10,next10))).TooltipText="Previous page";
   Add(strip10,Btn("›",()=>Travel10(next10,back10))).TooltipText="Next page";
   var empty=Add(list,Text("No matching tools","bba88b"));
   var words=new Dictionary<string,string>();
   int active=1;string selected="";
   var fav=Add(homeBar,Btn("★",()=>{}));fav.TooltipText="Favorite pages";
   var basic="Current Form|Character|Cultivation|Combat|Items|Teleport|World & Time|NPCs|Active Cheats|Builds|Settings".Split('|');
   fav.Pressed+=()=>{full=true;search.Text="";ChooseGroup(0);};mode.Pressed+=()=>{full=!full;config.Expanded=full;if(!OS.GetCmdlineUserArgs().Contains("--modtest"))Store();search.Text="";ChooseGroup(1,"Overview");};
   void Activate(string name){
    if(!moving&&selected!=""&&selected!=name&&search.Text.Length==0){back10.Push(selected);next10.Clear();}
    selected=name;tabs.CurrentTab=pages[name];giftButton107=gifts;gifts.Visible=(name is "Bloodlines" or "Physiques")&&!HasWorkshop107();
    foreach(var (n,b) in refs){
     b.ButtonPressed=name==n;b.Modulate=new Color(name==n?"ffdc86":config.Stars.Contains(n)?"e4bf79":"d4c8b1");
     var hit=search.Text.Length<2?null:(SearchCatalog.Terms(n)+"|"+Terms107(n)).Split('|').FirstOrDefault(t=>t.Contains(search.Text,StringComparison.OrdinalIgnoreCase));
     b.TooltipText=hit==null?PageHint106(n):"Open "+n+" and find "+hit;
#if ASCENSION_MOBILE
     var label=hit??(full?n:n switch{"Builds"=>"Library","Items"=>"Inventory","Active Cheats"=>"Cheats","World & Time"=>"World",_=>n});
     b.Text=(name==n?"› ":"")+label;
#else
     if(hit!=null){b.Text=(name==n?"  ›  ":"    ")+hit;continue;}
     b.Text=(name==n?"  ›   ":"      ")+(full?n:n switch{"Builds"=>"Library","Items"=>"Inventory","Active Cheats"=>"Cheats","World & Time"=>"World",_=>n});
#endif
    }
    if(refs.TryGetValue(name,out var current))Callable.From(()=>{if(GodotObject.IsInstanceValid(scroll)&&current.IsVisibleInTree())scroll.EnsureControlVisible(current);}).CallDeferred();
    star.Visible=name!="Overview";star.Text=config.Stars.Contains(name)?"Unpin page":"Pin page";star.TooltipText=star.Text+" in Favorites: "+name;
    heading.TooltipText=groups[active].label+" / "+name;
    bool fresh=lazy9.ContainsKey(name);Activate9(name,search.Text);
    if(fresh)words[name]=name+" "+Terms101(name)+" "+(SearchCatalog.Terms(name)+" "+Terms107(name))+" "+Index9(name);
    if(config.Remember&&search.Text.Length==0)config.LastPage=name;
    Status.Text=gifts.Visible?"Apply commits both gift lists.":groups[active].label+"   /   "+name+"      •      Right-click to pin actions";
   }
   void ChooseGroup(int index,string page=null){
    if(!full&&index>0&&page!=null&&!basic.Contains(page)&&page!="Overview")full=true;
    mode.Text=full?"Essentials":"All Tools";
    active=index;var term=search.Text.Trim();category.Visible=full||term.Length>0;
    
    heading.Text=term.Length>0?"RESULTS":full?groups[index].label.ToUpperInvariant():"ESSENTIALS";
    for(int i=0;i<categories.Count;i++)categories[i].ButtonPressed=i==index&&term.Length==0;
    string first=null;
    foreach(var (n,b) in refs){
     b.Visible=term.Length>0?words[n].Contains(term,StringComparison.OrdinalIgnoreCase):!full?basic.Contains(n):index==0?config.Stars.Contains(n):groups[index].pages.Split('|').Contains(n);
     if(b.HasMeta("section10"))b.GetMeta("section10").As<Label>().Visible=b.Visible&&!full&&term.Length==0;
     if(b.Visible)first??=n;
    }
    empty.Visible=first==null;tabs.Visible=first!=null;star.Visible=first!=null;if(first==null){gifts.Visible=false;Status.Text=index==0&&term.Length==0?"Pin a page to add it to Favorites.":"No results. Try another word."; }
    if(term.Length>0)first=refs.Keys.Where(n=>refs[n].Visible).OrderByDescending(n=>n.Equals(term,StringComparison.OrdinalIgnoreCase)?2:n.StartsWith(term,StringComparison.OrdinalIgnoreCase)?1:0).FirstOrDefault();
    if(!full&&term.Length==0&&page=="Overview")Activate("Overview");else if(first!=null)Activate(page!=null&&refs.TryGetValue(page,out var b2)&&b2.Visible?page:first);
    for(int j=0;j<categories.Count;j++){
     categories[j].Visible=j==0||groups[j].pages.Split('|').Any(n=>pages.ContainsKey(n)&&(full||basic.Contains(n)));
     categories[j].Modulate=j==index?Tone8():new Color("c8beb3");
    }
    scroll.ScrollVertical=0;
   }
   for(int i=0;i<groups.Length;i++){
    int k=i;
    var b=Add(category,Btn(groups[i].label,()=>{search.Text="";ChooseGroup(k);}));Grow(b);b.ToggleMode=true;
    b.AddThemeFontSizeOverride("font_size",17);Style8(b,false);categories.Add(b);
   }
   foreach(var name in groups.Skip(1).SelectMany(x=>x.pages.Split('|'))){
    if(!pages.TryGetValue(name,out var idx))continue;
    var b=Add(list,Btn(name,()=>Activate(name)));b.SetMeta("page10",name);b.ToggleMode=true;b.Alignment=HorizontalAlignment.Left;b.TooltipText=PageHint106(name);
    if(name is "Character" or "Items" or "Active Cheats"){
     var sub=Add(list,Text(name=="Character"?"CHARACTER":name=="Items"?"WORLD & ITEMS":"TOOLS","ab9469"));sub.AddThemeFontSizeOverride("font_size",13);
     list.MoveChild(sub,b.GetIndex());sub.Visible=false;
     b.SetMeta("section10",sub);
    }
    Icon9(b,name);Style8(b,true);b.ClipText=true;b.CustomMinimumSize=new Vector2(0,32);refs[name]=b;
#if ASCENSION_MOBILE
    b.AddThemeFontSizeOverride("font_size",Math.Clamp(config.Font+1,18,21));
    b.AutowrapMode=TextServer.AutowrapMode.WordSmart;
    b.CustomMinimumSize=new Vector2(0,42);
#endif
    var aliases=name switch{
     "Current Form"=>"plant herb tree growth roots spirit king beast evolution ghost vessel jiangshi jiaoren blood water purity human form",
     "Fusion Lab"=>"pair domain sky ground soul anchor law","Realms & Travel"=>"deep palace gate decay court isle great work",
     "Seats & Bonds"=>"bounty leadership bondage wanted primary","Gear & Helpers"=>"avatar helper crafting awakening bond",
     "Automation"=>"money stones gold lock auto healing income rates multipliers xp repair", "Profiles"=>"build library presets cheats", "Active Cheats"=>"disable pause resume god mode", "Character"=>"money cash currency stats gold attributes", "Identity"=>"heal health cure restore", "Items"=>"spawn loot weapons armor give",
     "Teleport"=>"travel map move warp", "Combat"=>"invincible kill damage cheats", "Spirit Roots"=>"elements affinity",
     "NPCs"=>"people inspector character finder", "Builds"=>"undo history", "Story Director"=>"scenes events",
     "Advanced Seclusion"=>"retreat meditation", "Rumours & Quests"=>"rumors missions", "Town & Business"=>"shop gambling bets", _=>""};
    words[name]=name+" "+Terms101(name)+" "+(SearchCatalog.Terms(name)+" "+Terms107(name))+" "+aliases+" "+string.Join(" ",tabs.GetTabControl(idx).FindChildren("*","Control",true,false).Select(n=>n is Label l?l.Text:n is Button a?a.Text:""));
   }
   jump=tag=>{var pair=tag.Split('|',2);var name=pair[0];var g=Array.FindIndex(groups,x=>x.pages.Split('|').Contains(name));if(g<1)return;search.Text="";ChooseGroup(g,name);
    if(pair.Length==2&&tabs.GetTabControl(tabs.CurrentTab) is ScrollContainer box){
     if(name=="Character")RevealPills105(box,pair[1]);
     if(Sections107.TryGetValue(name,out var spec)&&!box.FindChildren("*","Button",true,false).OfType<Button>().Any(b=>b.Text==pair[1]))Section107(name,spec.title);
     var b=box.FindChildren("*","Button",true,false).OfType<Button>().FirstOrDefault(b=>b.Text==pair[1]);
     if(b!=null)Callable.From(()=>{if(GodotObject.IsInstanceValid(b)&&b.IsInsideTree()){box.EnsureControlVisible(b);b.GrabFocus();}}).CallDeferred();
    }};
   search.TextChanged+=_=>ChooseGroup(active);
   search.TextSubmitted+=term=>{if(selected!=""&&refs[selected].Visible){
    term=term.Trim();if(term.Length>0&&term.Length<65){config.Searches.Remove(term);config.Searches.Insert(0,term);config.Searches=config.Searches.Take(5).ToList();Store();}
    var target=selected;jump?.Invoke(target);Activate9(target,term);
   }};
   search.GuiInput+=e=>{if(e is InputEventKey{Pressed:true} k&&k.Keycode is Key.Up or Key.Down){
    var hits=refs.Where(x=>x.Value.Visible).Select(x=>x.Key).ToArray();if(hits.Length==0)return;
    Activate(hits[(Array.IndexOf(hits,selected)+(k.Keycode==Key.Up?-1:1)+hits.Length)%hits.Length]);search.AcceptEvent();}};
   star.ClipText=true;
   star.Pressed+=()=>{if(!config.Stars.Add(selected))config.Stars.Remove(selected);Store();ChooseGroup(active,selected);};
   if(config.Remember&&pages.ContainsKey(config.LastPage))config.Start=config.LastPage;
   int g=Array.FindIndex(groups,x=>x.pages.Split('|').Contains(config.Start));if(!full&&!basic.Contains(config.Start))ChooseGroup(1,"Overview");else ChooseGroup(g>0&&pages.ContainsKey(config.Start)?g:1,config.Start);
  }
  void SystemPages(){
   var page=Page("Settings");Header(page,"WINDOW   /   INSERT ALWAYS OPENS THE MENU");
   var width=Number(page,"Menu width","MenuWidth",config.Width,930,1600,10);var font=Number(page,"Control text size","FontSix",config.Font,14,20);
   var keys=new[]{Key.Insert,Key.Home,Key.End,Key.F6,Key.F7,Key.F8,Key.F9,Key.F10,Key.F11,Key.F12};
   var key=Pick(page,"Open menu",keys.Select(x=>x.ToString()),Array.IndexOf(keys,config.Hotkey));
   var starts=groups.Skip(1).SelectMany(x=>x.pages.Split('|')).ToArray();
   var start=Pick(page,"Start on",starts,Array.IndexOf(starts,config.Start));
   ActionButton(page,"Save Settings",()=>{config.Width=(int)width.Value;config.Font=(int)font.Value;config.Start=starts[start.Selected];config.Hotkey=keys[key.Selected];Store();return "Saved menu settings.";},false);
   Note(page,"Insert always works. A custom key can replace a game shortcut while the hub is open. Pin pages to find them in Favorites.");
   Controls9(page);page=Page("Presets");Header(page,"PLAYER PRESETS");
   var slot=Pick(page,"Preset",Enumerable.Range(1,5).Select(i=>"Slot "+i),0);
   string PresetFile()=>Path.Combine(folder,"live-"+slot.Selected+".json");
   Note(page,"Presets include displayed attributes, combat modifiers, protection, cultivation speed and breakthrough options. They exclude inventory, progression and the world.");
   var props=typeof(Character).GetProperties().Where(p=>p.Name.StartsWith("Mod")&&p.Name is not ("ModHome" or "ModLast" or "ModFreezeAge" or "ModQuiet")&&(p.PropertyType==typeof(bool)||p.PropertyType==typeof(double))||p.Name is "AscensionRate" or "AscensionImmortal" or "AscensionQi").ToList();
   ActionButton(page,"Save Player Preset",()=>{
    var d=props.ToDictionary(x=>x.Name,x=>Convert.ToDouble(x.GetValue(hero)));d["Shield"]=hero.Body.AscensionShield?1:0;
    foreach(var n in Attr.Names)d[n]=hero.Attributes.Get(n);
    File.WriteAllText(PresetFile(),JsonSerializer.Serialize(d));return "Preset saved.";},false);
   ActionButton(page,"Load Player Preset",()=>{
    if(!File.Exists(PresetFile()))return "Empty slot.";
    var d=JsonSerializer.Deserialize<Dictionary<string,double>>(File.ReadAllText(PresetFile()));
    foreach(var prop in props)if(d.TryGetValue(prop.Name,out double val))prop.SetValue(hero,Convert.ChangeType(val,prop.PropertyType));
    hero.Body.AscensionShield=d["Shield"]>0;
    foreach(var n in Attr.Names)typeof(Attr).GetProperty(n).SetValue(hero.Attributes,(int)d[n]);
    close();return "Preset loaded.";});
   page=Page("Save Manager");Header(page,"JOURNEY ARCHIVE");
   Note(page,"Save slots use the game's normal save rules. Snapshots are separate JSON copies of the current world under Mod / Snapshots. They do not replace any save slot.");
   ActionButton(page,"Open Save Slots",()=>{close();game.GetType().GetMethod("ShowSaveSlots",Flags).Invoke(game,null);return "Save slots";},false);
   ActionButton(page,"Create World Snapshot",()=>{
    var dir=Directory.CreateDirectory(Path.Combine(folder,"Snapshots"));
    string path=Path.Combine(dir.FullName,DateTime.Now.ToString("yyyyMMdd-HHmmss-fff")+".json");
    File.WriteAllText(path,SaveSystem.Serialize(world));return "Saved "+Path.GetFileName(path);},false);
  }
 }
}
