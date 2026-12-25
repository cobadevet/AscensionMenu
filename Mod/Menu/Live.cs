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
 public static bool GameInput(object sender,InputEvent input){
  if(input is InputEventKey{Pressed:true,Echo:false,CtrlPressed:true} undo&&undo.Keycode is Key.Z or Key.Y&&sender is Control g&&g.GetViewport().GuiGetFocusOwner() is not (LineEdit or TextEdit)&&g.GetType().GetField("overlay",Flags).GetValue(g) is Control panel10&&panel10.HasMeta("search10")){
   if(panel10.HasMeta("history102")){panel10.GetMeta("history102").AsCallable().Call(undo.Keycode==Key.Y);g.GetViewport().SetInputAsHandled();return true;}}
  if(input is InputEventKey{Pressed:true,CtrlPressed:true,Keycode:Key.F}&&sender is Control source&&source.GetType().GetField("overlay",Flags).GetValue(source) is Control overlay&&overlay.HasMeta("search10")){
   var field=overlay.GetMeta("search10").As<LineEdit>();field.GrabFocus();field.SelectAll();source.GetViewport().SetInputAsHandled();return true;}
  if(input is not InputEventKey{Pressed:true,Echo:false} key)return false;
  if(Capture101>0&&Listen101(key)){((Control)sender).GetViewport().SetInputAsHandled();return true;}
  int custom=config.CustomKeys.Count==0?0:config.CustomKeys.FirstOrDefault(x=>x.Value==Chord101(key)).Key;
  if(custom==0&&(key.Keycode!=Key.F2&&key.Keycode!=MenuKey&&key.Keycode!=Key.Insert&&key.Keycode!=Key.Escape&&config.Shortcuts.GetValueOrDefault(key.Keycode)==0))return false;
  bool quickKey=key.Keycode==Key.F2;
  if(quickKey&&(key.ShiftPressed!=config.ShiftQuick||key.CtrlPressed||key.AltPressed))return false;
  if(custom==0&&!quickKey&&key.Keycode!=Key.Escape&&key.Keycode!=Key.Insert&&key.Keycode!=MenuKey&&((key.ShiftPressed?1:0)+(key.CtrlPressed?2:0)+(key.AltPressed?4:0))!=config.Modifier)return false;
  var game=(Control)sender;
  var type=game.GetType();
  var active=(Control)type.GetField("overlay",Flags).GetValue(game);
  Stacks.Game107=new(game);
  if(active!=null){
   if(key.Keycode==Key.Insert&&BattlePanel107(active)){game.GetViewport().SetInputAsHandled();return true;}
   if((key.Keycode==Key.F2||key.Keycode==MenuKey||key.Keycode==Key.Insert||key.Keycode==Key.Escape)&&active.HasMeta("ascension_mod")){
    game.GetViewport().SetInputAsHandled();
    active.GetType().GetMethod("Close").Invoke(active,null);return true;
   }
   return false;
  }
  if(key.Keycode==Key.Escape||SaveSystem.WritingOut||game.GetViewport().GuiGetFocusOwner() is LineEdit or TextEdit)return false;
  var player=(Character)type.GetProperty("Player").GetValue(game);
  if(player==null||!player.Alive)return false;
  game.GetViewport().SetInputAsHandled();
  if(key.Keycode==Key.F2){QuickPanel9(game,player);return true;}
  if(key.Keycode!=MenuKey&&key.Keycode!=Key.Insert){
   Run9(game,player,custom>0?custom:config.Shortcuts.GetValueOrDefault(key.Keycode));
  return true;
  }
  ShowLive(game,player);return true;
 }
 static void ShowLive(Control game,Character c){
  game.GetNodeOrNull<Button>("AscensionQuick")?.QueueFree();
  var type=game.GetType();
  var overlayType=type.Assembly.GetType("SandboxCultivation.Ui.Overlays.Overlay");
  var modal=(Control)Activator.CreateInstance(overlayType,Math.Min(Math.Clamp(config.Layout switch{1=>960,2=>1080,3=>1240,_=>config.Width==1080&&DisplayServer.WindowGetSize().X>=2400?1190:config.Width},930,1600),(int)game.GetViewportRect().Size.X-72),0,Math.Clamp(config.Shade,35,95)/100f);
  modal.SetMeta("ascension_mod",true);
  var panel=(VBoxContainer)overlayType.GetField("Body",Flags).GetValue(modal);
  void Cancel(){if(config.Remember)Store();overlayType.GetMethod("Close").Invoke(modal,null);}
  panel.AddThemeConstantOverride("separation",7);
  var top=Row(panel);top.AddThemeConstantOverride("separation",9);
  var title=Add(top,new Label{Text="Ascension",ThemeTypeVariation="HeaderLabel"});
  title.AddThemeFontSizeOverride("font_size",31);
  Add(top,Text("v1.0.8","d0aa63")).AddThemeFontSizeOverride("font_size",15);
  var identity=Add(top,new Label{Text=c.FullName+"    •    "+c.RealmTitle,ClipText=true,HorizontalAlignment=HorizontalAlignment.Center});Grow(identity);
  var search=Add(top,new LineEdit{PlaceholderText="Search tools…  Ctrl+F",CustomMinimumSize=new Vector2(200,0),ClearButtonEnabled=true});
#if ASCENSION_MOBILE
  MobileTools(game,modal,top,navToggle:()=>{var node=modal.GetMeta("mobile_nav").As<Control>();node.Visible=!node.Visible;});
  search.PlaceholderText="Search tools…";
#else
  Add(top,Btn("Minimize",()=>{
   Cancel();var quick=Add(game,Btn("Ascension   [Ins]",()=>GameInput(game,new InputEventKey{Keycode=Key.Insert,Pressed=true})));quick.Name="AscensionQuick";quick.Position=new Vector2(16,65);quick.ZIndex=100;
  }));
  Add(top,Btn("Close   [Esc]",Cancel));
#endif
  var category=Row(panel);
  var deck=Row(panel);deck.AddThemeConstantOverride("separation",14);
  var nav=Add(deck,new VBoxContainer{CustomMinimumSize=new Vector2(208,0)});
#if ASCENSION_MOBILE
  modal.SetMeta("mobile_nav",nav);
#endif
  var tabs=Add(deck,new TabContainer{TabsVisible=false,CustomMinimumSize=new Vector2(0,Math.Clamp(game.GetViewportRect().Size.Y-232,405,604))});
  Grow(tabs);
  var manager=new Manager(game,c,tabs,Cancel);
  title.Modulate=new Color(Manager.Accents[Math.Clamp(config.Accent,0,3)]);
#if ASCENSION_MOBILE
  MobileFrame(modal,panel,tabs);
  identity.Hide();Grow(search);
#else
  Move8(title,panel,modal,game);
#endif
  modal.SetMeta("history102",Callable.From<bool>(manager.HistoryKey102));modal.SetMeta("search10",search);
#if !ASCENSION_MOBILE
  modal.Resized+=()=>{if(GodotObject.IsInstanceValid(tabs))tabs.CustomMinimumSize=new Vector2(0,Math.Clamp(game.GetViewportRect().Size.Y-232,350,604));};
#endif
  var palette=Math.Clamp(config.Accent,0,3);
  var surface=new StyleBoxFlat{BgColor=new Color(new[]{"1d1a22","102624","2c191f","141e31"}[palette]),BorderColor=new Color(title.Modulate,.46f),BorderWidthTop=2,ContentMarginLeft=12,ContentMarginRight=12,ContentMarginTop=7,ContentMarginBottom=5};
  tabs.AddThemeStyleboxOverride("panel",surface);
  manager.Build();manager.Pages108();
  if(c.IsBeast||c.IsGhost||c.IsArtifactSpirit){
   var bar108=Row(panel);var info108=Add(bar108,Text("Editing "+c.FullName,"94c9ba"));Grow(info108);
   manager.HeroTitle=identity;manager.Status=info108;manager.Footer(bar108);
   manager.Navigation(category,nav,search,Add(bar108,new Button{Visible=false}));
   type.GetMethod("OpenOverlay").Invoke(game,new object[]{modal});return;
  }
  var summaryScroll=Add(tabs,new ScrollContainer{Name="Bonuses",HorizontalScrollMode=ScrollContainer.ScrollMode.Disabled});var summary=Add(summaryScroll,new VBoxContainer());Grow(summary);
  var blood=Add(tabs,new VBoxContainer{Name="Bloodlines"});
  var body=Add(tabs,new VBoxContainer{Name="Physiques"});
  var p=c.Physique;
  Add(summary,Text("ACTIVE GIFTS","ffda89"));
  void Metric(string key,string value){var line=Row(summary);Name(line,key);Add(line,Text(value,"94c9ba"));}
  var bonus101=c.Attributes.AscensionBonus;
  if(bonus101!=null)for(int n=0;n<Math.Min(bonus101.Length,Cultivation.Sim.Characters.Attributes.Names.Length);n++){
   var stat=Cultivation.Sim.Characters.Attributes.Names[n];int total=c.Attributes.Get(stat);Metric(stat+"    /    Base + extra gifts",$"{total-bonus101[n]}  +  {bonus101[n]}    =    {total}");
  }
  Metric("Primary bloodline",Bloodlines.Of(c)?.Name??"None");
  if(GiftSets.Of(c) is {} matching108)Metric("Gift set",GiftSets.Name(matching108));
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
