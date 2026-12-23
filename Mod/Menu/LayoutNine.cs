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
 sealed partial class Manager {

  VBoxContainer building9;
  readonly Dictionary<string,(VBoxContainer holder,Action build)> lazy9=new(),factories9=new();
  void Lazy9(string title,Action fn){var holder=Page(title);factories9[title]=lazy9[title]=(holder,fn);}
  void Ensure9(string name){
   if(!lazy9.Remove(name,out var entry))return;
   Empty(entry.holder);building9=entry.holder;
   try{entry.build();if(config.Font!=17)foreach(var n in entry.holder.FindChildren("*","Control",true,false).OfType<Control>())if(n is Button or Label or LineEdit)n.AddThemeFontSizeOverride("font_size",Math.Clamp(config.Font,14,20));}catch{Empty(entry.holder);lazy9[name]=entry;throw;}finally{building9=null;}
  }
  void Invalidate9(string action){
   if(action.Contains("Item")||action.Contains("Units")||action.Contains("Craft")||action.Contains("Loot")||action.Contains("Stock")||action.Contains("Treasure"))foreach(var n in new[]{"Equipment","Items"})if(factories9.ContainsKey(n))lazy9[n]=factories9[n];
   if(action.Contains("NPC")||action.Contains("Clone")||action.Contains("Spawn")||action.Contains("Recruit")||action.Contains("Revive")||action.Contains("Teleport")||action.Contains("Location")||action.Contains("Waypoint")||action.Contains("Visit"))foreach(var n in new[]{"NPCs","Relationships","Teleport","Sects","Beasts"})if(factories9.ContainsKey(n))lazy9[n]=factories9[n];
   if(action.Contains("Art")||action.Contains("Method")||action.Contains("Technique"))foreach(var n in new[]{"Items","Skills","Technique Forge"})if(factories9.ContainsKey(n))lazy9[n]=factories9[n];
   if(routes9!=null&&tabs.GetTabTitle(tabs.CurrentTab)=="Teleport")Callable.From(()=>{if(GodotObject.IsInstanceValid(tabs)&&!lazy9.ContainsKey("Teleport"))routes9();}).CallDeferred();
  }
  static string Caption9(Control c)=>c switch{Button b=>b.Text,Label l=>l.Text,LineEdit t=>t.PlaceholderText,_=>""};
  string Index9(string n)=>string.Join(" ",factories9[n].holder.FindChildren("*","Control",true,false).OfType<Control>().Select(Caption9));
  void Activate9(string name,string query){
   Ensure9(name);Section107(name,query);
   if(name=="Bulk Inventory")bulkRefresh9?.Invoke();
   if(name=="Teleport")routes9?.Invoke();
   if(name=="Active Cheats")Sync9();
   if(tabs.GetTabControl(tabs.CurrentTab) is not ScrollContainer box)return;
   foreach(var b in box.FindChildren("*","CheckBox",true,false).OfType<CheckBox>().Where(b=>b.HasMeta("rule9"))){
    b.SetPressedNoSignal(Stacks.Has(hero,b.GetMeta("rule9").AsString()));
    b.Modulate=new Color(b.ButtonPressed?"8ce6b0":"e5d6bc");
   }
   var term=query.Trim();
   if(term==""){
    if(!config.Motion)return;box.Modulate=new Color(1,1,1,.78f);box.CreateTween().TweenProperty(box,"modulate",Colors.White,.14);return;
   }
   if(name=="Character")RevealPills105(box,term);
   var target=box.FindChildren("*","Control",true,false).OfType<Control>().Where(c=>Caption9(c).Contains(term,StringComparison.OrdinalIgnoreCase)).OrderByDescending(c=>Caption9(c).Equals(term,StringComparison.OrdinalIgnoreCase)?2:c is Button?1:0).FirstOrDefault();
   if(target==null)return;
   Callable.From(()=>{if(!GodotObject.IsInstanceValid(target)||!target.IsVisibleInTree())return;
    box.EnsureControlVisible(target);var tone=target.SelfModulate;target.SelfModulate=new Color("77ffe0");target.CreateTween().TweenProperty(target,"self_modulate",Colors.White,.95);
   }).CallDeferred();
  }
  void Pinned9(string tag){
   var parts=tag.Split('|',2);if(parts.Length<2)return;
   if(parts[1] is "Heal Body" or "Restore Health" or "+10k Stones" or "Backup" or "Full Restoration"){
    var button=tabs.FindChildren("*","Button",true,false).OfType<Button>().FirstOrDefault(x=>x is not OptionButton&&!x.HasMeta("recent10")&&x.Text==parts[1]&&!x.Disabled);
    if(button!=null){button.EmitSignal(BaseButton.SignalName.Pressed);return;}
   }
   jump?.Invoke(tag);
  }
  static readonly Dictionary<string,Texture2D> icons9=new();
  void Icon9(Button button,string page){
   string pattern=page switch{
    "Character" or "NPCs"=>"0e11110e001f11","Cultivation"=>"04150e1f0e1504","Combat"=>"0103060c1c0a11",
    "Items"=>"0e111f15111f00","Teleport"=>"0e1115110e0404","World & Time"=>"0e15151f15150e",
    "Settings"=>"04150e1b0e1504","Active Cheats"=>"0102061f0c0810","Builds"=>"1f101e101e101f",
    "Overview"=>"040e151111151f",_=>"00040a110a0400"};
   if(!icons9.TryGetValue(pattern,out var icon)){
    var img=Image.CreateEmpty(14,16,false,Image.Format.Rgba8);
    for(int y=0;y<7;y++){var bits=Convert.ToInt32(pattern.Substring(y*2,2),16);for(int x=0;x<5;x++)if((bits&(16>>x))!=0)img.FillRect(new Rect2I(2+x*2,1+y*2,2,2),Colors.White);}
    icons9[pattern]=icon=ImageTexture.CreateFromImage(img);
   }
   button.Icon=icon;
  }
 }
}
