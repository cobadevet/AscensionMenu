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

public static partial class Stacks{
 public static long Income9(IStoneHolder payee,long n){
  if(n<=0||payee is not Character c)return n;
  double k=SixValue(c,"Ledger income");return k==1?n:(long)Math.Min(long.MaxValue,Math.Round((decimal)n*(decimal)k));
 }
 public static double Practice9(Character c,double n)=>n>0?n*SixValue(c,"Profession XP"):n;
 public static void Month9(World w,GameDate date){
  if(date.TotalMonths!=w.Date.TotalMonths+1||P7(w) is not Character c||!c.Alive||c.ModFive==null)return;
  if(Has(c,"Pause Automation"))return;
  if(Has(c,"Auto Repair Equipment"))foreach(var i in c.Inventory.Where(x=>x.Equippable))i.Integrity=100;
  if(Has(c,"Auto Stop Bleeding"))c.Body.Bleeding=0;
  if(Has(c,"Auto Heal")){c.Body.Heal(10000);c.Body.Blood=100;c.Body.Bleeding=0;}
  if(Has(c,"Auto Refill Qi"))foreach(var path in c.AllPaths)path.State.Qi=path.State.QiRequired;
  if(Has(c,"Auto Restore Dao Heart"))c.DaoHeart=100;
  foreach(var entry in c.ModFive.Where(t=>t.StartsWith("Lock "))){
   var bits=entry[5..].Split(" = ");if(bits.Length!=2||!long.TryParse(bits[1],out var n))continue;
   if(bits[0]=="Stones")c.SpiritStones=Math.Clamp(n,0,999999999999L);
   else if(Attr.Names.Contains(bits[0]))typeof(Attr).GetProperty(bits[0]).SetValue(c.Attributes,(int)Math.Clamp(n,1,999999));
  }
 }
}
public sealed partial class Editor{
 sealed partial class Manager{
  void Automation9(){
   var p=Page("Automation");Header(p,"MONTHLY CARE");
   Note(p,"Runs at the monthly calendar tick. Values can change between ticks. Remove a lock in Active Cheats.");
   Switch(p,"Pause Automation","Suspend monthly care and locks while keeping your choices.");
   Switch(p,"Auto Repair Equipment","Restore carried equipment integrity monthly.");
   Switch(p,"Auto Stop Bleeding","Stop bleeding each month without restoring blood.");
   Switch(p,"Auto Heal","Restore blood and heal injuries each month.");
   Switch(p,"Auto Refill Qi","Replenish all open cultivation paths.");
   Switch(p,"Auto Restore Dao Heart","Return Dao Heart to 100.");
   Header(p,"MONTHLY LOCKS");
   var names=Attr.Names.Append("Stones").ToArray();var target=Pick(p,"Lock",names,0);
   var value=Number(p,"Target value","Lock9",hero.Attributes.Get(names[0]),0,999999999999L);
   target.ItemSelected+=i=>value.Value=names[i]=="Stones"?hero.SpiritStones:hero.Attributes.Get(names[i]);
   ActionButton(p,"Set Monthly Lock",()=>{var key=names[target.Selected];if(key!="Stones"&&(value.Value<1||value.Value>999999))return "Choose an attribute value from 1 to 999,999.";
    var prefix="Lock "+key+" = ";hero.ModFive=(hero.ModFive??[]).Where(x=>!x.StartsWith(prefix)).Append(prefix+(long)value.Value).ToArray();return key+" locked each month.";});
   Go8(p,"Review active locks","Active Cheats");
   Header(p,"MULTIPLIERS");Multipliers10(p);
   Note(p,"Ledger income affects payments through Earn. Profession XP keeps native caps. Combat loot affects material stacks.");
   Rates(p,"Ledger income","Profession XP","Combat material loot");
   Header(p,"TRAINING AND COMBAT");
   Note(p,"Art learning scales the learning stat. Craft quality scales the standing factor. Guaranteed outcomes take priority.");
   Rates(p,"Art learning","Recovery","Craft quality","Damage taken","Breakthrough chance");
   Go8(p,"Cultivation speed","Cultivation");Go8(p,"Gathering yield","World Editor|Apply Gathering Yield");
  }
  VBoxContainer activeList9;
  Dictionary<string,Action<bool>> switches9=new();
  void Active9(Node p){
   activeList9=Add(p,new VBoxContainer());
   Go8(p,"Automation and multipliers","Automation");Go8(p,"Save a cheat profile","Profiles");
  }
  void Sync9(){
   if(activeList9==null)return;
   var current=new Dictionary<string,Action<bool>>();
   foreach(var prop in powers)if((bool)prop.GetValue(hero))current[Words(prop.Name.Replace("Mod","").Replace("Ascension",""))]=v=>prop.SetValue(hero,v);
   if(hero.Body.AscensionShield)current["Damage shield"]=v=>hero.Body.AscensionShield=v;
   if(hero.Body.ModBones)current["Bone protection"]=v=>hero.Body.ModBones=v;
   if(hero.Body.ModOrgans)current["Organ protection"]=v=>hero.Body.ModOrgans=v;
   foreach(var key in hero.ModFive??[])current[key]=v=>{
    var set=(hero.ModFive??[]).ToHashSet();
    if(v){var prefix=key.Contains(" = ")?key.Split(" = ")[0]+" = ":key.StartsWith("Gather x")?"Gather x":null;if(prefix!=null)set.RemoveWhere(x=>x.StartsWith(prefix));set.Add(key);}else set.Remove(key);
    hero.ModFive=set.ToArray();
   };
   void Rate(string label,double val,double normal,Action<double> set){if(val>0&&val!=normal)current[label]=on=>set(on?val:normal);}
   Rate("Speed",hero.ModSpeed,1,x=>hero.ModSpeed=x);Rate("Defense",hero.ModDefense,1,x=>hero.ModDefense=x);Rate("Damage",hero.ModDamage,1,x=>hero.ModDamage=x);
   Rate("Cultivation speed",hero.AscensionRate,1,x=>hero.AscensionRate=x);Rate("Avatar Qi",hero.ModShare,0,x=>hero.ModShare=x);Rate("Avatar realm",hero.ModProjection,0,x=>hero.ModProjection=x);Rate("Plot growth",hero.ModProduction,0,x=>hero.ModProduction=x);
   foreach(var pair in current)switches9[pair.Key]=pair.Value;
   Empty(activeList9);
   foreach(var (key,change) in switches9.OrderBy(x=>x.Key)){
    var line=Row(activeList9);var bits=key.Split(" = ");var title=bits.Length==2&&!key.StartsWith("Lock ")&&int.TryParse(bits[1],out var scale)?bits[0]+"   ×"+(scale/100d).ToString("0.##"):key;
    var label=Add(line,Text(title));label.ClipText=true;label.TooltipText=key;Grow(label);
    var enabled=current.ContainsKey(key);
    var b=Add(line,Btn(enabled?"ON":"OFF",()=>{if(SaveSystem.WritingOut||world.Player!=hero)return;BeforeEdit();change(!enabled);CountFive();Refresh();Status.Text=key+(!enabled?" enabled":" disabled");Flash8();}));
    b.CustomMinimumSize=new Vector2(80,0);b.Modulate=new Color(enabled?"8de3bf":"b6acac");
   }
   if(overview!=null)overview.Text=current.Count+" enabled    /    Toggle individually. Reopen to clear inactive rows.";
   if(indicator!=null)indicator.Text=current.Count+" active";
  }
  sealed record Profile9(string Name,string[] Flags,string[] Tags,bool Shield,bool Bones,bool Organs,double[] Rates);
  void Profiles9(Node p){
   Presets10(p);Header(p,"MY CHEAT PROFILES");
   var slot=Pick(p,"Profile slot",Enumerable.Range(1,8).Select(i=>"Slot "+i),0);
   var name=Add(p,new LineEdit{PlaceholderText="Name this combination",MaxLength=40});
   var preview=Add(p,Text(""));preview.ClipText=true;
   string Path9()=>Path.Combine(Directory.CreateDirectory(Storage).FullName,"cheats-"+slot.Selected+".json");
   Profile9 Read()=>JsonSerializer.Deserialize<Profile9>(File.ReadAllText(Path9()));
   void Draw(){try{if(!File.Exists(Path9())){name.Text="";preview.Text="Empty profile";return;}var pr=Read();name.Text=pr.Name;preview.Text=string.Join("   •   ",pr.Flags.Concat(pr.Tags));preview.TooltipText=preview.Text;}catch{preview.Text="Unreadable profile";}}
   slot.ItemSelected+=_=>Draw();Draw();
   ActionButton(p,"Save Cheat Profile",()=>{
    var pr=new Profile9(name.Text,powers.Where(x=>(bool)x.GetValue(hero)).Select(x=>x.Name).ToArray(),hero.ModFive??[],hero.Body.AscensionShield,hero.Body.ModBones,hero.Body.ModOrgans,[hero.ModDamage,hero.ModDefense,hero.ModSpeed,hero.AscensionRate,hero.ModProduction,hero.ModProjection,hero.ModShare]);
    File.WriteAllText(Path9(),JsonSerializer.Serialize(pr));Draw();return "Cheat profile saved.";},false);
   Risk(p,"Load Cheat Profile",()=>{
    if(!File.Exists(Path9()))return "Empty profile.";var pr=Read();var r=pr.Rates;
    if(r?.Length!=7||r.Any(x=>!double.IsFinite(x)||x<0||x>100000)||pr.Flags==null||pr.Tags==null||pr.Tags.Any(string.IsNullOrWhiteSpace))return "Invalid profile.";
    foreach(var prop in powers)prop.SetValue(hero,pr.Flags.Contains(prop.Name));hero.ModFive=pr.Tags;hero.Body.AscensionShield=pr.Shield;hero.Body.ModBones=pr.Bones;hero.Body.ModOrgans=pr.Organs;
    (hero.ModDamage,hero.ModDefense,hero.ModSpeed,hero.AscensionRate,hero.ModProduction,hero.ModProjection,hero.ModShare)=(r[0],r[1],r[2],r[3],r[4],r[5],r[6]);close();return "Profile loaded.";});
  }
 }
}




