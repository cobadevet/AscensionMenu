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

 static void Move8(Label title,VBoxContainer panel,Control modal,Control game){
  var center=panel.GetParent();while(center!=null&&center is not CenterContainer)center=center.GetParent();
  if(center is not CenterContainer host)return;
  modal.Resized+=()=>Clamp9(host.Position);
  void Clamp9(Vector2 pos){
   var range=((game.GetViewportRect().Size-host.GetChild<Control>(0).Size)/2).Max(Vector2.Zero);
   host.Position=pos.Clamp(-range,range);
  }
  Callable.From(()=>{if(GodotObject.IsInstanceValid(host))Clamp9(new Vector2(config.X,config.Y));}).CallDeferred();
  title.MouseFilter=Control.MouseFilterEnum.Stop;title.MouseDefaultCursorShape=Control.CursorShape.Move;
  title.TooltipText="Drag to move  •  Mouse wheel to resize  •  Double-click to center";
  title.GuiInput+=e=>{
   var size=game.GetViewportRect().Size;
   if(e is InputEventMouseButton{Pressed:true} b){
    if(b.DoubleClick){host.Position=Vector2.Zero;config.X=config.Y=0;Store();return;}
    int step=b.ButtonIndex==MouseButton.WheelUp?50:b.ButtonIndex==MouseButton.WheelDown?-50:0;
    if(step!=0&&size.X>=1002){panel.CustomMinimumSize=new Vector2(Math.Clamp(panel.CustomMinimumSize.X+step,930,Math.Min(1600,size.X-72)),0);host.Position=Vector2.Zero;config.X=config.Y=0;config.Width=(int)panel.CustomMinimumSize.X;Store();}
   }
   if(e is InputEventMouseButton{Pressed:false,ButtonIndex:MouseButton.Left}){config.X=host.Position.X;config.Y=host.Position.Y;Store();}
   if(e is InputEventMouseMotion m&&(m.ButtonMask&MouseButtonMask.Left)!=0){
    var range=((size-host.GetChild<Control>(0).Size)/2).Max(Vector2.Zero);
    host.Position=(host.Position+m.Relative).Clamp(-range,range);
   }
  };
 }
 sealed partial class Manager{
  Color Tone8()=>new Color(Accents[Math.Clamp(config.Accent,0,3)]);
  static readonly Dictionary<(int,bool,string),StyleBoxFlat> styles101=new();
  void Style8(Button b,bool flat){
   var tone=Tone8();
   foreach(var state in new[]{"normal","hover","pressed","hover_pressed","focus"}){
    var key=(config.Accent,flat,state);if(styles101.TryGetValue(key,out var existing)){b.AddThemeStyleboxOverride(state,existing);continue;}
    var s=new StyleBoxFlat{BgColor=new Color(tone,state=="normal"?(flat?0:.045f):state=="focus"?0:.14f),BorderColor=new Color(tone,.8f),ContentMarginLeft=6,ContentMarginRight=6,ContentMarginTop=5,ContentMarginBottom=5};
    if(state.Contains("pressed")){if(flat)s.BorderWidthLeft=3;else s.BorderWidthBottom=2;}
    if(state=="focus")s.BorderWidthBottom=1;
    styles101[key]=s;b.AddThemeStyleboxOverride(state,s);
   }
  }
  void Flash8(){
   if(Status==null||!Status.IsInsideTree())return;
   Status.Modulate=new Color("ffdf96");Status.CreateTween().TweenProperty(Status,"modulate",Colors.White,.65);
  }
  void Face8(Node row,Character c,int scale=2){
   var t=game.GetType().Assembly.GetType("SandboxCultivation.Ui.Widgets.Portrait");
   if(t==null||c.IsBeast)return;
   var icon=(Control)Activator.CreateInstance(t,new object[]{scale});
   icon.SizeFlagsVertical=Control.SizeFlags.ShrinkCenter;Add(row,icon);t.GetMethod("Show",new[]{typeof(World),typeof(Character)})?.Invoke(icon,new object[]{world,c});
  }
  void Quick8(Node p){
   Header(p,"QUICK ACTIONS");
   var row=Row(p);
   void Quick(string name,Func<string> run){ActionButton(row,name,run);var b=row.GetChild<Button>(-1);Grow(b);Style8(b,false);}
   Quick("Restore Health",()=>{Heal(hero);return "Body, afflictions and Dao heart restored.";});
   Quick("+10k Stones",()=>{hero.SpiritStones=checked(hero.SpiritStones+10000);var box=tabs.FindChild("Stones",true,false) as SpinBox;if(box!=null){box.MaxValue=Math.Max(box.MaxValue,hero.SpiritStones);box.Value=hero.SpiritStones;}return "Added 10,000 spirit stones.";});
   var active=Add(row,Btn("View Cheats",()=>jump?.Invoke("Active Cheats")));Grow(active);Style8(active,false);
   var back=Add(row,Btn("Build History",()=>jump?.Invoke("Builds|Undo Last Build Edit")));Grow(back);Style8(back,false);
  }
 }
}
