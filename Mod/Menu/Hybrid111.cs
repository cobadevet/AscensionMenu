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
public static partial class Stacks {
 // Stored per character. Existing saves have no array until a setting is applied.
 internal static double Option111(Character c,int i,double fallback=0)=>c.Hybrid111 is {Length:20} a?a[i]:fallback;
 public static int Hands111(int n,Character c){
  if(n==0)return 0;
  var slots=(int)Option111(c,0);
  if(slots>0)return Math.Clamp(slots,1,6);
  if(c.Race!=Race.Asura&&(Option111(c,18)==1||c.Body.AnatomyId=="asura_1"||MadePeoples.Has(c,"arms")))return Math.Min(6,n+2);
  return n;
 }
 public static double Share111(double value,Character c)=>value<=0?value:Option111(c,1)==1?1:value*Option111(c,2,1);
 public static double Learn111(double value,Character c)=>value*Option111(c,3,1);
 public static double Cap111(double value,Character c)=>Option111(c,4)==1?100:value;
 public static int Flying111(int value,Character c)=>value>0&&Option111(c,5)>0?(int)Option111(c,5):value;
 public static double Path111(double value,Character c,CultivationPath p)=>value*(p switch{
  CultivationPath.Qi=>Option111(c,6,1),CultivationPath.Body=>Option111(c,7,1)*(Option111(c,12)==1&&!MadePeoples.Has(c,"core")?1.2:1),
  CultivationPath.Soul=>Option111(c,8,1),_=>1});
 public static double Dao111(double value,Character c)=>value*Option111(c,9,1);
 public static double Attack111(double value,Character c)=>value*Option111(c,10,1);
 public static double Guard111(double value,Character c)=>value*Option111(c,11,1);
 public static double Power111(double value,Character c)=>value*(Option111(c,13)==1&&!MadePeoples.Has(c,"venom")?1.05:1)*(Option111(c,14)==1&&!MadePeoples.Has(c,"flame")?1.05:1);
 public static double Mastery111(double value,Character c)=>value*Option111(c,19,1);
 internal static double LineScale111(Character c)=>Bloodlines.Of(c)==null?Math.Clamp(c.BloodlinePurity/100,0,1):Bloodlines.Strength(c);
}
public sealed partial class Editor {
 static double[] Settings111(Character c)=>c.Hybrid111 is {Length:20} a?(double[])a.Clone():[0,0,1,1,0,0,1,1,1,1,1,1,0,0,0,0,1,0,0,1];
 static readonly double[] Limits111=[6,1,10,100,1,6,20,20,20,20,10,10,1,1,1,1,20,100000,1,100];
 sealed record Build111(double[] Settings,string[] Lines,string[] Bodies,double Purity,double Hands,Dictionary<TechniqueForm,double> Intent);
 static readonly System.Runtime.CompilerServices.ConditionalWeakTable<Character,Build111> previous111=new();
 static Build111 Snapshot111(Character c)=>new(Settings111(c),c.AscensionLines?.ToArray()??[],c.AscensionBodies?.ToArray()??[],c.BloodlinePurity,c.HandMastery,new(c.WeaponIntents));
 static void Remember111(Character c){previous111.Remove(c);previous111.Add(c,Snapshot111(c));}
 static bool Valid111(Build111 x){
  if(x?.Settings?.Length!=20||x.Lines==null||x.Bodies==null||x.Intent==null||x.Purity is <0 or >100||x.Hands is <0 or >100)return false;
  for(int i=0;i<20;i++){double n=x.Settings[i];if(!double.IsFinite(n)||n>Limits111[i]||n<(i is 2 or 3 or 6 or 7 or 8 or 9 or 10 or 11 or 16 or 19?.1:0))return false;}
  return x.Intent.All(e=>Enum.IsDefined(e.Key)&&e.Value is >=0 and <=100)&&x.Lines.All(id=>Bloodlines.Every.Any(l=>l.Species==id))&&x.Bodies.All(id=>GameData.Physiques.Any(p=>p.Id==id));
 }
 static void Apply111(Character c,Build111 x){
  if(!Valid111(x))throw new InvalidDataException("Unsupported build or unknown gifts.");
  var line=Bloodlines.Of(c)?.Species??c.Bloodline;
  var prior=c.Hybrid111;var hands=c.HandMastery;
  try{c.Hybrid111=x.Settings;c.HandMastery=x.Hands;if(c.ReadiedWeaponIds.Count>WeaponForms.MaxReadied(c)||c.AloftWeaponIds.Count>WeaponForms.FlyingSlots(c))throw new InvalidDataException("Clear secondary weapons first.");}
  finally{c.Hybrid111=prior;c.HandMastery=hands;}
  var lines=x.Lines.Distinct().Where(id=>id!=line).ToArray();
  var bodies=x.Bodies.Distinct().Where(id=>id!=c.PhysiqueId).ToArray();
  c.AscensionLines=lines.Length>0?lines:null;c.AscensionBodies=bodies.Length>0?bodies:null;
  c.Hybrid111=x.Settings.ToArray();c.HandMastery=x.Hands;c.WeaponIntents=new(x.Intent);
  if(!c.IsBeast&&!c.IsGhost&&!c.IsArtifactSpirit)c.BloodlinePurity=x.Purity;
  c.Attributes.AscensionBonus=null;typeof(Bloodlines).GetMethod("Recompute",System.Reflection.BindingFlags.Static|System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Public).Invoke(null,new object[]{c});Stacks.Recompute(c);
 }
 static string LibraryPath111=>Path.Combine(Path.GetDirectoryName(Config),"hybrids.json");
 static Dictionary<string,Build111> Library111(){
  if(!File.Exists(LibraryPath111))return new();
  return JsonSerializer.Deserialize<Dictionary<string,Build111>>(File.ReadAllText(LibraryPath111))??new();
 }
 static void Store111(Dictionary<string,Build111> all){
  var path=LibraryPath111;File.WriteAllText(path+".tmp",JsonSerializer.Serialize(all));File.Move(path+".tmp",path,true);
 }
 static void StartHybrid111(Character c,string key){
  if(string.IsNullOrEmpty(key)||key=="Unchanged")return;
  try{if(Library111().TryGetValue(key,out var x)&&Valid111(x))Apply111(c,x);}catch(Exception){GD.PrintErr("Skipped unreadable hybrid preset.");}
 }
 static bool CanChange111(Character c)=>!c.IsBeast&&!c.IsGhost&&!c.IsArtifactSpirit&&!c.IsJiangshi&&c.Plant==null&&c.Body.AnatomyId is "humanoid" or "asura_1";
 static MadePeople Register111(World w,Character maker,string name,string plural,string beast,string[] gifts){
  name=name.Trim();plural=plural.Trim();
  bool Good(string n)=>n.Length is >=2 and <=40&&!n.Any(char.IsControl)&&n.IndexOfAny(['[',']'])<0;
  if(!Good(name)||plural.Length>0&&!Good(plural)||Races.All.Any(x=>string.Equals(x.Name,name,StringComparison.OrdinalIgnoreCase)))throw new ArgumentException("Use a unique plain name of 2–40 characters.");
  if(w.MadePeoples.Count>=MadePeoples.Most||w.MadePeoples.Where((x,i)=>x.Index!=i).Any())throw new InvalidOperationException("No free race slot in this world.");
  if(!Beasts.Kinds.Any(x=>x.Name==beast)||gifts.Any(g=>!MadePeoples.Gifts.Contains(g)))throw new ArgumentException("Choose a known beast and gifts.");
  var race=new MadePeople{Index=w.MadePeoples.Count,Name=name,Plural=plural.Length==0?name:plural,Beast=beast,Gifts=gifts.Distinct().ToList(),MakerId=maker.Id,Year=w.Date.Year};
  w.MadePeoples=[..w.MadePeoples,race];return race;
 }
 static void Spawn111(World w,Character maker,MadePeople race,int count){
  if(!w.MadePeoples.Contains(race)||count is <1 or >12)throw new ArgumentException("Select an existing people and 1–12 members.");
  var place=w.LocationOf(maker);
  if(UpperRealm.IsUpper(w,place)||place.Type is LocationType.InnerWorld or LocationType.RealmChamber)throw new InvalidOperationException("Travel to the lower world first.");
  for(int n=0;n<count;n++){
   var c=CharacterFactory.RollCultivator(w.Rng,w.Date,MajorRealm.QiCondensation,new CharacterOptions{AgeYears=16});
   c.SpiritStones=0;w.Add(c);Races.Become(c,race.Race,w.Rng);c.LocationId=maker.LocationId;c.HomeLocationId=maker.LocationId;c.RelationTo(maker.Id).Opinion=80;
  }
 }
 sealed partial class Manager {
  void Restore111(Node p){
   ActionButton(p,"Undo Last Hybrid or Mastery Edit",()=>{
    if(!previous111.TryGetValue(hero,out var x))return "No personal edit to undo in this session.";
    Apply111(hero,x);previous111.Remove(hero);close();return "Personal build restored.";
   });
   Note(p,"Undo covers personal bonuses, mastery and intent. World races, anatomy and gear require a separate save.");
  }
  void HybridLab111(){
   var p=Page("Hybrid Lab");Header(p,"HYBRID LAB");
   Note(p,$"{hero.FullName} · {hero.Body.AnatomyId} · {WeaponHands.Hands(hero)} hands · {world.MadePeoples.Count}/3 created peoples");
   More104(p,"Personal traits",b=>{
    Note(b,"Bonuses only affect this character. They do not replace your race, body or species.");
    var a=Settings111(hero);
    var toggles=new[]{("Beast core · Body +20%",12),("Venom · power +5%",13),("Flame · power +5%",14),("Wings · travel +30%",15),("Four arms · weapon slots",18)};
    var flags=toggles.Select(x=>Check(b,x.Item1,a[x.Item2]==1)).ToArray();
    var fields=new[]{("Qi cultivation",6),("Body cultivation",7),("Soul cultivation",8),("Dao learning",9),("Attack",10),("Defence",11),("Healing",16),("Extra years",17)};
    var nums=fields.Select(x=>Number(b,x.Item1,"Hybrid111"+x.Item2,a[x.Item2],x.Item2==17?0:.1,Limits111[x.Item2],x.Item2==17?1:.1)).ToArray();
    var preview=Add(b,Text("","94c9ba"));preview.AutowrapMode=TextServer.AutowrapMode.WordSmart;
    void Draw()=>preview.Text=$"Preview · Body ×{nums[1].Value*(flags[0].ButtonPressed&&!MadePeoples.Has(hero,"core")?1.2:1):0.##} · Healing ×{nums[6].Value:0.#} · {flags.Count(x=>x.ButtonPressed)} gifts";
    foreach(var f in flags)f.Toggled+=_=>Draw();foreach(var n in nums)n.ValueChanged+=_=>Draw();Draw();
    ActionButton(b,"Apply Personal Traits",()=>{var v=Settings111(hero);Remember111(hero);
     for(int i=0;i<flags.Length;i++)v[toggles[i].Item2]=flags[i].ButtonPressed?1:0;
     for(int i=0;i<nums.Length;i++)v[fields[i].Item2]=nums[i].Value;hero.Hybrid111=v;return "Personal traits applied.";});
    ActionButton(b,"Reset Personal Traits",()=>{Remember111(hero);var v=Settings111(hero);for(int i=6;i<=18;i++)v[i]=i<=11||i==16?1:0;hero.Hybrid111=v;return "Race and weapon settings kept.";});
   });
   More104(p,"Race creator",b=>{
    Note(b,"Permanent world change. Create one of three peoples without consuming time, a beast or an inner world. Add members separately.");
    var name=InputLine(b,"Name","");var plural=InputLine(b,"Plural","");
    var animal=Search(b,"Base111","Find a beast…",Beasts.Kinds,x=>x.Name,x=>{});
    var gifts=MadePeoples.Gifts.ToDictionary(g=>g,g=>Check(b,MadePeoples.GiftWords(g),false));
    Risk(b,"Register New People",()=>{var race=Register111(world,hero,name.Text,plural.Text,Require(animal()).Name,gifts.Where(x=>x.Value.ButtonPressed).Select(x=>x.Key).ToArray());close();return race.Name+" registered.";});
   });
   More104(p,"World peoples",b=>{
    if(world.MadePeoples.Count==0)Note(b,"Create a people first.");
    foreach(var race in world.MadePeoples)More104(b,race.Name,v=>{
     Note(v,race.Beast+" · Editing gifts affects all members. Existing bodies are not rebuilt.");
     var gifts=MadePeoples.Gifts.ToDictionary(g=>g,g=>Check(v,MadePeoples.GiftWords(g),race.Gifts.Contains(g)));
     Risk(v,"Update "+race.Name+" Gifts",()=>{race.Gifts=gifts.Where(x=>x.Value.ButtonPressed).Select(x=>x.Key).ToList();Races.UseMade(world.MadePeoples);return "World gifts updated.";});
     var number=Number(v,"Members","People111",6,1,12);
     Risk(v,"Spawn "+race.Plural,()=>{Spawn111(world,hero,race,(int)number.Value);return "Members spawned nearby.";});
     if(CanChange111(hero))Risk(v,"Become "+race.Name,()=>{if(!CanChange111(hero))return "Return to humanoid form.";Races.Become(hero,race.Race,world.Rng);close();return "Race changed.";});
     else Note(v,"Changing race needs a compatible humanoid body.");
    });
   });
   More104(p,"Compatible anatomy",Anatomy111);More104(p,"Templates & sharing",Templates111);Restore111(p);
  }

