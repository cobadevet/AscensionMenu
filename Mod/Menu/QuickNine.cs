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

 static readonly string[] Actions9={"Disabled","Immortality","Infinite Qi","Damage Shield","One Hit Kill","Instant Win","No Cooldowns","Heal Body","+10k Stones","Restore Qi","Restore Dao Heart","Always Dodge","Survive Trials"};
 static bool? State9(Character c,int i)=>i switch{1=>c.AscensionImmortal,2=>c.AscensionQi,3=>c.Body.AscensionShield,4=>c.ModSlay,5=>c.ModWin,6=>c.ModRecharge,11=>c.ModDodge,12=>c.ModSurvive,_=>null};
 static string Run9(Control game,Character c,int i){
  if(SaveSystem.WritingOut||!c.Alive||game.GetType().GetProperty("Player").GetValue(game)!=c)return "Unavailable while saving or switching characters.";
  switch(i){
   case 1:c.AscensionImmortal^=true;break;case 2:c.AscensionQi^=true;break;case 3:c.Body.AscensionShield^=true;break;
   case 4:c.ModSlay^=true;break;case 5:c.ModWin^=true;break;case 6:c.ModRecharge^=true;break;
   case 7:c.Body.Heal(10000);c.Body.Bleeding=0;c.Body.Blood=100;break;
   case 8:if(c.SpiritStones>long.MaxValue-10000)return "Stone limit reached.";c.SpiritStones+=10000;break;
   case 9:c.ActiveState.Qi=c.ActiveState.QiRequired;break;case 10:c.DaoHeart=100;break;
   case 11:c.ModDodge^=true;break;case 12:c.ModSurvive^=true;break;default:return "Choose a shortcut in Settings.";
  }
  game.GetType().GetMethod("Refresh",Type.EmptyTypes)?.Invoke(game,null);
  return Actions9[i]+(State9(c,i) is bool on?(on?" enabled":" disabled"):" applied");
 }
 static int[] Bindings9()=>config.Quick?.Length==6?config.Quick.Select(x=>Math.Clamp(x,0,Actions9.Length-1)).ToArray():new Settings().Quick;
 static void QuickPanel9(Control game,Character c){
  var type=game.GetType();var ot=type.Assembly.GetType("SandboxCultivation.Ui.Overlays.Overlay");
  var modal=(Control)Activator.CreateInstance(ot,440,0,.48f);modal.SetMeta("ascension_mod",true);modal.Name="QuickMenu9";
  var p=(VBoxContainer)ot.GetField("Body",Flags).GetValue(modal);
  var r=Row(p);Grow(Add(r,new Label{Text="Quick Menu",ThemeTypeVariation="HeaderLabel"}));
  void Close()=>ot.GetMethod("Close").Invoke(modal,null);
  Add(r,Btn("Close   [F2]",Close));
  var grid=Add(p,new GridContainer{Columns=2});var feedback=Add(p,Text("Edit these six actions in Settings.","94c9ba"));feedback.ClipText=true;
  var refresh=new List<Action>();
  foreach(int id in Bindings9()){
   var b=Add(grid,Btn("",()=>{feedback.Text=Run9(game,c,id);foreach(var draw in refresh)draw();}));
   b.Disabled=id==0;b.CustomMinimumSize=new Vector2(200,48);Grow(b);b.ClipText=true;
   void Draw(){var on=State9(c,id);b.Text=Actions9[id]+(on==null?"":on.Value?"   ON":"   OFF");b.Modulate=new Color(on==true?"8ee7ba":"f4d79a");}
   refresh.Add(Draw);Draw();
  }
  type.GetMethod("OpenOverlay").Invoke(game,new object[]{modal});
 }
 sealed partial class Manager{
  void Controls9(Node p){
   var tone=Pick(p,"Color theme",new[]{"Imperial Gold","Jade","Crimson","Midnight"},Math.Clamp(config.Accent,0,3));
   Header(p,"QUICK MENU    /    F2");
   var quick=Bindings9().Select((i,k)=>Pick(p,"Button "+(k+1),Actions9,i)).ToArray();
   Header(p,"DIRECT HOTKEYS    /    JOURNEY SCREEN");
   var keys=new[]{Key.F3,Key.F4,Key.F5,Key.F6,Key.F7,Key.F8,Key.F9,Key.F10,Key.F11,Key.F12};
   var inputs=keys.ToDictionary(k=>k,k=>Pick(p,k.ToString(),Actions9,Math.Clamp(config.Shortcuts.GetValueOrDefault(k),0,Actions9.Length-1)));
   ActionButton(p,"Apply Controls",()=>{config.Quick=quick.Select(x=>x.Selected).ToArray();config.Accent=tone.Selected;config.Shortcuts=inputs.Where(x=>x.Key!=MenuKey&&x.Value.Selected>0).ToDictionary(x=>x.Key,x=>x.Value.Selected);Store();return "Saved. Reopen for theme changes. The menu key has priority.";},false);
   Go8(p,"Character exchange and version","Interface");
   Risk(p,"Reset Menu Settings",()=>{config=new();Store();return "Defaults restored. Open with Insert.";});
  }
 }
}
