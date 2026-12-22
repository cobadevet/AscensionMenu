using Godot;
using Cultivation.Sim.Characters;
using Cultivation.Sim.Cultivation;
namespace AscensionMenu;

public sealed partial class Editor {
 sealed record Gift(string Id,string Name,string Hint);
 sealed class Selection {
  public HashSet<string> Picked;
  public Action Refresh,Changed;
 }
 static Selection Choose(VBoxContainer parent,Gift[] items,string[] selected,Func<string> primary,string description){
  var result=new Selection{Picked=new(selected??[])};
  var header=Row(parent);
  var search=Add(header,new LineEdit{PlaceholderText="Search names or effects…",ClearButtonEnabled=true});
  Grow(search);
  var total=Add(header,Text("","ffda89"));
  var current=Add(parent,Text("","94c9ba"));
  Add(parent,Text(description)).AutowrapMode=TextServer.AutowrapMode.WordSmart;
  var scroll=Add(parent,new ScrollContainer{SizeFlagsVertical=Control.SizeFlags.ExpandFill,HorizontalScrollMode=ScrollContainer.ScrollMode.Disabled,CustomMinimumSize=new Vector2(0,290)});
  var list=Add(scroll,new VBoxContainer());Grow(list);
  var entries=new List<(Gift gift,CheckBox box)>();
  void Refresh(){
   string id=primary();
   var first=items.FirstOrDefault(x=>x.Id==id);
   current.Text="Primary: "+(first?.Name??(id=="ordinary"?"Ordinary Body":"first checked bloodline"));
   int count=0;
   foreach(var (gift,box) in entries){
    bool locked=gift.Id==id;
    box.Disabled=locked;
    box.SetPressedNoSignal(locked||result.Picked.Contains(gift.Id));
    if(box.ButtonPressed)count++;
    box.Visible=(gift.Name+" "+gift.Hint).Contains(search.Text.Trim(),StringComparison.OrdinalIgnoreCase);
   }
   result.Changed?.Invoke();total.Text=$"  {count} active  ";
  }
  void Change(bool enable){
   foreach(var (g,b) in entries)if(b.Visible&&!b.Disabled){if(enable)result.Picked.Add(g.Id);else result.Picked.Remove(g.Id);}
   Refresh();
  }
  Add(header,Btn("Roll One",()=>{var pool=entries.Where(x=>x.box.Visible&&!x.box.Disabled&&!result.Picked.Contains(x.gift.Id)).ToArray();if(pool.Length>0)result.Picked.Add(pool[Random.Shared.Next(pool.Length)].gift.Id);Refresh();}));
  Add(header,Btn("Select All",()=>Change(true)));Add(header,Btn("Clear",()=>Change(false)));
  foreach(var item in items){
   var box=Check(list,item.Name,false);box.TooltipText=item.Hint;box.ClipText=true;
   box.Toggled+=on=>{if(on)result.Picked.Add(item.Id);else result.Picked.Remove(item.Id);Refresh();};
   entries.Add((item,box));
  }
  search.TextChanged+=_=>{Refresh();scroll.ScrollVertical=0;};
  result.Refresh=Refresh;Refresh();return result;
 }
}
