using Godot;
using Cultivation.Sim.Characters;
using Cultivation.Sim.Items;
using Cultivation.Sim.Systems;
namespace AscensionMenu;
public static partial class Stacks {
 public const string Tolerance105="No Pill Tolerance", Toxin105="No Pill Toxicity";
 public static bool NoTolerance105(Character c)=>Has(c,Tolerance105);
 public static bool NoToxin105(Character c)=>Has(c,Toxin105);
}
public sealed partial class Editor {
 sealed partial class Manager {
  static void RevealPills105(ScrollContainer box,string query){
   if(!new[]{"pill","toleran","toxici","toxin","potency"}.Any(t=>query.Contains(t,StringComparison.OrdinalIgnoreCase)))return;
   var fold=box.FindChildren("*","CheckBox",true,false).OfType<CheckBox>().FirstOrDefault(b=>b.Text=="Pill Management");
   if(fold!=null)fold.ButtonPressed=true;
  }
  void Pills105(Node page){
   var box=Fold102(page,"Pill Management");
   Switch(box,"Sustain pill buffs","Freeze active Insight and Immortal pill timers until disabled.");
   var tol=Switch(box,Stacks.Tolerance105,"Ignore stored tolerance and stop new doses from counting. Disable to resume.");
   var tox=Switch(box,Stacks.Toxin105,"Prevent new toxins and suppress their penalties. Stored toxins still decay naturally.");
   TrackSix(tol,Stacks.Tolerance105);TrackSix(tox,Stacks.Toxin105);
   var summary=Add(box,Text("","94c9ba"));
   summary.Name="PillOverview105";summary.AutowrapMode=TextServer.AutowrapMode.WordSmart;
   var row=Row(box);
   var details=Fold102(box,"View Tolerance Details");
   var pills108=hero.Inventory.Where(i=>i.Kind==ItemKind.Pill).ToArray();
   if(pills108.Length>0){
    var selected108=Pick(details,"Pill preview",pills108.Select(i=>i.Name),0);
    var desc108=Add(details,Text("","a1cbbd"));desc108.AutowrapMode=TextServer.AutowrapMode.WordSmart;
    Add(details,Btn("Preview Current Gains",()=>{var i=pills108[selected108.Selected];desc108.Text=hero.Inventory.Contains(i)?string.Join("\n",ItemUse.Preview(world,hero,i)):"Reopen after inventory changes.";})).TooltipText="Show the game's current estimate, including attribute limits. Does not consume the pill.";
   }
   var lines=Add(details,Text("","e5d6bc"));lines.Name="PillDetails105";
   lines.AutowrapMode=TextServer.AutowrapMode.WordSmart;
   ActionButton(row,"Reset Pill Tolerance",()=>{hero.PillTolerance.Clear();Draw();return "All stored pill tolerance cleared.";});
   ActionButton(row,"Purge Pill Toxicity",()=>{hero.PillToxin=0;Draw();return "Pill toxins cleared.";});
   void Draw(){
    if(!box.IsVisibleInTree())return;
    summary.Text=$"Pill Overview   •   {hero.PillTolerance.Count} stored entries   •   Toxicity {hero.PillToxin:0.##} / 100\n"+
     $"Toxin-adjusted potency {PillToxicity.Factor(hero)*100:0.#}%   •   Breakthrough penalty {PillToxicity.BreakthroughPenalty(hero)*100:0.#}%";
    if(!details.Visible)return;
    var rows=new List<string>();
    // ItemUse.ToleranceKey in 0.14.13 encodes lasting effects by type and grade.
    foreach(var pair in hero.PillTolerance.OrderByDescending(x=>x.Key)){
     long code=-(long)pair.Key-1;
     var type=(EffectType)(code/10000);int grade=(int)(code%10000);
     string label=type switch{EffectType.LifespanExtend=>"Lifespan",EffectType.FoundationRepair=>"Foundation repair",EffectType.ImmortalConversion=>"Immortal conversion",_=>null};
     if(label==null||grade<1||grade>Item.TopGrade){rows.Add($"Other entry   •   {pair.Value} doses");continue;}
     double factor=ItemUse.ToleranceFactor(hero,new Item{Grade=grade},new Effect{Type=type});
     rows.Add($"{label}   •   Grade {grade}   •   Doses {pair.Value}   •   {factor*100:0.##}% potency");
    }
    lines.Text=rows.Count==0?"No stored tolerance.":string.Join("\n",rows);
   }
   box.VisibilityChanged+=Draw;details.VisibilityChanged+=Draw;
   tol.Toggled+=_=>Draw();tox.Toggled+=_=>Draw();
  }
 }
}
