using Godot;
using Cultivation.Sim;
using Cultivation.Sim.Characters;
using Cultivation.Sim.Cultivation;
using Attr=Cultivation.Sim.Characters.Attributes;
namespace AscensionMenu;
public sealed partial class Editor {
  readonly Dictionary<Button,Shortcut> paused=new();
 Control overlay; Action commit;int slot=1; int tab;
 static Label Text(string t,string color="eadfc8")=>new Label{Text=t,Modulate=new Color(color)};
 static T Add<T>(Node parent,T child)where T:Node{parent.AddChild(child);Help106(parent,child);return child;}
 static HBoxContainer Row(Node parent)=>Add(parent,new HBoxContainer());
 static void Grow(Control c)=>c.SizeFlagsHorizontal=Control.SizeFlags.ExpandFill;
 static void Name(Node row,string t)=>Grow(Add(row,Text(t)));
 static CheckBox Check(Node p,string t,bool v)=>Add(p,new CheckBox{Text=t,ButtonPressed=v});
 static SpinBox Num(Node p,int v,int min,int max)=>Add(p,new SpinBox{MinValue=min,MaxValue=max,Value=v,CustomMinimumSize=new Vector2(120,0)});
 static OptionButton Pick(Node p,string caption,IEnumerable<string> values,int index){
  var row=Row(p);Add(row,Text(caption)).CustomMinimumSize=new Vector2(165,0);
  var box=Add(row,new OptionButton{FitToLongestItem=false,ClipText=true});Grow(box);
  foreach(var value in values)box.AddItem(value);
  box.Selected=Math.Max(index,0);return box;
 }
  void Close(){
  foreach(var pair in paused)if(GodotObject.IsInstanceValid(pair.Key))pair.Key.Shortcut=pair.Value;
  paused.Clear();overlay?.QueueFree();overlay=null;commit=null;
 }
 sealed record Template10(int Version,Dictionary<string,int> Values,bool Exact,string Body,string Line,string[] Lines,string[] Bodies,Dictionary<Element,int> Roots,bool Custom,int BP,int RP,int Realm,int Talent,int[] Inborn=null);
 void Open(){
  if(overlay!=null){Close();return;}
  foreach(var b in screen.FindChildren("*","Button",true,false).OfType<Button>())
   if(b.Shortcut!=null&&!b.Text.Contains("Character Mod")){paused[b]=b.Shortcut;b.Shortcut=null;}
  var shade=Add(screen,new ColorRect{Color=new Color(0,0,0,0.72f),ZIndex=80});
  overlay=shade;shade.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
  var center=Add(shade,new CenterContainer());center.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
  var panel=Add(center,new PanelContainer());
  var size=screen.GetViewportRect().Size;
  panel.CustomMinimumSize=new Vector2(Math.Min(800,size.X-32),Math.Min(660,size.Y-28));
  panel.AddThemeStyleboxOverride("panel",new StyleBoxFlat{BgColor=new Color("152327"),BorderColor=new Color("ad9058"),BorderWidthTop=2,BorderWidthBottom=2,ContentMarginLeft=22,ContentMarginRight=22,ContentMarginTop=15,ContentMarginBottom=15});
  var col=Add(panel,new VBoxContainer());col.AddThemeConstantOverride("separation",9);
  var title=Row(col);Grow(Add(title,Text("CHARACTER MOD     /     1.0.8","ffda89")));Add(title,Btn("Close",Close));
#if ASCENSION_MOBILE
  Add(title,Btn("Info",()=>InspectMobile(shade)));
#endif
  var tabs=Add(col,new TabContainer{SizeFlagsVertical=Control.SizeFlags.ExpandFill});
  VBoxContainer Page(string name){
   var scroll=Add(tabs,new ScrollContainer{Name=name,HorizontalScrollMode=ScrollContainer.ScrollMode.Disabled});
   var page=Add(scroll,new VBoxContainer());Grow(page);page.AddThemeConstantOverride("separation",7);return page;
  }
  var stats=Page("Attributes");var gifts=Page("Gifts");var root=Page("Roots");var rules=Page("Rules");var bloodPage=Page("Bloodlines");var bodyPage=Page("Physiques");
  var startOptions=Starting(Page("Journey"));
  tabs.CurrentTab=tab;tabs.TabChanged+=v=>tab=(int)v;
  var exact=Check(stats,"Exact attributes   /   override bonuses and limits (1–9999)",o.Exact);
  var locked=new Dictionary<string,CheckBox>();
  var entries=new Dictionary<string,SpinBox>();
  foreach(var key in Attr.Names){
   var row=Row(stats);Name(row,key);var input=Num(row,B.Attributes[key],1,9999);entries[key]=input;locked[key]=Check(row,"Lock",false);
   Add(row,Btn("Max",()=>input.Value=100));input.ValueChanged+=v=>{if(v<20||v>100)exact.ButtonPressed=true;};
  }
  var mass=Row(stats);var all=Num(mass,100,1,9999);
  void Set(int value){foreach(var n in entries.Values)n.Value=value;}
  Add(mass,Btn("Set All",()=>{if(all.GetLineEdit().HasFocus())all.Apply();Set((int)all.Value);}));Add(mass,Btn("Max All",()=>Set(100)));Add(mass,Btn("Reset All",()=>Set(50)));
  Add(stats,Text("With extra gifts, stats are base values before bonuses.","94c9ba"));
  var bodies=GameData.Physiques.OrderBy(x=>x.Name).ToList();
  var body=Pick(gifts,"Physique",bodies.Select(x=>x.Name+(SecretBodies.IsSecret(x.Id)?"  *":"")),bodies.FindIndex(x=>x.Id==B.PhysiqueId));
  var dormant=Pick(gifts,"Dormant body",new[]{"Random","None"}.Concat(bodies.Select(x=>x.Name)),o.Dormant==""?0:o.Dormant=="-"?1:bodies.FindIndex(x=>x.Id==o.Dormant)+2);
  var lines=Bloodlines.All.OrderBy(x=>x.Name).ToList();
  var blood=Pick(gifts,"Bloodline",new[]{"None"}.Concat(lines.Select(x=>x.Name)),lines.FindIndex(x=>x.Species==B.Bloodline)+1);
  SpinBox Number(Node page,string name,int v,int min,int max){var r=Row(page);Name(r,name);return Num(r,v,min,max);}
  var bp=Number(gifts,"Bloodline purity (%)",B.BloodlinePurity,1,100);
  var talent=Pick(gifts,"Battle talent",BattleTalents.Names,B.BattleTalent);
  var foundation=Number(gifts,"Dao foundation (0 = use game settings)",o.Foundation,0,100);
  var realm=Pick(gifts,"Starting realm",Enum.GetNames<MajorRealm>().Select(n=>System.Text.RegularExpressions.Regex.Replace(n,"(?<=[a-z])(?=[A-Z])"," ")),(int)B.BeginAt);
  Add(gifts,Text("* Secret body. Realms above Foundation Building are experimental.","ffda89"));
  Add(gifts,Text("Choose primary gifts here. Add more in Bloodlines and Physiques."));
  var inborn=Fold102(gifts,"Inborn Gifts & Fate");
  OptionButton Select106<T>(string label,T current,Func<T,string> title) where T:struct,Enum{
   var all=Enum.GetValues<T>();return Pick(inborn,label,all.Select(title),Array.IndexOf(all,current));
  }
  var eyes106=Select106("Special eyes",B.Eyes,x=>InbornGifts.Of(x).Name);
  var bone106=Select106("Dao bone",B.Bone,x=>InbornGifts.Of(x).Name);
  var dao106=Select106("Plain bone Dao",B.BoneDao,x=>x.ToString());
  var soul106=Select106("Soul nature",B.SoulNature,x=>InbornGifts.Of(x).Name);
  var fate106=Select106("Star fate",B.Fate,x=>Fates.Of(x).Name);
  var set108=Add(inborn,Text("","a1cbbd"));set108.AutowrapMode=TextServer.AutowrapMode.WordSmart;
  DaoPath[] Match108()=>GiftSets.DaosOf(bodies[body.Selected]).Intersect(GiftSets.DaosOf((SpecialEyes)Enum.GetValues<SpecialEyes>()[eyes106.Selected])).ToArray();
  void ShowSet108(long _){
   var d=Match108().Intersect(InbornGifts.DaosOf(Enum.GetValues<DaoBone>()[bone106.Selected],Enum.GetValues<DaoPath>()[dao106.Selected])).ToArray();
   set108.Text=d.Length==0?"No shared Dao set":GiftSets.Name(d[0])+" · "+GiftSets.Effect(d[0]);
  }
  foreach(var ctrl in new[]{body,eyes106,bone106,dao106})ctrl.ItemSelected+=ShowSet108;
  Add(inborn,Btn("Match Gift Set",()=>{
   foreach(var eye in Enum.GetValues<SpecialEyes>())foreach(var dao in GiftSets.DaosOf(bodies[body.Selected]).Intersect(GiftSets.DaosOf(eye)))
    foreach(var bone in Enum.GetValues<DaoBone>())if(bone!=DaoBone.None&&InbornGifts.DaosOf(bone,dao).Contains(dao)){
     eyes106.Selected=Array.IndexOf(Enum.GetValues<SpecialEyes>(),eye);bone106.Selected=Array.IndexOf(Enum.GetValues<DaoBone>(),bone);
     dao106.Selected=Array.IndexOf(Enum.GetValues<DaoPath>(),dao);ShowSet108(0);return;
    }
   set108.Text="No compatible eyes and bone for this physique.";
  })).TooltipText="Stage eyes and a bone that share your selected physique's Dao. Apply to confirm.";
  if(body.Selected>=0)ShowSet108(0);
  var start108=Fold102(gifts,"Sea & New Origins");
  var race108=Pick(start108,"Race",new[]{"Keep current","Jiaoren","Human"},0);
  var origins108=new[]{Cultivation.Sim.Worlds.Origin.CoralChild,Cultivation.Sim.Worlds.Origin.FarIslander,Cultivation.Sim.Worlds.Origin.SoldYoung};
  var origin108=Pick(start108,"Origin",new[]{"Keep current","Coral town child","Far islander","Sold young"},0);
  var vow108=Check(start108,"Vow of Self Reliance",B.Vows.Contains(LifeVow.SelfReliance));
  Add(start108,Text("Choose a matching world. Native origin rules still apply.")).AutowrapMode=TextServer.AutowrapMode.WordSmart;
  var picks106=new[]{eyes106,bone106,dao106,soul106,fate106};
  for(int k=0;k<picks106.Length;k++)picks106[k].Name="Inborn106"+k;
  var extraLines=Choose(bloodPage,lines.Select(x=>new Gift(x.Species,x.Name,Bloodlines.FullEffects(x))).ToArray(),o.ExtraLines,()=>blood.Selected>0?lines[blood.Selected-1].Species:null,"All active lines share purity. Hover for effects. All and Clear affect visible rows.");
  var extraBodies=Choose(bodyPage,bodies.Where(x=>x.Id!="ordinary"&&(!SecretBodies.IsSecret(x.Id)||SecretBodies.Of(x.Id)!=null)).Select(x=>new Gift(x.Id,x.Name,string.Join(" · ",x.Effects()))).ToArray(),o.ExtraBodies,()=>bodies[body.Selected].Id,"Extra bodies grant bonuses and tags. Only the primary body controls paths.");
  blood.ItemSelected+=_=>extraLines.Refresh();body.ItemSelected+=_=>extraBodies.Refresh();
  var rp=Number(root,"Root purity (%)",B.RootPurity,20,100);
  var custom=Check(root,"Custom affinities   /   override the standard root picker",o.Custom.Count>0);
  var grade=Add(root,Text("","94c9ba"));
  var affinities=new Dictionary<Element,SpinBox>();
  void Describe(){
   var r=new SpiritualRoot{Affinities=affinities.Where(x=>x.Value.Value>0).Select(x=>new RootAffinity{Element=x.Key,Purity=(int)x.Value.Value}).ToList()};
   grade.Text="Custom grade: "+r.Grade+"     /     0 removes an element";
  }
  foreach(var el in elements){
   var num=Number(root,el.ToString(),o.Custom.Count>0?o.Custom.GetValueOrDefault(el):B.RootElements.Contains(el)?B.RootPurity:0,0,100);
   affinities[el]=num;num.ValueChanged+=_=>{custom.ButtonPressed=true;Describe();};
  }
  Describe();
  var free=Check(rules,"Unlimited Creation Points",o.Free);
  var vows=Check(rules,"Disable Vow Requirements",o.Vows);
  var unlock=Check(rules,"Unlock All Physiques",o.Bodies);
  var secrets=Check(rules,"Unlock Secret Bodies",o.Secrets);
  var traits=Check(rules,"Unlimited Traits   /   keep opposed traits exclusive",o.Traits);
  Add(rules,Text("Use Nature on the creation screen to choose traits.","94c9ba"));
  Add(rules,Text("These choices only affect this build. Difficulty stays unchanged."));
  var status=Add(col,Text("Choose your fate   /   "+B.Difficulty,"94c9ba"));status.ClipText=true;
  var overview=Add(stats,Text("","98d9c1"));overview.AutowrapMode=TextServer.AutowrapMode.WordSmart;
  var details102=Fold102(stats,"Live preview · final stats and bonus breakdown");
  var detailsLabel=Add(details102,Text("","eadfc8"));detailsLabel.AutowrapMode=TextServer.AutowrapMode.WordSmart;
  void Preview10(){
   overview.Text=(exact.ButtonPressed?"Exact":"Base")+" attributes   /   "+string.Join("   ",entries.Select(x=>x.Key+" "+(int)x.Value.Value));
   if(!details102.IsVisibleInTree())return;
   var main=bodies[body.Selected];var baseStats=Stacks.Stats(main);
   var extras=bodies.Where(x=>x.Id!=main.Id&&extraBodies.Picked.Contains(x.Id)).ToArray();
   var selected=lines.Where(x=>extraLines.Picked.Contains(x.Species)||blood.Selected>0&&x==lines[blood.Selected-1]).OrderByDescending(x=>blood.Selected>0&&x==lines[blood.Selected-1]).ToArray();
   var multi=extras.Length>0||selected.Length>1;
   var keys=Attr.Names;
   var final=keys.Select((key,i)=>multi?(int)entries[key].Value+baseStats[i]:exact.ButtonPressed?(int)entries[key].Value:Math.Clamp((int)entries[key].Value+baseStats[i],1,100)).ToArray();
   var rows=new List<string>();
   string DescribeStats(int[] a)=>string.Join("   ",a.Select((v,i)=>v==0?"":keys[i]+" "+v.ToString("+0;-0")).Where(s=>s.Length>0).DefaultIfEmpty("No direct stat bonus"));
   bool applied=multi||!exact.ButtonPressed;
   rows.Add(main.Name+" · "+DescribeStats(baseStats));
   foreach(var line in selected){
    var values=keys.Select(k=>(int)Math.Round(line.Attributes.GetValueOrDefault(k)*bp.Value/100)).ToArray();
    rows.Add(line.Name+" · "+DescribeStats(values));
    if(applied)for(int i=0;i<final.Length;i++)final[i]+=values[i];
   }
   foreach(var gift in extras){
    var values=Stacks.Stats(gift).Select(x=>Math.Max(0,x)).ToArray();
    rows.Add(gift.Name+" · "+DescribeStats(values));
    for(int i=0;i<final.Length;i++)final[i]+=values[i];
   }
   var roots=custom.ButtonPressed?string.Join(", ",affinities.Where(x=>x.Value.Value>0).Select(x=>x.Key+" "+x.Value.Value+"%")):string.Join(", ",B.RootElements.Select(x=>x+" "+rp.Value+"%"));
   detailsLabel.Text="Projected start   /   "+string.Join("   ",keys.Select((k,i)=>k+" "+Math.Max(1,final[i])))+"\n"+(applied?"Base plus gifts before journey effects.":"Exact values override the listed gifts.")+"\n"+string.Join("\n",rows)+"\nRoot affinities · "+(roots.Length>0?roots:"None")+" (separate from attributes)";
  }
  details102.VisibilityChanged+=Preview10;
  extraBodies.Changed=extraLines.Changed=Preview10;
  bp.ValueChanged+=_=>Preview10();rp.ValueChanged+=_=>Preview10();
  var initial102=entries.ToDictionary(x=>x.Key,x=>x.Value.Value);
  Add(details102,Btn("Reset Attributes",()=>{foreach(var (k,v) in initial102)entries[k].Value=v;}));
  Add(root,Btn("Reset Roots",()=>{foreach(var (el,x) in affinities)x.Value=o.Custom.Count>0?o.Custom.GetValueOrDefault(el):B.RootElements.Contains(el)?B.RootPurity:0;rp.Value=B.RootPurity;custom.ButtonPressed=o.Custom.Count>0;Describe();}));
  foreach(var x in entries.Values)x.ValueChanged+=_=>Preview10();exact.Toggled+=_=>Preview10();Preview10();
  var randomRow=Row(stats);
  Add(randomRow,Btn("Roll Unlocked",()=>{foreach(var (key,b) in entries)if(!locked[key].ButtonPressed)b.Value=Random.Shared.Next(20,101);}));
  Add(randomRow,Btn("Max Exact",()=>{exact.ButtonPressed=true;Set(9999);}));
  Add(randomRow,Btn("Clear Extras",()=>{extraLines.Picked.Clear();extraBodies.Picked.Clear();extraLines.Refresh();extraBodies.Refresh();}));
  var plan=Pick(stats,"Creation template",Enumerable.Range(1,5).Select(n=>"Slot "+n),0);
  string TemplatePath()=>Path.Combine(Path.GetDirectoryName(Config),"creation-"+plan.Selected+".json");
  var templateName=Add(stats,new LineEdit{PlaceholderText="Template name",MaxLength=35});
  var summary101=Add(stats,Text("","a6d4be"));summary101.AutowrapMode=TextServer.AutowrapMode.WordSmart;
  void ReadSlot(){templateName.Text=config.Names.GetValueOrDefault("creator-"+plan.Selected,"");try{var t=System.Text.Json.JsonSerializer.Deserialize<Template10>(File.ReadAllText(TemplatePath()));summary101.Text=t.Body+"   /   "+t.Line+"   •   "+t.Lines.Length+" extra lines   •   "+t.Bodies.Length+" extra bodies";}catch{summary101.Text="No readable template";}}
  plan.ItemSelected+=_=>ReadSlot();ReadSlot();
  var buttons10=Row(stats);
  var exchange=Path.Combine(Path.GetDirectoryName(Config),"creation-exchange.json");
  Add(buttons10,Btn("Export",()=>{try{Atomic101(exchange,File.ReadAllText(TemplatePath()));status.Text="Saved creation-exchange.json";}catch{status.Text="Save a template first.";}}));
  Add(buttons10,Btn("Import",()=>{try{if(new FileInfo(exchange).Length>65536)throw new Exception();var data=File.ReadAllText(exchange);var parsed=System.Text.Json.JsonSerializer.Deserialize<Template10>(data);if(parsed?.Version!=1||parsed.Values==null||parsed.Lines==null||parsed.Bodies==null||parsed.Roots==null)throw new Exception();Atomic101(TemplatePath(),data);ReadSlot();status.Text="Imported. Load to review choices.";}catch{status.Text="Check creation-exchange.json.";}}));
  Add(randomRow,Btn("Roll Roots",()=>{foreach(var b in affinities.Values)b.Value=0;affinities.Values.ElementAt(Random.Shared.Next(affinities.Count)).Value=Random.Shared.Next(20,101);custom.ButtonPressed=true;Describe();}));
  Add(buttons10,Btn("Archive Slot",()=>{if(File.Exists(TemplatePath())){File.Move(TemplatePath(),TemplatePath()+"."+DateTime.UtcNow.Ticks+".archive");config.Names.Remove("creator-"+plan.Selected);Store();ReadSlot();}}));
  Add(buttons10,Btn("Save Template",()=>{try{
   var record=new Template10(1,entries.ToDictionary(x=>x.Key,x=>(int)x.Value.Value),exact.ButtonPressed,bodies[body.Selected].Id,blood.Selected==0?"":lines[blood.Selected-1].Species,extraLines.Picked.ToArray(),extraBodies.Picked.ToArray(),affinities.ToDictionary(x=>x.Key,x=>(int)x.Value.Value),custom.ButtonPressed,(int)bp.Value,(int)rp.Value,realm.Selected,talent.Selected,picks106.Select(x=>x.Selected).ToArray());
   Atomic101(TemplatePath(),System.Text.Json.JsonSerializer.Serialize(record));config.Names["creator-"+plan.Selected]=templateName.Text.Trim();Store();ReadSlot();status.Text="Saved attributes, gifts, roots, realm and talent.";
  }catch(Exception e){status.Text=e.Message;}}));
  Add(buttons10,Btn("Load Template",()=>{try{
   var t=System.Text.Json.JsonSerializer.Deserialize<Template10>(File.ReadAllText(TemplatePath()));
   var bi=bodies.FindIndex(x=>x.Id==t.Body);var li=lines.FindIndex(x=>x.Species==t.Line);
   if(t.Version!=1||bi<0||li<0&&t.Line!=""||t.Lines.Any(id=>!lines.Any(x=>x.Species==id))||t.Bodies.Any(id=>!bodies.Any(x=>x.Id==id))||entries.Keys.Any(k=>!t.Values.ContainsKey(k)||t.Values[k]<1||t.Values[k]>9999)||t.Realm<0||t.Realm>=realm.ItemCount||t.Talent<0||t.Talent>=talent.ItemCount||t.Roots==null)throw new Exception("Incompatible template.");
   if(t.Inborn!=null){
    if(t.Inborn.Length!=5||t.Inborn.Where((v,k)=>v<0||v>=picks106[k].ItemCount).Any())throw new Exception("Invalid gifts.");
    for(int k=0;k<5;k++)picks106[k].Selected=t.Inborn[k];
   }
   foreach(var (key,b) in entries)b.Value=t.Values[key];exact.ButtonPressed=t.Exact;
   body.Selected=bi;blood.Selected=li+1;extraLines.Picked.Clear();extraBodies.Picked.Clear();extraLines.Picked.UnionWith(t.Lines);extraBodies.Picked.UnionWith(t.Bodies);extraBodies.Refresh();extraLines.Refresh();
   foreach(var (k,b) in affinities)b.Value=t.Roots.GetValueOrDefault(k);
   custom.ButtonPressed=t.Custom;bp.Value=t.BP;rp.Value=t.RP;realm.Selected=t.Realm;talent.Selected=t.Talent;Describe();Preview10();status.Text="Template loaded. Review before applying.";
  }catch(Exception e){status.Text=e.Message;}}));
  void Apply(){
   foreach(var n in entries.Values.Concat(affinities.Values).Concat(new[]{bp,rp,foundation}))if(n.GetLineEdit().HasFocus())n.Apply();
   var journey=startOptions();var phy=bodies[body.Selected];
   if(SecretBodies.IsSecret(phy.Id)&&!secrets.ButtonPressed&&!earned.Contains(phy.Id))throw new Exception("Unlock Secret Bodies or select another physique.");
   if(!unlock.ButtonPressed&&!SecretBodies.IsSecret(phy.Id)&&phy.Weight<=0)throw new Exception("Enable Unlock All Physiques.");
   if(dormant.Selected>=2 && bodies[dormant.Selected-2].Id==phy.Id)throw new Exception("Choose a different dormant body.");
   var map=custom.ButtonPressed?affinities.Where(x=>x.Value.Value>0).ToDictionary(x=>x.Key,x=>(int)x.Value.Value):new();
   if(custom.ButtonPressed&&map.Count==0)throw new Exception("Choose an element or use None in the standard picker.");
   if(map.Count>0 && phy.Closes(CultivationPath.Qi))throw new Exception("This physique blocks Qi. Disable custom affinities.");
   if(!exact.ButtonPressed&&entries.Values.Any(x=>x.Value<20||x.Value>100))throw new Exception("Enable Exact Attributes for values outside 20–100.");
   if(blood.Selected==0&&extraLines.Picked.Count>0)blood.Selected=lines.FindIndex(x=>extraLines.Picked.Contains(x.Species))+1;
   var moreLines=lines.Where(x=>extraLines.Picked.Contains(x.Species)&&x.Species!=(blood.Selected==0?null:lines[blood.Selected-1].Species)).Select(x=>x.Species).ToArray();
   var moreBodies=bodies.Where(x=>x.Id!=phy.Id&&extraBodies.Picked.Contains(x.Id)).Select(x=>x.Id).ToArray();
   if(!secrets.ButtonPressed&&moreBodies.Any(id=>SecretBodies.IsSecret(id)&&!earned.Contains(id)))throw new Exception("Enable Unlock Secret Bodies or remove the extra secret bodies.");
   if(dormant.Selected>=2&&moreBodies.Contains(bodies[dormant.Selected-2].Id))throw new Exception("An active body cannot also be dormant.");
   o=new Options{Journey=journey,ExtraBodies=moreBodies,ExtraLines=moreLines,Free=free.ButtonPressed,Secrets=secrets.ButtonPressed,Bodies=unlock.ButtonPressed,Vows=vows.ButtonPressed,Traits=traits.ButtonPressed,Exact=exact.ButtonPressed,Foundation=(int)foundation.Value,Dormant=dormant.Selected==0?"":dormant.Selected==1?"-":bodies[dormant.Selected-2].Id,Custom=map};
   B.Attributes=entries.ToDictionary(x=>x.Key,x=>(int)x.Value.Value);
   if(race108.Selected>0)B.Race=race108.Selected==1?Race.Jiaoren:Race.Human;
   if(origin108.Selected>0)B.Origin=origins108[origin108.Selected-1];
   if(vow108.ButtonPressed&&!B.Vows.Contains(LifeVow.SelfReliance))B.Vows.Add(LifeVow.SelfReliance);
   if(!vow108.ButtonPressed)B.Vows.Remove(LifeVow.SelfReliance);
   B.Eyes=Enum.GetValues<SpecialEyes>()[eyes106.Selected];B.Bone=Enum.GetValues<DaoBone>()[bone106.Selected];
   B.BoneDao=Enum.GetValues<DaoPath>()[dao106.Selected];B.SoulNature=Enum.GetValues<SoulNature>()[soul106.Selected];B.Fate=Enum.GetValues<Fate>()[fate106.Selected];
   B.PhysiqueId=phy.Id;B.Bloodline=blood.Selected==0?null:lines[blood.Selected-1].Species;
   B.BloodlinePurity=(int)bp.Value;B.RootPurity=(int)rp.Value;B.BattleTalent=talent.Selected;B.BeginAt=(MajorRealm)realm.Selected;
   if(map.Count>0){
    B.RootElements=map.Keys.ToList();
    B.Root=new SpiritualRoot{Affinities=map.Select(x=>new RootAffinity{Element=x.Key,Purity=x.Value}).ToList()}.Grade;
   }
   Update();
  }
  commit=Apply;
  void Guard(Action a){try{a();}catch(Exception ex){status.Text=ex.GetBaseException().Message;GD.PrintErr(ex.ToString());}}
  var foot=Row(col);var slots=Add(foot,new OptionButton());for(int i=1;i<=5;i++)slots.AddItem("Slot "+i);slots.Selected=slot-1;slots.ItemSelected+=i=>slot=(int)i+1;
  Add(foot,Btn("Save Preset",()=>Guard(()=>{Apply();Save(slot);status.Text="Applied and saved to slot "+slot;})));
  Add(foot,Btn("Load Preset",()=>Guard(()=>{if(!System.IO.File.Exists(Slot(slot))){status.Text="Empty slot";return;}Load(slot);Close();Open();})));
  Grow(Add(foot,new Control()));Add(foot,Btn("Apply",()=>Guard(()=>{Apply();Close();}))).Modulate=new Color("ffda89");
 }
 
}