  void Anatomy111(Node p){
   Note(p,"Physical body: "+hero.Body.AnatomyId+". Personal wings and arms are bonuses. Physical changes rebuild the body and reset injuries.");
   if(!CanChange111(hero)||hero.Race==Race.Asura){Note(p,"This form keeps its native anatomy. Use Player → Anatomy for repairs.");return;}
   void Change(string id){
    var previous=hero.Body;var next=Body.Create(id);Congenital.Carry(previous,next);
    next.ModBones=previous.ModBones;next.ModOrgans=previous.ModOrgans;hero.Body=next;
   }
   Risk(p,"Use Four-Arm Anatomy",()=>{if(!CanChange111(hero))return "Incompatible form.";Change("asura_1");close();return "Body changed.";});
   Risk(p,"Restore Humanoid Anatomy",()=>{if(!CanChange111(hero)||hero.ReadiedWeaponIds.Count>0)return "Use a compatible body and clear secondary weapons first.";Change("humanoid");close();return "Body changed.";});
  }
  void Templates111(Node b){
   var library=Library111();var keys=library.Keys.OrderBy(x=>x).ToArray();
   var pick=Pick(b,"Saved build",keys.Length==0?new[]{"No templates"}:keys,0);
   var title=InputLine(b,"New name","");
   var code=Add(b,new LineEdit{PlaceholderText="Paste a shared build code",MaxLength=32768});Grow(code);
   Note(b,"Saves personal bonuses, extra bloodlines and physiques, weapon intent and mastery. No race, world IDs, equipment or anatomy.");
   string Key(){var k=title.Text.Trim();if(k.Length is <1 or >40||k=="Unchanged"||k.Any(char.IsControl)||library.ContainsKey(k))throw new ArgumentException("Use a fresh name of 1–40 characters.");return k;}
   string Current(){if(pick.Selected<0||pick.Selected>=keys.Length||!library.ContainsKey(keys[pick.Selected]))throw new ArgumentException("Reopen Templates and select a build.");return keys[pick.Selected];}
   string Save(string name,Build111 x){if(!Valid111(x))return "Invalid or incompatible build.";library.Add(name,x);Store111(library);return "Saved. Reopen Templates to refresh.";}
   ActionButton(b,"Save Personal Template",()=>Save(Key(),Snapshot111(hero)),false);
   Risk(b,"Apply Saved Template",()=>{var x=library[Current()];Remember111(hero);Apply111(hero,x);close();return "Build applied.";});
   ActionButton(b,"Duplicate Template",()=>Save(Key(),library[Current()]),false);
   ActionButton(b,"Rename Template",()=>{var k=Current();var name=Key();var copy=library[k];library.Remove(k);return Save(name,copy);},false);
   Risk(b,"Delete Template",()=>{library.Remove(Current());Store111(library);return "Deleted. Reopen Templates.";});
   ActionButton(b,"Export Build Code",()=>{code.Text=Convert.ToBase64String(JsonSerializer.SerializeToUtf8Bytes(library[Current()]));code.SelectAll();DisplayServer.ClipboardSet(code.Text);return "Copied build code.";},false);
   ActionButton(b,"Import Build Code",()=>{try{return Save(Key(),JsonSerializer.Deserialize<Build111>(Convert.FromBase64String(code.Text)));}catch(FormatException){return "Invalid code.";}catch(JsonException){return "Invalid template data."; }},false);
  }
  void Weapons111(){
   var p=Page("Weapon Mastery");Header(p,"WEAPON MASTERY");
   Note(p,$"Hands {WeaponHands.Hands(hero)} · Mastery {hero.HandMastery:0.#} · Flying slots {WeaponForms.FlyingSlots(hero)}");
   if(hero.IsBeast||!hero.Body.CanGrip)Note(p,"Native grip restrictions apply. A beast fights with its body. Stored intent does not grant weapon attacks.");
   More104(p,"Weapon intent",b=>{
    var forms=WeaponIntent.Kinds;
    var list=Pick(b,"Weapon",forms.Select(x=>WeaponIntent.Word(x)),0);
    TechniqueForm Form()=>forms[list.Selected];
    var value=Number(b,"Intent","Intent111",WeaponIntent.Of(hero,Form()),0,100,.1);
    var tier=Pick(b,"Tier",new[]{"No intent","Intent","Heart","Domain","Self as One"},WeaponIntent.TierOf(value.Value));
    var info=Add(b,Text("","94c9ba"));info.AutowrapMode=TextServer.AutowrapMode.WordSmart;
    void Update(){int n=WeaponIntent.TierOf(value.Value);tier.Selected=n;info.Text=$"{WeaponIntent.TierName(Form(),n)} · Pierce {6*n}% · Max suppression {4*n}% · Cap {WeaponIntent.Cap(hero):0}";}
    list.ItemSelected+=i=>{value.Value=WeaponIntent.Of(hero,Form());Update();};value.ValueChanged+=_=>Update();tier.ItemSelected+=i=>value.Value=i==0?0:WeaponIntent.Tiers[i-1];Update();
    var cap=Check(b,"Ignore natural intent cap",Stacks.Option111(hero,4)==1);
    var gain=Number(b,"Learning multiplier","Learn111",Stacks.Option111(hero,3,1),.1,100,.1);
    string Set(double v,bool all){
     Remember111(hero);var a=Settings111(hero);a[3]=gain.Value;a[4]=cap.ButtonPressed?1:0;hero.Hybrid111=a;
     var n=Math.Min(v,WeaponIntent.Cap(hero));foreach(var f in all?forms:new[]{Form()}){if(n==0)hero.WeaponIntents.Remove(f);else hero.WeaponIntents[f]=n;}
     value.Value=n;Update();return $"Intent set to {n:0.#}.";
    }
    ActionButton(b,"Apply Intent",()=>Set(value.Value,false));
    ActionButton(b,"Max Selected Intent",()=>Set(100,false));
    ActionButton(b,"Reset Selected Intent",()=>Set(0,false));
    Risk(b,"Max All Weapon Intents",()=>Set(100,true));
    Risk(b,"Reset All Weapon Intents",()=>Set(0,true));
   });
   More104(p,"Hands & mastery",b=>{
    var a=Settings111(hero);var mastery=Number(b,"Hand mastery","Hands111",hero.HandMastery,0,100);
    var count=Number(b,"Hands · 0 = auto","Slots111",a[0],0,6);
    var flying=Number(b,"Flying · 0 = auto","Flying111",a[5],0,6);
    var mult=Number(b,"Off-hand damage","Offhand111",a[2],.1,10,.1);
    var gain=Number(b,"Mastery gain","HandGain111",a[19],.1,100,.1);
    var full=Check(b,"Full secondary weapon efficiency",a[1]==1);
    Note(b,"Hand override skips realm limits. Flying slots require natural eligibility. Clear extra weapons before reducing capacity.");
    ActionButton(b,"Max Hand Mastery",()=>{Remember111(hero);hero.HandMastery=mastery.Value=100;return "Mastery set to 100.";});
    ActionButton(b,"Apply Weapon Hands",()=>{
     var old=Snapshot111(hero);var v=Settings111(hero);
     v[0]=count.Value;v[1]=full.ButtonPressed?1:0;v[2]=mult.Value;v[5]=flying.Value;v[19]=gain.Value;
     hero.Hybrid111=v;hero.HandMastery=mastery.Value;
     if(hero.ReadiedWeaponIds.Count>WeaponForms.MaxReadied(hero)||hero.AloftWeaponIds.Count>WeaponForms.FlyingSlots(hero)){hero.Hybrid111=old.Settings;hero.HandMastery=old.Hands;return "Clear secondary weapons first.";}
     previous111.Remove(hero);previous111.Add(hero,old);return $"{WeaponHands.Hands(hero)} usable hands.";
    });
    ActionButton(b,"Restore Natural Slots",()=>{if(hero.ReadiedWeaponIds.Count!=0)return "Clear secondary weapons first.";Remember111(hero);var v=Settings111(hero);v[0]=v[5]=v[18]=0;hero.Hybrid111=v;count.Value=flying.Value=0;return "Anatomy and natural mastery now determine hands.";});
   });
   More104(p,"Equipped & flying weapons",b=>{
    var arms=hero.Inventory.Where(x=>x.Kind==ItemKind.Weapon).ToArray();
    Note(b,"Main: "+(hero.Weapon?.Name??"None")+" · Other hands: "+string.Join(", ",WeaponForms.OtherHands(hero).Select(x=>x.Name))+" · Flying: "+string.Join(", ",WeaponForms.Flying(hero).Select(x=>x.Name)));
    if(arms.Length==0||hero.IsBeast)return;
    var pick=Search(b,"Gear111","Find a weapon…",arms,x=>x.Name+" #"+x.Id);
    Item Selected(){var x=Require(pick());if(!hero.Inventory.Contains(x)||x.Kind!=ItemKind.Weapon)throw new InvalidOperationException("Reopen weapon selection.");return x;}
    ActionButton(b,"Set Main Weapon",()=>{var x=Selected();if(hero.WeaponId==x.Id)return "Already equipped.";if(hero.ReadiedWeaponIds.Contains(x.Id))return "Unready the weapon first.";return ItemUse.Use(world,hero,x);});
    ActionButton(b,"Toggle Secondary Weapon",()=>WeaponForms.ToggleReady(hero,Selected()));
    ActionButton(b,"Toggle Flying Weapon",()=>WeaponForms.ToggleAloft(hero,Selected()));
    ActionButton(b,"Fill Available Hands",()=>{foreach(var x in arms){if(hero.ReadiedWeaponIds.Count>=WeaponForms.MaxReadied(hero))break;if(x.Id!=hero.WeaponId&&!hero.ReadiedWeaponIds.Contains(x.Id)&&WeaponForms.CannotReady(hero,x)==null)WeaponForms.ToggleReady(hero,x);}return "Eligible weapons readied.";});
    ActionButton(b,"Clear Secondary Weapons",()=>{foreach(var x in arms.Where(i=>hero.ReadiedWeaponIds.Contains(i.Id)))WeaponForms.ToggleReady(hero,x);return "Secondary weapons cleared.";});
   });
   Restore111(p);
  }
 }
}

