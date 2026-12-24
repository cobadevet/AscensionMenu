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

 static readonly string[] Actions9={"Disabled","Immortality","Infinite Qi","Damage Shield","One Hit Kill","Instant Win","No Cooldowns","Heal Body","+10k Stones","Restore Qi","Restore Dao Heart","Always Dodge","Survive Trials",Stacks.Tolerance105,Stacks.Toxin105,"Reset Pill Tolerance","Purge Pill Toxicity","Never miss","Guaranteed escape","No forbidden costs","Stay Saint","Instant Dao insight","Refill tracked supplies"};
 static bool? State9(Character c,int i)=>i switch{1=>c.AscensionImmortal,2=>c.AscensionQi,3=>c.Body.AscensionShield,4=>c.ModSlay,5=>c.ModWin,6=>c.ModRecharge,11=>c.ModDodge,12=>c.ModSurvive,13 or 14 or 17 or 18 or 19 or 20 or 21=>Stacks.Has(c,Actions9[i]),_=>null};
 static string Run9(Control game,Character c,int i){
  if(SaveSystem.WritingOut||!c.Alive||game.GetType().GetProperty("Player").GetValue(game)!=c)return "Unavailable while saving or switching characters.";
  switch(i){
   case 1:c.AscensionImmortal^=true;break;case 2:c.AscensionQi^=true;break;case 3:c.Body.AscensionShield^=true;break;
   case 4:c.ModSlay^=true;break;case 5:c.ModWin^=true;break;case 6:c.ModRecharge^=true;break;
   case 7:c.Body.Heal(10000);c.Body.Bleeding=0;c.Body.Blood=100;break;
   case 8:if(c.SpiritStones>long.MaxValue-10000)return "Stone limit reached.";c.SpiritStones+=10000;break;
   case 9:c.ActiveState.Qi=c.ActiveState.QiRequired;break;case 10:c.DaoHeart=100;break;
   case 11:c.ModDodge^=true;break;case 12:c.ModSurvive^=true;break;
   case 13:case 14:case 17:case 18:case 19:case 20:case 21:
    var rules=(c.ModFive??[]).ToHashSet();
    if(!rules.Add(Actions9[i]))rules.Remove(Actions9[i]);
    c.ModFive=rules.ToArray();break;
   case 15:c.PillTolerance.Clear();break;
   case 16:c.PillToxin=0;break;
   case 22:Stacks.Supply107((World)game.GetType().GetProperty("World").GetValue(game),c);break;
   default:return "Choose a shortcut in Settings.";
  }
  game.GetType().GetMethod("Refresh",Type.EmptyTypes)?.Invoke(game,null);
  return Actions9[i]+(State9(c,i) is bool on?(on?" enabled":" disabled"):" applied");
 }
 static int[] Bindings9()=>config.Quick?.Length is 4 or 6 or 8 or 12?config.Quick.Select(x=>Math.Clamp(x,0,Actions9.Length-1)).ToArray():new Settings().Quick;
 static void QuickPanel9(Control game,Character c){
  var type=game.GetType();var ot=type.Assembly.GetType("SandboxCultivation.Ui.Overlays.Overlay");
  var modal=(Control)Activator.CreateInstance(ot,440,0,config.QuickDim);modal.SetMeta("ascension_mod",true);modal.Name="QuickMenu9";
  var p=(VBoxContainer)ot.GetField("Body",Flags).GetValue(modal);
  var r=Row(p);var title=Add(r,new Label{Text="Quick Menu",ThemeTypeVariation="HeaderLabel"});Grow(title);
  var parent=p.GetParent();while(parent!=null&&parent is not CenterContainer)parent=parent.GetParent();
  if(parent is CenterContainer host){
   void Move(Vector2 xy){var limit=((game.GetViewportRect().Size-host.GetChild<Control>(0).Size)/2).Max(Vector2.Zero);host.Position=xy.Clamp(-limit,limit);}
   Callable.From(()=>{if(GodotObject.IsInstanceValid(host))Move(new Vector2(config.QuickX,config.QuickY));}).CallDeferred();
   title.MouseFilter=Control.MouseFilterEnum.Stop;title.MouseDefaultCursorShape=Control.CursorShape.Move;title.TooltipText="Drag to position. Double-click to center.";
   title.GuiInput+=ev=>{if(ev is InputEventMouseMotion m&&(m.ButtonMask&MouseButtonMask.Left)!=0)Move(host.Position+m.Relative);
    if(ev is InputEventMouseButton b){if(b.DoubleClick)Move(Vector2.Zero);if(!b.Pressed){config.QuickX=host.Position.X;config.QuickY=host.Position.Y;Store();}}};
  }
  void Close()=>ot.GetMethod("Close").Invoke(modal,null);
  Add(r,Btn("Full Menu",()=>{Close();Callable.From(()=>{if(GodotObject.IsInstanceValid(game))ShowLive(game,c);}).CallDeferred();}));
#if ASCENSION_MOBILE
  Add(r,Btn("Close",Close));
#else
  Add(r,Btn(config.ShiftQuick?"Shift+F2":"F2",Close));
#endif
  var grid=Add(p,new GridContainer{Columns=2});var feedback=Add(p,Text("Choose actions in Settings.","94c9ba"));feedback.ClipText=true;
  var refresh=new List<Action>();
  var slots=Bindings9();int idx=0;
  foreach(int initial in slots){
   int place=idx++;int id=initial;
   var b=Add(grid,Btn("",()=>{feedback.Text=Run9(game,c,id);foreach(var draw in refresh)draw();if(config.AutoClose)Close();}));
   b.Disabled=id==0;b.CustomMinimumSize=new Vector2(200,config.Compact?32:48);Grow(b);b.ClipText=true;
   b.TooltipText="Drag to swap actions";
   b.SetDragForwarding(Callable.From<Vector2,Variant>(pos=>{b.SetDragPreview(new Label{Text=Actions9[id]});return "quick:"+place;}),
    Callable.From<Vector2,Variant,bool>((pos,data)=>data.AsString().StartsWith("quick:")),
    Callable.From<Vector2,Variant>((pos,data)=>{if(!int.TryParse(data.AsString()[6..],out int src)||src<0||src>=slots.Length)return;(slots[src],slots[place])=(slots[place],slots[src]);config.Quick=slots;Store();foreach(var draw in refresh)draw();}));
   void Draw(){id=slots[place];var on=State9(c,id);b.TooltipText=Hint106(Actions9[id])+"\nDrag to swap actions.";b.Text=(id switch{13=>"No tolerance",14=>"No toxicity",15=>"Reset tolerance",16=>"Purge toxicity",_=>Actions9[id]})+(on==null?"":on.Value?"   ON":"   OFF");b.Modulate=new Color(on==true?"8ee7ba":"f4d79a");}
   refresh.Add(Draw);Draw();
  }
  type.GetMethod("OpenOverlay").Invoke(game,new object[]{modal});
 }
 sealed partial class Manager{
  void Controls9(Node p){
   var tone=Pick(p,"Color theme",new[]{"Imperial Gold","Jade","Crimson","Midnight"},Math.Clamp(config.Accent,0,3));
   Header(p,"DISPLAY");
   var layout=Pick(p,"Layout",new[]{"Automatic","Compact","Standard","Expanded"},config.Layout);
   var motion=Check(p,"Animate page transitions",config.Motion);
   var shade=Number(p,"Background dimming (%)","Shade10",config.Shade,35,95);
   Add(p,Btn("Center menu on next open",()=>{config.X=config.Y=0;Store();Status.Text="Position reset."; }));
   Header(p,"QUICK MENU");
   var shift=Check(p,"Require Shift + F2",config.ShiftQuick);
   var after=Check(p,"Close after an action",config.AutoClose);
   var sizes=new[]{4,6,8,12};var size=Pick(p,"Quick slots",sizes.Select(i=>i.ToString()),Array.IndexOf(sizes,Bindings9().Length));
   var quick=Bindings9().Concat(new[]{9,10,11,12,5,6,1,2}).Take(12).Select((i,k)=>Pick(p,"Button "+(k+1),Actions9,i)).ToArray();
   void Fit(){for(int i=0;i<12;i++)quick[i].GetParent<Control>().Visible=i<sizes[size.Selected];}size.ItemSelected+=_=>Fit();Fit();
   Header(p,"DIRECT HOTKEYS    /    JOURNEY SCREEN");
   var mod=Pick(p,"Modifier",new[]{"None","Shift","Ctrl","Shift + Ctrl","Alt","Shift + Alt","Ctrl + Alt","Shift + Ctrl + Alt"},config.Modifier);
   var conflict=Add(p,Text("","ffca83"));void Warn()=>conflict.Text=!shift.ButtonPressed||mod.Selected==0?"Game tabs also use unmodified F2–F12.":"Modified keys leave normal game tabs available.";
   shift.Toggled+=_=>Warn();mod.ItemSelected+=_=>Warn();Warn();
   var keys=new[]{Key.F3,Key.F4,Key.F5,Key.F6,Key.F7,Key.F8,Key.F9,Key.F10,Key.F11,Key.F12};
   var inputs=keys.ToDictionary(k=>k,k=>Pick(p,k.ToString(),Actions9,Math.Clamp(config.Shortcuts.GetValueOrDefault(k),0,Actions9.Length-1)));
   ActionButton(p,"Apply Controls",()=>{config.Layout=layout.Selected;config.Motion=motion.ButtonPressed;config.Shade=(int)shade.Value;config.ShiftQuick=shift.ButtonPressed;config.Modifier=mod.Selected;config.AutoClose=after.ButtonPressed;config.Quick=quick.Take(sizes[size.Selected]).Select(x=>x.Selected).ToArray();config.Accent=tone.Selected;config.Shortcuts=inputs.Where(x=>x.Key!=MenuKey&&x.Value.Selected>0).ToDictionary(x=>x.Key,x=>x.Value.Selected);Store();return "Saved. Reopen for theme changes. The menu key has priority.";},false);
   Add(p,Btn("Clear Direct Bindings",()=>{foreach(var b in inputs.Values)b.Selected=0;mod.Selected=1;shift.ButtonPressed=true;Warn();Status.Text="Press Apply Controls to save."; }));
   Settings101(p);Diagnostics10(p);
   Go8(p,"Character exchange and version","Interface");
   Risk(p,"Reset Menu Settings",()=>{config=new();Store();return "Defaults restored. Open with Insert.";});
  }
 }
}
