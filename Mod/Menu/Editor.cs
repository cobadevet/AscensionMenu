using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text.Json;
using Godot;
using Cultivation.Sim;
using Cultivation.Sim.Characters;
using Cultivation.Sim.Cultivation;
using Attr=Cultivation.Sim.Characters.Attributes;
using File=System.IO.File;
namespace AscensionMenu;

public sealed partial class Editor {
 const BindingFlags Flags=BindingFlags.NonPublic|BindingFlags.Instance;
 readonly Control screen;
 T Field<T>(string key)=>(T)screen.GetType().GetField(key,Flags).GetValue(screen);
 void Run(string key)=>screen.GetType().GetMethod(key,Flags).Invoke(screen,null);
 CharacterBuild B=>Field<CharacterBuild>("build");
 readonly HashSet<string> earned;
 static readonly ConditionalWeakTable<CharacterBuild,Editor> owners=new();
 static readonly ConditionalWeakTable<object,Editor> screens=new();
 static readonly ConditionalWeakTable<object,Editor> lists=new();
 static readonly Element[] elements=Elements.Basic.Concat(Elements.Variant).ToArray();
#if ASCENSION_MOBILE
 static string folder=>MobileFolder.Value;
#elif FULL_MERIDIAN
 static string folder=>MeridianStorage.PathName;
 static class MeridianStorage {
  internal static readonly string PathName=Prepare();
  static string Prepare(){
   var location=Path.GetDirectoryName(typeof(Editor).Assembly.Location);
   var game=Path.GetFullPath(Path.Combine(location,"../../.."));
   var output=Directory.CreateDirectory(Path.Combine(game,"Meridian","config","cobadevet.ascensionmenu")).FullName;
   var old=Path.Combine(game,"Mod");
   if(!File.Exists(Path.Combine(output,"migration-v1"))&&Directory.Exists(old)){
    foreach(var f in Directory.EnumerateFiles(old,"*.json").Where(x=>Path.GetFileName(x)=="settings.json"||Path.GetFileName(x).StartsWith("build-"))){
     var dest=Path.Combine(output,Path.GetFileName(f));if(!File.Exists(dest))File.Copy(f,dest);
    }
    File.WriteAllText(Path.Combine(output,"migration-v1"),"Imported settings and creation presets.");
   }
   return output;
  }
 }
#else
 static readonly string folder=Path.GetDirectoryName(typeof(Editor).Assembly.Location);
#endif
 public sealed class Options {
  public LaunchSix Journey{get;set;}=new();
  public string[] ExtraBodies {get;set;}=[];
  public string[] ExtraLines {get;set;}=[];
  public bool Free {get;set;}=true;
  public bool Secrets {get;set;}=true;
  public bool Bodies {get;set;}=true;
  public bool Vows {get;set;}=true;
  public bool Exact {get;set;}
  public bool Traits {get;set;}=true;
  public string Dormant {get;set;}="";
  public int Foundation {get;set;}
  public Dictionary<Element,int> Custom {get;set;}=new();
 }
 Options o=new();
 Editor(Control s){screen=s;earned=new(B.Unlocked);owners.Add(B,this);screens.Add(s,this);Unlock();}
 void Unlock(){
  B.Unlocked=new(earned);
  if(o.Secrets) B.Unlocked.UnionWith(SecretBodies.All.Select(x=>x.PhysiqueId));
  lists.Add(B.Unlocked,this);
 }
 public static IEnumerable<PhysiqueDef> Physiques(IReadOnlyCollection<string> unlocked){
  var normal=PointBuy.Physiques(unlocked);
  return unlocked!=null && lists.TryGetValue(unlocked,out var e)&&e.o.Bodies?
   normal.Concat(GameData.Physiques.Where(p=>!SecretBodies.IsSecret(p.Id))).DistinctBy(p=>p.Id):normal;
 }
 public static int Limit(object s)=>screens.TryGetValue(s,out var e)&&e.o.Traits?100:3;
 public static string Problem(CharacterBuild b){
  if(!owners.TryGetValue(b,out var e))return PointBuy.Problem(b);
  var opt=e.o;
  if(opt.ExtraLines.Length>0&&b.Bloodline==null)return "Choose a primary bloodline or clear Bloodlines in Character Mod.";
  if(!opt.Free && PointBuy.Remaining(b)<0)return $"It costs {PointBuy.Cost(b)} points; you have {PointBuy.Available(b)}.";
  int needed=Difficulties.VowsNeeded(b.Difficulty);
  if(!opt.Vows && LifeVows.Sworn(b)<needed)return $"This difficulty requires {needed} vow points.";
  if(!opt.Traits && b.Traits.Count>3)return "Choose up to three traits.";
  if(b.Traits.Any(t=>b.Traits.Any(u=>CharacterFactory.Opposed(t,u))))return "Remove opposing traits.";
  if(!opt.Exact && b.Attributes.Values.Any(v=>v<20||v>100))return "Use Exact Attributes for values outside 20–100.";
    if(opt.Custom.Count>0){
   var r=new SpiritualRoot{Affinities=opt.Custom.Select(x=>new RootAffinity{Element=x.Key,Purity=x.Value}).ToList()};
   var phy=GameData.Physique(b.PhysiqueId);
   if(phy.Closes(CultivationPath.Qi))return "This physique blocks a custom root.";
   if(phy.Elemental&&!phy.Fits(r))return phy.NeedsText();
   if(SecretBodies.IsSecret(phy.Id)&&!b.Unlocked.Contains(phy.Id))return "Enable Unlock Secret Bodies.";
   if(b.Vows.Contains(LifeVow.EternalBody)&&PointBuy.PhysiqueCost(phy)>=0)return "Eternal Body needs a lesser physique.";
   return LifeVows.Problem(b.Vows,b.Congenital);
  }
  var share=b.Gifts;var d=b.Difficulty;var a=b.Attributes;var t=b.Traits;
  try{
   if(opt.Free)b.Gifts=GiftShare.Many;
   b.Difficulty=Difficulty.Sandbox;b.Attributes=a.ToDictionary(x=>x.Key,x=>Math.Clamp(x.Value,20,100));b.Traits=t.Take(3).ToList();
   return PointBuy.Problem(b);
  }finally{b.Gifts=share;b.Difficulty=d;b.Attributes=a;b.Traits=t;}
 }
 public static Character Finish(Character c,object s){
  if(!screens.TryGetValue(s,out var e))return c;
  var opt=e.o;
  if(opt.Exact)foreach(var key in Attr.Names)typeof(Attr).GetProperty(key).SetValue(c.Attributes,e.B.Attributes[key]);
  if(opt.Dormant!="")c.DormantPhysiqueId=opt.Dormant=="-"?null:opt.Dormant;
  if(opt.Foundation>0)c.Foundation=opt.Foundation;
  if(opt.Custom.Count>0)c.Root.Affinities=opt.Custom.Select(x=>new RootAffinity{Element=x.Key,Purity=x.Value}).ToList();
  Stacks.Apply(c,e.B,opt.ExtraBodies,opt.ExtraLines);
  return c;
 }
 public static void Refresh(object s){
  if(!screens.TryGetValue(s,out var e))return;
  var b=e.B;
  var labels=e.Field<VBoxContainer>("natureBox").GetChildren().OfType<Label>().ToArray();
  if(labels.Length>=2)labels[1].Text=e.o.Traits?"Choose any number of compatible traits. Leave empty for a random nature.":"Choose up to three compatible traits.";
  if(e.o.Free){
   e.Field<Label>("buyNote").Text=$"Unlimited points   /   {b.Difficulty}   /   {Physiques(b.Unlocked).Count()} physiques   /   {Bloodlines.All.Length} bloodlines";
   e.Field<RichTextLabel>("bill").Text=$"Points spent: {PointBuy.Cost(b)}   •   No limit"+(Problem(b) is string err?"\n"+err:"");
  }
  if(e.o.ExtraBodies.Length+e.o.ExtraLines.Length>0){
   var plus=e.o.ExtraLines.Count(x=>x!=b.Bloodline);
   var count=e.o.ExtraBodies.Count(x=>x!=b.PhysiqueId);
   e.Field<Label>("buyNote").Text=$"{(e.o.Free?"Unlimited points":"Point buy")}   /   {count+1} physiques   /   {plus+(b.Bloodline!=null?1:0)} bloodlines   /   Base stats + gifts";
  }
  if(b.Bloodline!=null){
   var pick=e.Field<VBoxContainer>("buyControls").GetChildren().OfType<OptionButton>().LastOrDefault(x=>!x.IsQueuedForDeletion()&&x.ItemCount==3&&x.GetItemText(0).StartsWith("Blood purity"));
   if(pick!=null && !PointBuy.BloodlinePurities.Contains(b.BloodlinePurity)){pick.Selected=-1;pick.Text=$"Bloodline purity: {b.BloodlinePurity}%";}
  }
 }
 public static void Attach(object s){
  var e=new Editor((Control)s);
  var box=e.Field<VBoxContainer>("buyBox");
  var button=Btn("Character Mod   /   F1",e.Open);
#if ASCENSION_MOBILE
  button.Text="Character Editor";button.CustomMinimumSize=new Vector2(0,56);
#endif
  button.Shortcut=new Shortcut{Events=new Godot.Collections.Array{new InputEventKey{Keycode=Key.F1}}};
  button.Modulate=new Color("ffda89");box.AddChild(button);
  Callable.From(()=>{e.Run("FillNature");e.Test();}).CallDeferred();
 }
 static Button Btn(string text,Action run){var b=new Button{Text=text};b.Pressed+=run;return b;}
 public sealed record Preset(Options Settings,Dictionary<string,int> Stats,RootGrade Grade,List<Element> Elements,int Purity,string Body,string Blood,int BloodPurity,int Talent,List<Trait> Nature,MajorRealm Realm,SpecialEyes Eyes=default,DaoBone Bone=default,DaoPath BoneDao=default,SoulNature Soul=default,Fate Fate=default);
 string Slot(int n)=>Path.Combine(folder,$"build-{n}.json");
 void Save(int n){
  var b=B;
  File.WriteAllText(Slot(n),JsonSerializer.Serialize(new Preset(o,b.Attributes,b.Root,b.RootElements,b.RootPurity,b.PhysiqueId,b.Bloodline,b.BloodlinePurity,b.BattleTalent,b.Traits,b.BeginAt,b.Eyes,b.Bone,b.BoneDao,b.SoulNature,b.Fate),new JsonSerializerOptions{WriteIndented=true}));
 }
 void Load(int n){
  var p=JsonSerializer.Deserialize<Preset>(File.ReadAllText(Slot(n)));
  if(p.Settings==null||Attr.Names.Any(k=>p.Stats[k] is <1 or >9999)||!GameData.Physiques.Any(x=>x.Id==p.Body)||p.Blood!=null&&Bloodlines.For(p.Blood)==null||p.Purity is <20 or >100||p.BloodPurity is <1 or >100||!Enum.IsDefined(p.Grade)||!Enum.IsDefined(p.Realm)||p.Talent<0||p.Talent>=BattleTalents.Names.Length||p.Elements.Any(x=>!elements.Contains(x))||p.Nature.Any(x=>!Enum.IsDefined(x))||p.Settings.Custom.Any(x=>!elements.Contains(x.Key)||x.Value is <1 or >100))throw new Exception("Invalid build");
  if(!Enum.IsDefined(p.Eyes)||!Enum.IsDefined(p.Bone)||!Enum.IsDefined(p.BoneDao)||!Enum.IsDefined(p.Soul)||!Enum.IsDefined(p.Fate))throw new Exception("Invalid gifts");
  var b=B;b.Eyes=p.Eyes;b.Bone=p.Bone;b.BoneDao=p.BoneDao;b.SoulNature=p.Soul;b.Fate=p.Fate;o=p.Settings;b.Attributes=p.Stats;b.Root=p.Grade;b.RootElements=p.Elements;b.RootPurity=p.Purity;b.PhysiqueId=p.Body;b.Bloodline=p.Blood;b.BloodlinePurity=p.BloodPurity;b.BattleTalent=p.Talent;b.Traits=p.Nature;b.BeginAt=p.Realm;Update();
 }
 void Update(){
  Unlock();
  var nature=Field<List<Trait>>("nature");nature.Clear();nature.AddRange(B.Traits);
  var begin=Field<OptionButton>("beginAt");
  if(begin.ItemCount>=3){begin.Selected=(int)B.BeginAt<=2?(int)B.BeginAt:-1;if(begin.Selected<0)begin.Text=B.BeginAt.ToString();}
  Run("FillNature");Run("BuyChanged");
 }
}





