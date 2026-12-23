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
  Maintain102(w,c);
  if(Has(c,"Maintain Lifespan")&&!c.ModFreezeAge)c.BirthDate=c.BirthDate.AddMonths(1);
  if(Has(c,"Care for Favorites"))Editor.Care101(w,c);
  Supply107(w,c);
  if(Has(c,"Stay Saint"))foreach(var job in Enum.GetValues<Profession>())c.Skill(job).Level=100;
  if(c.EnlightenedSince!=null&&Has(c,"Keep enlightenment"))c.EnlightenedSince=w.Date;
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
   Monthly101(p);Header(p,"MONTHLY LOCKS");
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
   Rates(p,"Travel speed","Material discovery","Crafting speed");
   var extra=Fold102(p,"More rates · relationships, combat and crafting");
   Note(extra,"Positive opinion toward you, Dharma XP, Weapon Body training (annual limit applies) and stackable craft output. Art learning and combat material loot are separate above.");
   Rates(extra,"Relationship gain","Dharma XP","Weapon training","Crafting output");
   Go8(p,"Cultivation speed","Cultivation");Go8(p,"Gathering yield","World Editor|Apply Gathering Yield");
  }
  VBoxContainer activeList9;
  Dictionary<string,Action<bool>> switches9=new();
  readonly HashSet<string> picked101=new();
  LineEdit filter101;OptionButton kind101;CheckBox modified101;
  void Active9(Node p){
   var bar=Row(p);filter101=Add(bar,new LineEdit{PlaceholderText="Filter overrides…",ClearButtonEnabled=true});Grow(filter101);
   kind101=Pick(p,"Show",new[]{"All","Switches","Rates","Monthly rules"},0);
   modified101=Check(bar,"Enabled only",false);
   var ratesOnly102=Check(p,"Modified rates only",false);
   ratesOnly102.Toggled+=on=>{kind101.Selected=on?2:0;modified101.ButtonPressed=on;Filter101();};
   kind101.ItemSelected+=_=>ratesOnly102.SetPressedNoSignal(kind101.Selected==2&&modified101.ButtonPressed);
   modified101.Toggled+=_=>ratesOnly102.SetPressedNoSignal(kind101.Selected==2&&modified101.ButtonPressed);
   var tools=Row(p);
   foreach(bool on in new[]{true,false})ActionButton(tools,on?"Enable Selected":"Disable Selected",()=>{
    foreach(var key in picked101.ToArray())if(switches9.TryGetValue(key,out var fn))fn(on);
    picked101.Clear();return "Selection applied.";});
   ActionButton(tools,"Reset Selected",()=>{
    foreach(var key in picked101.ToArray())if(switches9.Remove(key,out var fn))fn(false);
    picked101.Clear();return "Selected overrides restored to defaults.";});
   Add(tools,Btn("Clear Selection",()=>{picked101.Clear();Sync9();}));
   filter101.TextChanged+=_=>Filter101();kind101.ItemSelected+=_=>Filter101();modified101.Toggled+=_=>Filter101();
   activeList9=Add(p,new VBoxContainer());
   Go8(p,"Automation and multipliers","Automation");Go8(p,"Save a cheat profile","Profiles");
  }
  void Filter101(){
   if(activeList9==null)return;
   foreach(var row in activeList9.GetChildren().OfType<Control>()){
    string key=row.GetChild<Label>(0).TooltipText;
    int group=key.StartsWith("Lock ")||key.StartsWith("Keep age #")||key=="Supply maintenance"||key.StartsWith("Minimum #")||key.StartsWith("Auto ")||key is "Care for Favorites" or "Maintain Lifespan" or "Pause Automation"?3:key.Contains(" = ")||key.StartsWith("Gather x")||key is "Damage" or "Defense" or "Speed" or "Cultivation speed" or "Avatar Qi" or "Avatar realm" or "Plot growth"?2:1;
    row.Visible=(!modified101.ButtonPressed||row.GetChild<Button>(1).Text=="ON")&&(kind101.Selected==0||kind101.Selected==group)&&key.Contains(filter101.Text.Trim(),StringComparison.OrdinalIgnoreCase);
   }
  }
  void Sync9(){
   if(activeList9==null)return;
   var current=new Dictionary<string,Action<bool>>();
   foreach(var prop in powers)if((bool)prop.GetValue(hero))current[Words(prop.Name.Replace("Mod","").Replace("Ascension",""))]=v=>prop.SetValue(hero,v);
   if(hero.Body.AscensionShield)current["Damage shield"]=v=>hero.Body.AscensionShield=v;
   if(hero.Body.ModBones)current["Bone protection"]=v=>hero.Body.ModBones=v;
   if(hero.Body.ModOrgans)current["Organ protection"]=v=>hero.Body.ModOrgans=v;
   var supplies=(hero.ModFive??[]).Where(t=>t.StartsWith("Supply107|")).ToArray();
   if(supplies.Length>0)current["Supply maintenance"]=on=>{
    var remaining=(hero.ModFive??[]).Where(t=>!t.StartsWith("Supply107|"));
    hero.ModFive=(on?remaining.Concat(supplies):remaining).ToArray();
   };
   foreach(var key in (hero.ModFive??[]).Where(t=>!t.StartsWith("Supply107|")))current[key]=v=>{
    var set=(hero.ModFive??[]).ToHashSet();
    if(v){var prefix=key.Contains(" = ")?key.Split(" = ")[0]+" = ":key.StartsWith("Gather x")?"Gather x":null;if(key.StartsWith("Event107|"))prefix=key[..(key.LastIndexOf('|')+1)];if(prefix!=null)set.RemoveWhere(x=>x.StartsWith(prefix));set.Add(key);}else set.Remove(key);
    hero.ModFive=set.ToArray();
   };
   void Rate(string label,double val,double normal,Action<double> set){if(val>0&&val!=normal)current[label]=on=>set(on?val:normal);}
   Rate("Speed",hero.ModSpeed,1,x=>hero.ModSpeed=x);Rate("Defense",hero.ModDefense,1,x=>hero.ModDefense=x);Rate("Damage",hero.ModDamage,1,x=>hero.ModDamage=x);
   Rate("Cultivation speed",hero.AscensionRate,1,x=>hero.AscensionRate=x);Rate("Avatar Qi",hero.ModShare,0,x=>hero.ModShare=x);Rate("Avatar realm",hero.ModProjection,0,x=>hero.ModProjection=x);Rate("Plot growth",hero.ModProduction,0,x=>hero.ModProduction=x);
   foreach(var pair in current)switches9[pair.Key]=pair.Value;
   Empty(activeList9);
   foreach(var (key,change) in switches9.OrderBy(x=>x.Key)){
    var line=Row(activeList9);var bits=key.Split(" = ");var title=bits.Length==2&&!key.StartsWith("Minimum #")&&!key.StartsWith("Lock ")&&int.TryParse(bits[1],out var scale)?bits[0]+"   ×"+(scale/100d).ToString("0.##"):key;
    if(key.StartsWith("Event107|")){var e=key.Split('|');if(e.Length==3)title=e[1].Replace("more:","").Replace('_',' ')+" · "+(e[2]=="0"?"Never":e[2]=="1000"?"Always":"×"+e[2]);}
    if(key=="Supply maintenance")title+=" · "+supplies.Length+" materials";
    var label=Add(line,Text(title));label.ClipText=true;label.TooltipText=key;Grow(label);
    var enabled=current.ContainsKey(key);
    var b=Add(line,Btn(enabled?"ON":"OFF",()=>{if(SaveSystem.WritingOut||world.Player!=hero)return;BeforeEdit();change(!enabled);CountFive();Refresh();Status.Text=key+(!enabled?" enabled":" disabled");Flash8();}));
    string target=Destination102(key);b.TooltipText=(enabled?"Turn off ":"Turn on ")+title+(target==null?".":" in "+target+".")+"\n"+(Explain106(key)??"Changes this override without resetting other rules.");
    if(target!=null)Add(line,Btn("Open",()=>jump?.Invoke(target))).TooltipText="Open "+target;
    var mark=Check(line,"",picked101.Contains(key));mark.TooltipText="Select for group changes";mark.Toggled+=v=>{if(v)picked101.Add(key);else picked101.Remove(key);};b.CustomMinimumSize=new Vector2(80,0);b.Modulate=new Color(enabled?"8de3bf":"b6acac");
   }
   Filter101();if(overview!=null)overview.Text=current.Count+" enabled    /    Toggle individually. Reopen to clear inactive rows.";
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
   void Draw(){try{if(!File.Exists(Path9())){name.Text="";preview.Text="Empty profile";return;}var pr=Read();name.Text=pr.Name;preview.Text=Diff102(pr);preview.TooltipText=preview.Text;}catch{preview.Text="Unreadable profile";}}
   slot.ItemSelected+=_=>Draw();Draw();
   ProfileTools101(p,Path9,Read,Draw,name);
   var choose=Row(p);var flags101=Check(choose,"Switches",true);var rates101=Check(choose,"Rates",true);var auto101=Check(choose,"Rules & locks",true);
   string Write102(){
    var pr=new Profile9(name.Text,powers.Where(x=>(bool)x.GetValue(hero)).Select(x=>x.Name).ToArray(),(hero.ModFive??[]).Where(t=>!t.StartsWith("Keep age #")).ToArray(),hero.Body.AscensionShield,hero.Body.ModBones,hero.Body.ModOrgans,[hero.ModDamage,hero.ModDefense,hero.ModSpeed,hero.AscensionRate,hero.ModProduction,hero.ModProjection,hero.ModShare]);
    Atomic101(Path9(),JsonSerializer.Serialize(pr));Draw();return "Cheat profile saved.";}
   ActionButton(p,"Save Cheat Profile",()=>File.Exists(Path9())?"Slot occupied. Choose Overwrite Profile.":Write102(),false);
   Risk(p,"Overwrite Profile",()=>File.Exists(Path9())?Write102():"Use Save Cheat Profile for empty slots.");
   Risk(p,"Load Cheat Profile",()=>{
    if(!File.Exists(Path9()))return "Empty profile.";var pr=Read();var r=pr.Rates;
    if(r?.Length!=7||r.Any(x=>!double.IsFinite(x)||x<0||x>100000)||pr.Flags==null||pr.Tags==null||pr.Tags.Any(string.IsNullOrWhiteSpace))return "Invalid profile.";
    bool Want(string t)=>t.StartsWith("Supply107|")||t.StartsWith("Auto ")||t.StartsWith("Lock ")||t.StartsWith("Minimum #")||t is "Pause Automation" or "Maintain Lifespan" or "Care for Favorites"?auto101.ButtonPressed:t.Contains(" = ")||t.StartsWith("Gather x")?rates101.ButtonPressed:flags101.ButtonPressed;
    hero.ModFive=(hero.ModFive??[]).Where(t=>t.StartsWith("Keep age #")||!Want(t)).Concat(pr.Tags.Where(t=>!t.StartsWith("Keep age #")&&Want(t))).Distinct().ToArray();
    if(flags101.ButtonPressed){foreach(var prop in powers)prop.SetValue(hero,pr.Flags.Contains(prop.Name));hero.Body.AscensionShield=pr.Shield;hero.Body.ModBones=pr.Bones;hero.Body.ModOrgans=pr.Organs;}
    if(rates101.ButtonPressed)(hero.ModDamage,hero.ModDefense,hero.ModSpeed,hero.AscensionRate,hero.ModProduction,hero.ModProjection,hero.ModShare)=(r[0],r[1],r[2],r[3],r[4],r[5],r[6]);close();return "Profile loaded.";});
  }
 }
}
