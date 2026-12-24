using Godot;
using System.Globalization;
namespace AscensionMenu;
public sealed partial class Editor {
 static class MobileFolder {
  internal static readonly string Value=Directory.CreateDirectory(Path.Combine(ProjectSettings.GlobalizePath("user://"),"AscensionMenu")).FullName;
 }
 public static void MobileMount(object owner){
  var game=(Control)owner;
  void Mount(){
   if(!GodotObject.IsInstanceValid(game)||!game.IsInsideTree()||game.HasMeta("mobile_ascension"))return;
   game.SetMeta("mobile_ascension",true);
   var layer=new CanvasLayer{Layer=85};game.AddChild(layer);
   var orb=new PanelContainer{CustomMinimumSize=new(74,64),MouseFilter=Control.MouseFilterEnum.Stop};
   layer.AddChild(orb);
   orb.AddThemeStyleboxOverride("panel",new StyleBoxFlat{BgColor=new Color("21192ae8"),BorderColor=new Color("d5ac60"),BorderWidthBottom=2,BorderWidthTop=2,BorderWidthLeft=2,BorderWidthRight=2,CornerRadiusBottomLeft=22,CornerRadiusBottomRight=22,CornerRadiusTopLeft=22,CornerRadiusTopRight=22});
   var icon=new Label{Text="AM",Modulate=new Color("ffda89"),HorizontalAlignment=HorizontalAlignment.Center,VerticalAlignment=VerticalAlignment.Center,MouseFilter=Control.MouseFilterEnum.Ignore};
   orb.AddChild(icon);icon.AddThemeFontSizeOverride("font_size",25);
   var path=Path.Combine(folder,"anchor.txt");
   var fraction=new Vector2(.98f,.52f);
   try{var v=System.IO.File.ReadAllLines(path);fraction=new(float.Parse(v[0],CultureInfo.InvariantCulture),float.Parse(v[1],CultureInfo.InvariantCulture));}catch{}
   Vector2 origin=default,anchor=default,low=default,high=default;
   void Fit(){
    orb.Modulate=new Color(1,1,1,config.TouchOpacity/100f);orb.CustomMinimumSize=new Vector2(config.TouchSize,config.TouchSize);
    var size=game.GetViewportRect().Size;
    var safe=DisplayServer.GetDisplaySafeArea();var window=DisplayServer.WindowGetSize();
    low=new(8,8);high=size-orb.Size-low;
    if(safe.Size.X>0&&window.X>0&&window.Y>0){
     var scale=size/(Vector2)window;
     low+=(Vector2)safe.Position*scale;high-=(Vector2)(window-safe.End)*scale;
    }
    high=high.Max(low+Vector2.One);
    orb.Position=low+fraction.Clamp(Vector2.Zero,Vector2.One)*(high-low);
   }
   game.SetMeta("mobile_fit",Callable.From(Fit));game.Resized+=Fit;orb.Resized+=Fit;Fit();
   bool down=false,drag=false;ulong start=0;
   orb.GuiInput+=e=>{
    if(e is InputEventMouseButton{ButtonIndex:MouseButton.Left} press){
     orb.AcceptEvent();
     if(press.Pressed){start=Time.GetTicksMsec();origin=press.GlobalPosition;anchor=orb.Position;drag=false;down=true;return;}
     if(!down)return;down=false;
     if(drag){
      fraction=(orb.Position-low)/(high-low);
      try{System.IO.File.WriteAllLines(path,new[]{fraction.X.ToString(CultureInfo.InvariantCulture),fraction.Y.ToString(CultureInfo.InvariantCulture)});}catch{}
      return;
     }
     bool quick=Time.GetTicksMsec()-start>450;
     GameInput(game,new InputEventKey{Pressed=true,Keycode=quick?Key.F2:Key.Insert,ShiftPressed=quick&&config.ShiftQuick});
    }else if(down&&e is InputEventMouseMotion motion){
     var delta=motion.GlobalPosition-origin;
     if(delta.Length()>12)drag=true;
     if(drag)orb.Position=(anchor+delta).Clamp(low,high);
    }
   };
   game.ChildEnteredTree+=n=>{if(n.HasMeta("ascension_mod"))orb.Hide();};
   game.ChildExitingTree+=n=>{if(n.HasMeta("ascension_mod"))orb.Show();};
  }
  if(game.IsNodeReady())Mount();else game.Ready+=Mount;
 }
 static void MobileFrame(Control modal,VBoxContainer panel,TabContainer tabs){
  // Fit the editor independently of the game's UI scale.
  var scroll=(ScrollContainer)panel.GetParent();
  var frame=(PanelContainer)scroll.GetParent();
  scroll.RemoveChild(panel);frame.RemoveChild(scroll);scroll.Free();
  frame.GetParent().RemoveChild(frame);modal.AddChild(frame);frame.AddChild(panel);
  frame.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.TopLeft);
  bool pending=false;
  void Arrange(){
   pending=false;
   if(!GodotObject.IsInstanceValid(frame)||!frame.IsInsideTree())return;
   var space=modal.Size-new Vector2(24,40);
   if(space.X<=0||space.Y<=0)return;
   bool compact=space.X<950;
   float width=compact?1000:Math.Clamp(space.X-50,990,1210);
   panel.CustomMinimumSize=new(width,0);
   float scale=Math.Min(1,space.X/(width+40));
   tabs.CustomMinimumSize=new(0,Math.Clamp(space.Y/scale-245,415,compact?1460:840));
   var size=frame.GetCombinedMinimumSize().Max(Vector2.One);
   frame.Size=size;
   scale=Math.Min(1,Math.Min(space.X/size.X,space.Y/size.Y));
   frame.Scale=new(scale,scale);
   frame.Position=(modal.Size-size*scale)/2;
  }
  void Request(){if(!pending){pending=true;Callable.From(Arrange).CallDeferred();}}
  frame.MinimumSizeChanged+=Request;modal.Resized+=Request;modal.Ready+=Request;
 }
 static void MobileTools(Control game,Control modal,Control top,Action navToggle){
  Add(top,Btn("Tabs",navToggle));
  foreach(var redo in new[]{false,true})Add(top,Btn(redo?"Redo":"Undo",()=>modal.GetMeta("history102").AsCallable().Call(redo)));
  Add(top,Btn("Help",()=>InspectMobile(modal)));
  Add(top,Btn("Close",()=>modal.GetType().GetMethod("Close").Invoke(modal,null)));
 }
 static void InspectMobile(Control root){
  var glass=new ColorRect{Color=new Color(0,0,0,.12f),ZIndex=110};root.AddChild(glass);glass.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
  var box=new PanelContainer();glass.AddChild(box);box.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.CenterTop);box.CustomMinimumSize=new(Math.Min(root.Size.X-10,640),0);
  var col=new VBoxContainer();box.AddChild(col);var help=new Label{Text="Tap a control for help. Actions stay paused.",AutowrapMode=TextServer.AutowrapMode.WordSmart};
  col.AddChild(help);var row=new HBoxContainer();col.AddChild(row);
  Button selected=null;
  void Pin(bool quick){if(selected!=null&&GodotObject.IsInstanceValid(selected))selected.EmitSignal(Control.SignalName.GuiInput,new InputEventMouseButton{ButtonIndex=MouseButton.Right,Pressed=true,ShiftPressed=quick});glass.QueueFree();}
  var pin=Btn("Pin / unpin",()=>Pin(false));var shortcut=Btn("Quick Menu",()=>Pin(true));pin.Visible=shortcut.Visible=false;
  row.AddChild(pin);row.AddChild(shortcut);row.AddChild(Btn("Done",()=>glass.QueueFree()));
  box.Resized+=()=>box.Position=new(Math.Max(0,(glass.Size.X-box.Size.X)/2),8);
  glass.GuiInput+=e=>{
   if(e is not InputEventMouseButton{Pressed:true} tap)return;
   glass.AcceptEvent();
   var point=glass.GetGlobalTransform()*tap.Position;
   var hit=root.FindChildren("*","Control",true,false).OfType<Control>().Reverse().FirstOrDefault(c=>c.IsVisibleInTree()&&c.TooltipText.Length>0&&c.GetGlobalRect().HasPoint(point)&&!glass.IsAncestorOf(c));
   if(hit==null)return;help.Text=hit.TooltipText;
   selected=hit as Button;pin.Visible=shortcut.Visible=selected!=null&&selected.HasMeta("mobile_action");
   box.Position=new(Math.Max(0,(glass.Size.X-box.Size.X)/2),tap.Position.Y<glass.Size.Y/2?Math.Max(0,glass.Size.Y-box.Size.Y-8):8);
  };
 }
}
