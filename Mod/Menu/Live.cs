using System.Reflection;
using Cultivation.Sim.Worlds;
using Godot;
using Cultivation.Sim;
using Cultivation.Sim.Characters;
using Cultivation.Sim.Persistence;
namespace AscensionMenu;
public sealed partial class Editor {
 public static bool AwaitCanvas(object sheet){
  var layer=(Control)sheet;
  var viewport=layer.GetChild<SubViewport>(0);
  if(viewport.IsInsideTree())return false;
  Callable.From(()=>{if(GodotObject.IsInstanceValid(layer)&&layer.IsInsideTree()&&viewport.IsInsideTree())layer.GetType().GetMethod("Fit",Flags).Invoke(layer,null);}).CallDeferred();
  return true;
 }
 public static void GameInput(object sender,InputEvent input){
  if(input is not InputEventKey{Pressed:true,Echo:false} key||(key.Keycode!=MenuKey&&key.Keycode!=Key.Insert&&key.Keycode!=Key.Escape&&config.Shortcuts.GetValueOrDefault(key.Keycode)==0))return;
  var game=(Control)sender;
  var type=game.GetType();
  var active=(Control)type.GetField("overlay",Flags).GetValue(game);
  if(active!=null){
   if((key.Keycode==MenuKey||key.Keycode==Key.Insert||key.Keycode==Key.Escape)&&active.HasMeta("ascension_mod")){
    game.GetViewport().SetInputAsHandled();
    active.GetType().GetMethod("Close").Invoke(active,null);
   }
   return;
  }
  if(key.Keycode==Key.Escape||SaveSystem.WritingOut)return;
  var player=(Character)type.GetProperty("Player").GetValue(game);
  if(player==null||!player.Alive)return;
  game.GetViewport().SetInputAsHandled();
  if(key.Keycode!=MenuKey&&key.Keycode!=Key.Insert){
   switch(config.Shortcuts.GetValueOrDefault(key.Keycode)){
    case 1:player.AscensionImmortal^=true;break;case 2:player.AscensionQi^=true;break;case 3:player.Body.AscensionShield^=true;break;
    case 4:player.ModSlay^=true;break;case 5:player.ModWin^=true;break;case 6:player.ModRecharge^=true;break;
   }return;
  }
  ShowLive(game,player);
 }
 static void ShowLive(Control game,Character c){
  game.GetNodeOrNull<Button>("AscensionQuick")?.QueueFree();
  var type=game.GetType();
  var overlayType=type.Assembly.GetType("SandboxCultivation.Ui.Overlays.Overlay");
  var modal=(Control)Activator.CreateInstance(overlayType,Math.Min(Math.Clamp(config.Width,930,1600),(int)game.GetViewportRect().Size.X-72),0,0.75f);
  modal.SetMeta("ascension_mod",true);
  var panel=(VBoxContainer)overlayType.GetField("Body",Flags).GetValue(modal);
  void Cancel()=>overlayType.GetMethod("Close").Invoke(modal,null);
  panel.AddThemeConstantOverride("separation",7);
  var top=Row(panel);top.AddThemeConstantOverride("separation",9);
  var title=Add(top,new Label{Text="Ascension",ThemeTypeVariation="HeaderLabel"});
  title.AddThemeFontSizeOverride("font_size",31);
  Add(top,Text("v0.8","d0aa63"));
  var identity=Add(top,new Label{Text=c.FullName+"    •    "+c.RealmTitle,ClipText=true,HorizontalAlignment=HorizontalAlignment.Center});Grow(identity);
  var search=Add(top,new LineEdit{PlaceholderText="Search powers…",CustomMinimumSize=new Vector2(200,0),ClearButtonEnabled=true});
  Add(top,Btn("Minimize",()=>{
   Cancel();var quick=Add(game,Btn("Ascension   [Ins]",()=>GameInput(game,new InputEventKey{Keycode=Key.Insert,Pressed=true})));quick.Name="AscensionQuick";quick.Position=new Vector2(16,65);quick.ZIndex=100;
  }));
  Add(top,Btn("Close   [Esc]",Cancel));
  var category=Row(panel);
  var deck=Row(panel);deck.AddThemeConstantOverride("separation",14);
  var nav=Add(deck,new VBoxContainer{CustomMinimumSize=new Vector2(196,0)});
  var tabs=Add(deck,new TabContainer{TabsVisible=false,CustomMinimumSize=new Vector2(0,Math.Clamp(game.GetViewportRect().Size.Y-232,405,604))});
  Grow(tabs);
  var manager=new Manager(game,c,tabs,Cancel);
  title.Modulate=new Color(Manager.Accents[Math.Clamp(config.Accent,0,3)]);
  Move8(title,panel,modal,game);
  var palette=Math.Clamp(config.Accent,0,3);
  var surface=new StyleBoxFlat{BgColor=new Color(new[]{"1d1a22","102624","2c191f","141e31"}[palette]),BorderColor=new Color(title.Modulate,.46f),BorderWidthTop=2,ContentMarginLeft=12,ContentMarginRight=12,ContentMarginTop=7,ContentMarginBottom=5};
  tabs.AddThemeStyleboxOverride("panel",surface);
  if(c.IsBeast||c.IsGhost||c.IsArtifactSpirit){
   manager.Limited7();manager.HeroTitle=identity;manager.Status=Add(panel,Text("Other Lives","94c9ba"));
   manager.Navigation(category,nav,search,Add(panel,new Button{Visible=false}));
   type.GetMethod("OpenOverlay").Invoke(game,new object[]{modal});return;
  }
  manager.Build();
  var summary=Add(tabs,new VBoxContainer{Name="Bonuses"});
  var blood=Add(tabs,new VBoxContainer{Name="Bloodlines"});
  var body=Add(tabs,new VBoxContainer{Name="Physiques"});
  var p=c.Physique;
  Add(summary,Text("ACTIVE GIFTS","ffda89"));
  void Metric(string key,string value){var line=Row(summary);Name(line,key);Add(line,Text(value,"94c9ba"));}
  Metric("Primary bloodline",Bloodlines.Of(c)?.Name??"None");
  Metric("Primary physique",c.BornPhysique.Name);
  Metric("Extra bloodlines / physiques",$"{c.AscensionLines?.Length??0} / {c.AscensionBodies?.Length??0}");
  Metric("Blood healing / travel",$"×{Bloodlines.Healing(c):0.##} / ×{Bloodlines.Travel(c):0.##}");
  Metric("Blood and physique lifespan",$"{Bloodlines.Lifespan(c)+p.LifespanYears:+0;-0;0} years");
  Metric("Physique cultivation",$"×{p.CultivationMultiplier:0.##}");
  Metric("Breakthrough / tribulation",$"{p.BreakthroughBonus:+0%;-0%;0%} / {p.TribulationBonus:+0%;-0%;0%}");
  Add(summary,Text("ADDITIONAL ATTRIBUTES","ffda89"));
  var stats=Attributes.Names.Select((n,i)=>n+" +"+(c.Attributes.AscensionBonus?[i]??0));
  Add(summary,Text(string.Join("    ",stats))).AutowrapMode=TextServer.AutowrapMode.WordSmart;
  Add(summary,Text("Choose Bloodlines or Physiques to edit extra gifts. Apply saves both selections.")).AutowrapMode=TextServer.AutowrapMode.WordSmart;
  var purityRow=Row(blood);Name(purityRow,"Shared bloodline purity (%)");
  var purity=Num(purityRow,(int)Math.Round(c.BloodlinePurity),0,100);
  bool editPurity=false;purity.ValueChanged+=v=>editPurity=true;
  var primary=Bloodlines.Of(c)?.Species??c.Bloodline;
  var lines=Choose(blood,Bloodlines.All.OrderBy(x=>x.Name).Select(x=>new Gift(x.Species,x.Name,Bloodlines.FullEffects(x))).ToArray(),c.AscensionLines,()=>primary,"If you have no bloodline, your first pick becomes primary. Clear removes extras.");
  var extras=Choose(body,GameData.Physiques.Where(x=>x.Id!="ordinary"&&(!SecretBodies.IsSecret(x.Id)||SecretBodies.Of(x.Id)!=null)).OrderBy(x=>x.Name).Select(x=>new Gift(x.Id,x.Name,string.Join(" · ",x.Effects()))).ToArray(),c.AscensionBodies,()=>c.PhysiqueId,"Extra bodies add bonuses. Your original body and cultivation path stay in place.");
  var bottom=Row(panel);var status=Add(bottom,Text("Insert or Esc closes without applying.","94c9ba"));Grow(status);status.ClipText=true;
  var applyGifts=Add(bottom,Btn("Apply",()=>{
   if(SaveSystem.WritingOut){status.Text="Wait for saving to finish.";return;}
   if(type.GetProperty("Player").GetValue(game)!=c){Cancel();return;}
   manager.BeforeEdit();var main=primary??lines.Picked.FirstOrDefault();
   if(primary==null&&main!=null){c.Bloodline=main;c.BloodlinePurity=purity.Value>0?purity.Value:100;}
   else if(editPurity&&primary!=null)c.BloodlinePurity=purity.Value;
   string[] activeLines=lines.Picked.Where(id=>id!=main).ToArray();
   string[] activeBodies=extras.Picked.Where(id=>id!=c.PhysiqueId).ToArray();
   c.AscensionLines=activeLines.Length==0?null:activeLines;
   c.AscensionBodies=activeBodies.Length==0?null:activeBodies;
   c.Attributes.AscensionBonus=null;
   typeof(Bloodlines).GetMethod("Recompute",BindingFlags.Static|BindingFlags.NonPublic).Invoke(null,new object[]{c});
   Cancel();type.GetMethod("Refresh",Type.EmptyTypes).Invoke(game,null);
  }));applyGifts.Modulate=new Color("ffda89");
  if(config.Font!=17)foreach(var n in tabs.FindChildren("*","Control",true,false).OfType<Control>())if(n is Button or Label or LineEdit)n.AddThemeFontSizeOverride("font_size",Math.Clamp(config.Font,14,20));
  manager.HeroTitle=identity;manager.Status=status;manager.Footer(bottom);
  manager.Navigation(category,nav,search,applyGifts);
  type.GetMethod("OpenOverlay").Invoke(game,new object[]{modal});
 }
}











