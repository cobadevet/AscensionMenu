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
  void Bulk107(Node p){
   var grade=Pick(p,"Grade",Enumerable.Range(1,7).Select(Item.GradeName).Prepend("All grades"),0);grade.Name="BulkGrade107";
   var kind=Pick(p,"Type",Enum.GetNames<MaterialKind>().Prepend("All types"),0);
   var el=Pick(p,"Element",Enum.GetNames<Element>().Prepend("All elements"),0);
   var filter=InputLine(p,"Name contains","");filter.Name="SupplyName107";
   var count=Field107(p,"Units per material","Units107",10,1,99999,"Amount added to each matching material or the minimum to maintain.");
   var quality=Field107(p,"Quality (%)","MatQuality107",100,1,100,"Quality for newly created stacks.");
   var missing=Check(p,"Only missing materials",false);missing.TooltipText="Skip any material already in the bag, regardless of quality.";
   var summary=Add(p,Text("Choose Preview to check the amount before adding.","a8dfc3"));summary.AutowrapMode=TextServer.AutowrapMode.WordSmart;
   MaterialDef[] Select(bool lockList=false){
    var bag=hero.Inventory.Select(i=>i.MaterialId).ToHashSet();
    return GameData.Materials.Where(m=>!m.Id.Contains('~')&&(grade.Selected==0||grade.Selected==m.Grade)&&(kind.Selected==0||kind.Text==m.Kind.ToString())&&(el.Selected==0||el.Text==m.Element.ToString())&&m.Name.Contains(filter.Text.Trim(),StringComparison.OrdinalIgnoreCase)&&(!missing.ButtonPressed||!bag.Contains(m.Id))).DistinctBy(m=>m.Id).ToArray();
   }
   string token="";
   string Preview(MaterialDef[] rows){
    token=string.Join(",",rows.Select(m=>m.Id))+"|"+count.Value+"|"+quality.Value;
    return summary.Text=$"{rows.Length} types · {rows.Length*(long)count.Value:N0} units · {quality.Value}% quality · "+string.Join(", ",rows.Take(3).Select(x=>x.Name));
   }
   Run107(p,"Preview materials","Count matching catalog entries. With all filters cleared, every base material is included.",()=>Preview(Select()));
   Run107(p,"Add filtered materials","Add the previewed amount of each match once. No filters means all grades.",()=>{
    var rows=Select();var prior=token;Preview(rows);if(prior!=token)return "Review the new totals, then press again.";
    if(rows.Length>1200)return "Narrow the selection to 1,200 types or fewer.";
    token="";foreach(var m in rows)Give(m.CreateItem((int)count.Value,quality.Value/100));return rows.Length+" material types added.";});
   Run107(p,"Refill filtered supplies","Bring matching materials up to the target once, including missing stacks.",()=>Stacks.Top107(world,hero,Select(),(int)count.Value,quality.Value/100)+" types replenished.");
   var recreate=Check(p,"Recreate depleted supplies",true);recreate.TooltipText="Create an absent stack on the next monthly refill.";
   Run107(p,"Maintain filtered supplies","Replace the current supply list. Up to 100 selected types refill once per month.",()=>{
    var rows=Select();if(rows.Length is 0 or >100)return "Select 1–100 types for maintenance.";
    var data=rows.Select(m=>"Supply107|"+m.Id+"|"+(int)count.Value+"|"+(int)quality.Value+"|"+(recreate.ButtonPressed?1:0));
    hero.ModFive=(hero.ModFive??[]).Where(x=>!x.StartsWith("Supply107|")).Concat(data).ToArray();
    return rows.Length+" supplies will refill monthly.";});
   Run107(p,"Refill tracked supplies","Run your monthly supply list immediately.",()=>Stacks.Supply107(world,hero)+" materials refilled.");
   Run107(p,"Clear supply rules","Stop both single-stack and filtered material refills. Keep existing items.",()=>{hero.ModFive=(hero.ModFive??[]).Where(x=>!x.StartsWith("Supply107|")&&!x.StartsWith("Minimum #")).ToArray();return "Refills cleared.";});
   var manuals=InputLine(p,"Manual name","");
   Risk(p,"Add missing manuals",()=>{
    var owned=hero.Inventory.Where(i=>i.Kind==ItemKind.Manual).Select(i=>i.TechniqueId).ToHashSet();
    var books=world.Techniques.Values.Where(t=>!owned.Contains(t.Id)&&t.Name.Contains(manuals.Text.Trim(),StringComparison.OrdinalIgnoreCase)&&(grade.Selected==0||t.Grade==grade.Selected)).Take(100).ToList();
    foreach(var t in books)Give(ItemUse.MakeManual(t));return books.Count+" missing manuals added (100 per batch).";});
   p.GetChild<Button>(-1).TooltipText="Add one missing manual per matching art, up to 100 at a time. Uses grade and manual name.";
  }
  void Forge107(Node p){
   var kinds=new[]{ItemKind.Weapon,ItemKind.Armor,ItemKind.Accessory,ItemKind.Tool,ItemKind.Pill,ItemKind.Poison,ItemKind.Talisman,ItemKind.FormationDisk,ItemKind.Puppet};
   var type=Pick(p,"Piece",kinds.Select(x=>Words(x)),0);type.Name="Piece107";
   var host=Add(p,new VBoxContainer());
   void Build(){
    Empty(host);var k=kinds[type.Selected];var pro=k switch{ItemKind.Pill or ItemKind.Poison=>Profession.Alchemy,ItemKind.Talisman=>Profession.Talismans,ItemKind.Puppet=>Profession.Puppetry,ItemKind.FormationDisk=>Profession.Formations,_=>Profession.Forging};
    var title=InputLine(host,"Name","");title.Name="ForgeName107";
    var grade=Field107(host,"Grade","ForgeRank107",7,1,7,"Choose a grade. Some designs require matching materials.");
    var q=Field107(host,"Quality (%)","ForgeQ107",100,1,100,"Masterpieces always start at full quality.");
    var elements=Elements.Basic.Concat(Elements.Variant).Distinct().ToArray();
    var e=Pick(host,"Element",elements.Select(x=>x.ToString()).Prepend("Automatic"),0);
    var forms=WeaponForms.All.ToArray();var slots=(k==ItemKind.Armor?GearSlots.Armour.AsEnumerable():GearSlots.Accessories.AsEnumerable()).ToArray();
    var form=k==ItemKind.Weapon?Pick(host,"Weapon form",forms.Select(WeaponForms.Name).Prepend("Automatic"),0):null;
    var slot=k is ItemKind.Armor or ItemKind.Accessory?Pick(host,"Slot",slots.Select(GearSlots.Name).Prepend("Automatic"),0):null;
    var serves=k==ItemKind.Tool?Pick(host,"Profession",CraftingRules.ServedProfessions.Select(x=>x.ToString()),0):null;
    var aims=DesignOptimizer.Aims(pro,k,k==ItemKind.Tool);
    var effect=Pick(host,"Primary effect",aims.Select(x=>Words(x)).Prepend("Automatic"),0);
    var strength=Field107(host,"Effect strength (%)","ForgeEffect107",100,1,10000,"Scale the primary effect on the resulting item only.");
    CheckBox Flag(string label,string help,bool on=false){var b=Check(host,label,on);b.TooltipText=help;return b;}
    var master=Flag("Masterpiece","Create a unique full-quality piece with masterpiece effects.");
    var temper=Flag("Heaven-tempered","Make a masterpiece and increase its effect values by 20%.");
    var mark=Flag("Maker's seal","Credit the player as creator.",true);var learn=Flag("Learn recipe","Add the generated design to known recipes.");
    var flags=new[]{master,temper,mark,learn};var saved=new HashSet<string>();
    foreach(var b in flags){if(b.ButtonPressed)saved.Add(b.Text);b.Toggled+=v=>{if(v)saved.Add(b.Text);else saved.Remove(b.Text);};}
    Templates107(host,"forge"+k,title,saved,()=>{foreach(var b in flags)b.ButtonPressed=saved.Contains(b.Text);});
    Run107(host,"Forge piece","Create one item using the game's design generator. Try Automatic if a combination is unavailable.",()=>{
     var choice=new CraftingRules.ForgeChoice(k is ItemKind.Pill or ItemKind.Talisman or ItemKind.FormationDisk or ItemKind.Puppet?null:k,e.Selected>0?elements[e.Selected-1]:null,serves!=null?CraftingRules.ServedProfessions[serves.Selected]:null,form?.Selected>0?forms[form.Selected-1]:null,slot?.Selected>0?slots[slot.Selected-1]:null);
     int? maker=mark.ButtonPressed?hero.Id:null;
     var d=DesignOptimizer.Design(world,world.Rng,pro,(int)grade.Value,maker,DesignOptimizer.Hand.Ancient9,choice,effect.Selected>0?aims[effect.Selected-1]:null);
     if(d==null&&effect.Selected==0){
      foreach(var aim in aims.Take(8)){
       d=DesignOptimizer.Design(world,world.Rng,pro,(int)grade.Value,maker,DesignOptimizer.Hand.Ancient9,choice,aim);
       if(d!=null)break;
      }
     }
     if(d==null||d.Output!=k)return "No matching design. Try another grade, element or effect.";
     var item=CraftingRules.MakeItem(d,master.ButtonPressed||temper.ButtonPressed?1:q.Value/100,maker);
     if(master.ButtonPressed||temper.ButtonPressed)Masterpieces.Make(world.Rng,item,mark.ButtonPressed?hero.FullName:null);
     if(temper.ButtonPressed){item.HeavenTempered=true;foreach(var f in item.Effects)f.Magnitude*=1.2;}
     if(item.Effects.Count>0)item.Effects[0].Magnitude*=strength.Value/100;
     if(title.Text.Trim().Length>0)item.Name=title.Text.Trim();
     if(learn.ButtonPressed)hero.KnownDesigns.Add(d.Id);
     Give(item);return item.Name+" forged.";});
    var choices=hero.Inventory.Where(i=>i.Kind==k).ToArray();if(choices.Length==0)return;
    var pick=Search(host,"Base107","Choose an existing piece…",choices,i=>i.Name);
    Run107(host,"Copy as base","Copy the selected name, grade, element and quality into the draft.",()=>{
     var i=Require(pick());title.Text=i.Name;grade.Value=i.Grade;q.Value=i.Quality*100;e.Selected=Array.IndexOf(elements,i.Element)+1;return "Base loaded.";});
    Run107(host,"Upgrade selected piece","Raise this item's grade by one and restore full quality and integrity.",()=>{
     var i=Require(pick());if(!hero.Inventory.Contains(i))return "Select an item again.";i.Grade=Math.Min(7,i.Grade+1);i.Quality=1;i.Integrity=100;return i.Name+" upgraded.";});
   }
   type.ItemSelected+=_=>Build();Build();
  }
 }
}
public static partial class Stacks {
 static readonly Lazy<Dictionary<string,MaterialDef>> Base107=new(()=>GameData.Materials.Where(m=>!m.Id.Contains('~')).DistinctBy(m=>m.Id).ToDictionary(m=>m.Id));
 static Dictionary<string,int> Counts107(Character c)=>c.Inventory.Where(i=>i.Kind==ItemKind.Material&&i.MaterialId!=null).GroupBy(i=>i.MaterialId).ToDictionary(g=>g.Key,g=>(int)Math.Min(int.MaxValue,g.Sum(i=>(long)i.Count)));
 public static int Top107(World w,Character c,IEnumerable<MaterialDef> rows,int amount,double quality){
  var have=Counts107(c);int n=0;foreach(var m in rows){int need=amount-have.GetValueOrDefault(m.Id);if(need>0){Inventory.Add(w,c.Inventory,m.CreateItem(need,quality));n++;}}return n;
 }
 public static int Supply107(World w,Character c){
  Dictionary<string,int> have=null;Dictionary<long,Item> byId=null;int n=0;
  foreach(string t in c.ModFive??[]){
   if(t.StartsWith("Minimum #")){
    byId??=c.Inventory.Where(i=>i.Stackable&&i.Kind==ItemKind.Material).DistinctBy(i=>i.Id).ToDictionary(i=>i.Id);
    var a=t[9..].Split(" = ");if(a.Length==2&&long.TryParse(a[0],out long id)&&int.TryParse(a[1],out int min)&&byId.TryGetValue(id,out var stack)&&stack.Count<min){stack.Count=Math.Clamp(min,1,99999);n++;}}
  }
  foreach(string t in c.ModFive??[])if(t.StartsWith("Supply107|")){
   var a=t.Split('|');if(a.Length!=5||!Base107.Value.TryGetValue(a[1],out var m)||!int.TryParse(a[2],out int amount)||!int.TryParse(a[3],out int q))continue;
   have??=Counts107(c);int now=have.GetValueOrDefault(m.Id),need=Math.Clamp(amount,1,99999)-now;
   if(need>0&&(now>0||a[4]=="1")){Inventory.Add(w,c.Inventory,m.CreateItem(need,Math.Clamp(q,1,100)/100d));have[m.Id]=now+need;n++;}
  }
  return n;
 }
}
