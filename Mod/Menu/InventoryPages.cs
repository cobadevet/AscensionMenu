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
  static T Require<T>(T item)where T:class=>item??throw new InvalidOperationException("Choose a matching entry first.");
  Item Give(Item it)=>Inventory.Add(world,hero.Inventory,it);
  Item CopyItem(Item it){
   if(it.SpiritId!=null||it.Souls?.Count>0||it.Egg!=null||it.Sealed!=null||it.TotemSoul!=null||it.NatalBond>0||it.BoundSouls>0)throw new Exception("Linked, sealed and living items cannot be copied.");
   if(it.Keepsake!=null)throw new InvalidOperationException("Remove the keepsake mark before copying.");var copy=it.CloneUnits(1);copy.Id=0;copy.WeaponSetId=0;copy.WeaponSetSize=0;return copy;
  }
  void Equipment(){
   var page=Page("Equipment");Header(page,"INVENTORY EDITOR");
   var fields=new VBoxContainer();
   void Edit(Item it){
    Empty(fields);if(it==null)return;Gear101(fields,it);
    var grade=Number(fields,"Grade","EditGrade",it.Grade,1,7);
    var quality=Number(fields,"Quality (%)","EditQuality",it.Quality*100,0,100);
    var values=it.Effects.Select((e,i)=>Number(fields,Words(e.Type),"Effect"+i,e.Magnitude,-999999,999999,0.1)).ToList();
    ActionButton(fields,"Apply Item Changes",()=>{
     it.Grade=(int)grade.Value;it.Quality=quality.Value/100;
     for(int i=0;i<values.Count;i++)it.Effects[i].Magnitude=values[i].Value;
     return "Updated "+it.Name;
    });
    ActionButton(fields,"Duplicate Item",()=>{Give(CopyItem(it));return "Added one copy of "+it.Name;});
   }
   Search(page,"Gear","Search inventory…",hero.Inventory,x=>x.Name+"   #"+x.Id+"  "+x.Kind+" G"+x.Grade+(config.Protected.Contains(x.Name)?" Favorite":""),Edit);Add(page,fields);
   Header(page,"CUSTOM WEAPON & ARMOR");
   var name=InputLine(page,"Name","Starfall");
   var type=Pick(page,"Item type",new[]{"Weapon","Armor"},0);
   var form=EnumField(page,"Weapon form",TechniqueForm.Sword);
   var slot=EnumField(page,"Armor slot",GearSlot.Chest);
   var elem=EnumField(page,"Element",Element.Metal);
   var rank=Number(page,"Grade","GearGrade",7,1,7);
   var power=Number(page,"Damage or defense","GearPower",120,1,999999);
   var fx=EnumField(page,"Extra effect",EffectType.Speed);
   var extra=Number(page,"Extra magnitude (0 = off)","GearEffect",0,0,99999);
   ActionButton(page,"Create Equipment",()=>{
    bool weapon=type.Selected==0;
    var it=new Item{Name=string.IsNullOrWhiteSpace(name.Text)?"Starfall":name.Text.Trim(),Grade=(int)rank.Value,Quality=1,Kind=weapon?ItemKind.Weapon:ItemKind.Armor,WeaponForm=weapon?form():null,Slot=weapon?null:slot(),Element=elem()};
    it.Effects.Add(new Effect{Type=weapon?EffectType.Damage:EffectType.Defense,Magnitude=power.Value});
    if(extra.Value>0)it.Effects.Add(new Effect{Type=fx(),Magnitude=extra.Value,Element=elem(),Param=fx()==EffectType.AttributeBoost?"Strength":null});
    Give(it);return "Forged "+it.Name+". Reopen to refresh the inventory.";
   });
   Note(page,"The game only uses effects supported by the chosen item type.");
  }
  void Craft(){
   var page=Page("Crafting");Craft104(page);Header(page,"TREASURES");
   ActionButton(page,"Spawn Heavenly Treasure",()=>Give(HeavenTreasures.Roll(world.Rng)).Name+" added.");
   var raw=EnumField(page,"Primordial material",PrimordialKind.ChaosStone);
   ActionButton(page,"Spawn Primordial Material",()=>raw()==PrimordialKind.None?"Choose a material.":PrimordialMaterials.GiveRaw(world,hero,raw(),"Ascension").Name+" added.");
   Header(page,"DESIGNS & RECIPES");
   ActionButton(page,"Learn All World Designs",()=>{hero.KnownDesigns.UnionWith(world.Designs.Keys);return $"{hero.KnownDesigns.Count} designs known.";});
   ActionButton(page,"Unlock Material Recipes",()=>{hero.ModRecipes=true;foreach(var process in Processing.All)foreach(var m in GameData.Materials.Where(x=>process.Inputs.Contains(x.Kind)))hero.KnownRecipes.Add(Processing.IdOf(process,m.Id,null,100));return $"{hero.KnownRecipes.Count} material recipes known.";});
   var design=Search(page,"Design","Search designs…",world.Designs.Values,x=>x.Name+"   /   "+x.Output);
   ActionButton(page,"Free Craft   /   Guaranteed Success",()=>{
    var d=Require(design());var it=CraftingRules.MakeItem(d,1,hero.Id);Give(it);hero.KnownDesigns.Add(d.Id);return "Crafted "+it.Name;
   });
   Note(page,"Free Craft produces the selected design at full quality without consuming materials or advancing time. Regular crafting is unchanged.");
  }
  void Forge(){
   var page=Page("Technique Forge");Header(page,"CREATE A TECHNIQUE");
   var name=InputLine(page,"Name","Falling Star");
   var kind=EnumField(page,"Type",TechniqueKind.Attack);
   var form=EnumField(page,"Form",TechniqueForm.Sword);
   var element=EnumField(page,"Element",Element.Lightning);
   var trait=EnumField(page,"Trait",TechniqueTrait.Piercing);
   var grade=Number(page,"Grade","ForgeGrade",7,1,7);var quality=Number(page,"Quality (%)","ForgeQuality",100,1,100);
   var mastery=Number(page,"Mastery","ForgeMastery",100,0,100);
   var power=Number(page,"Power (0 = automatic)","ForgePower",0,0,999999);
   var cost=Number(page,"Qi cost (-1 = automatic)","ForgeCost",-1,-1,999999);
   var manual=Check(page,"Also create a manual",true);
   ActionButton(page,"Create Technique",()=>{
    if(string.IsNullOrWhiteSpace(name.Text))return "Enter a name.";
    var t=TechniqueForge.Create(world,world.Rng,kind(),element(),form(),trait(),(int)grade.Value,quality.Value/100,hero.Id,name.Text.Trim(),kind()==TechniqueKind.Craft?Profession.Alchemy:null);
    if(power.Value>0)t.Power=power.Value;if(cost.Value>=0)t.QiCost=cost.Value;TechniqueForge.Redescribe(t);
    FactionSystem.Learn(hero,t,false,mastery.Value);
    if(hero.Knows(t.Id)==null)hero.Techniques.Add(new KnownTechnique{TechniqueId=t.Id,Mastery=mastery.Value});
    if(manual.ButtonPressed)Give(ItemUse.MakeManual(t));
    return "Created "+t.Name+"   #"+t.Id;
   });
   Note(page,"Use a matching form and type. Soul and natal cooldowns can be disabled in Combat.");
  }
  static void Empty(Node holder){foreach(var n in holder.GetChildren()){holder.RemoveChild(n);n.QueueFree();}}
 }
}
