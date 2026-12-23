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
 public static bool Has(Character c,string key)=>c?.ModFive?.Contains(key)==true;
 public static int AvatarMax(int n,Character c)=>Has(c,"Unlimited Avatars")?9999:n;
 public static MajorRealm Projection(MajorRealm n,Character c)=>c.ModProjection>0?(MajorRealm)(int)(c.ModProjection-1):n;
 public static double Share(double n,Character c)=>c.ModShare>0?(c.ModShare-1)/100:n;
 public static int SpaceFive(int n,World w,Abode a)=>Has(w.Find(a.OwnerId),"Unlimited Rooms")?999:n;
 public static int BudgetFive(int n,World w,Character c)=>Has(c,"Unlimited Reincarnation Points")?999999:n;
 public static double BreedFive(double n,Character c)=>Has(c,"Guaranteed Breeding & Rearing")?1:n;
 public static double PotFive(double n,Character c)=>Has(c,"Guaranteed Refinement")?1:n;
 public static GuRearing.GuKind FedKind(Item i,World w){
  if(Has(w.Player,"Infinite Gu Food")&&w.Player.Inventory.Contains(i)){i.Integrity=100;return null;}return GuRearing.KindOf(i);
 }
 public static GuHarmony HarmonyFive(IReadOnlyList<Item> items,Character c)=>Has(c,"Max Harmony")?GuHarmony.Same:GuRearing.PotHarmony(items);
 public static double PotUnits(double n,Character c)=>PotFive(n,c);
 public static double BaseDefense(double n,World w,Abode a)=>Has(w.Find(a.OwnerId),"Max Formation Defense")?Math.Max(1000,n):n;
 public static Character BeastChoice(World w,Character c,IReadOnlyCollection<int> carried){
  var key=c.ModFive?.FirstOrDefault(x=>x.StartsWith("Beast life / "));
  if(key==null)return null;var k=Beasts.Kinds.FirstOrDefault(x=>"Beast life / "+x.Name==key);
  if(k==null)return null;var (b,t)=BeastPlay.Create(w.Rng,w.Date,k);
  return Reincarnation.ReincarnateBeast(w,c,b,t,false,carried);
 }
 public static int YieldFive(int n,World w,Character c){
  var tag=c.ModFive?.FirstOrDefault(x=>x.StartsWith("Gather x"));return tag!=null&&int.TryParse(tag.Substring(8),out var k)?n*Math.Clamp(k,1,100):n;
 }
 public static double ExtraGu(Character c,string place){
  if(!Has(c,"Unlimited Gu Capacity"))return 0;
  return c.Inventory.Where(x=>x.Kind==ItemKind.Gu&&x.Integrity>0&&x.ModLodge==place).Sum(i=>(.04+.08*i.Quality)*Math.Pow(3,Math.Min(0,i.Grade-Realms.GradeOf(c.Realm))*.65));
 }
 public static double GuAttack(double n,Character c,bool physical)=>n+ExtraGu(c,physical?"heart":"meridians");
 public static double GuSense(double n,Character c)=>n+2*ExtraGu(c,"sea");
 static readonly MethodInfo natal=typeof(CombatSession).GetMethod("NatalAbility",BindingFlags.Instance|BindingFlags.NonPublic);
 public static void InvokeTreasures(CombatSession s,Combatant a,Combatant target){
  var c=a.C;var main=c.NatalItemId;bool chain=Has(c,"Multiple Natal Treasures")&&NatalTreasures.Ready(c)&&a.NatalCooldown==0&&a.Qi>=a.MaxQi*.15;
  natal.Invoke(s,new object[]{a,target});
  if(!chain)return;
  var cost=a.Qi;var cd=a.NatalCooldown;
  try{
   foreach(var item in c.Equipped.Where(x=>x.Id!=main&&x.NatalBond>=30).ToArray()){
    if(!target.C.Alive)break;
    c.NatalItemId=item.Id;a.NatalCooldown=0;a.Qi=a.MaxQi;
    natal.Invoke(s,new object[]{a,target});
   }
  }finally{c.NatalItemId=main;a.NatalCooldown=cd;a.Qi=cost;}
 }
 public static double GuardFive(double n,Item i)=>i.ModGuard>0?(i.ModGuard-1)/100:n;
 public static double UpkeepFive(double n,World w,Character c)=>Has(c,"No Maintenance")?0:n;
 public static double ControlFive(double n,World w,Character c)=>Has(c,"Unlimited Control Capacity")?999999:n;
 public static Character Reborn(Character n,World w,Character c){
  if(n==null||n==c||c.ModFive==null)return n;
  if(Has(c,"Keep Roots & Traits")&&!n.IsBeast){n.Root=JsonSerializer.Deserialize<SpiritualRoot>(JsonSerializer.Serialize(c.Root));n.Traits=c.Traits.ToList();n.BattleTalent=c.BattleTalent;}
  if(Has(c,"Keep All Techniques"))foreach(var t in c.Techniques)if(n.Knows(t.TechniqueId)==null)n.Techniques.Add(JsonSerializer.Deserialize<KnownTechnique>(JsonSerializer.Serialize(t)));
  if(Has(c,"Keep Memories")){foreach(var x in c.Dao)n.Dao[x.Key]=Math.Max(x.Value,n.Dao.GetValueOrDefault(x.Key));n.KnownDesigns.UnionWith(c.KnownDesigns);n.KnownRecipes.UnionWith(c.KnownRecipes);n.DiscoveredInheritances.UnionWith(c.DiscoveredInheritances);n.DiscoveredStashes.UnionWith(c.DiscoveredStashes);n.MemoriesRecovered=Math.Max(c.MemoriesRecovered,n.MemoriesRecovered);}
  if(Has(c,"Keep Bloodlines & Physiques")&&!n.IsBeast){
   n.PhysiqueId=c.PhysiqueId;n.Bloodline=c.Bloodline;n.BloodlinePurity=c.BloodlinePurity;n.AscensionBodies=c.AscensionBodies?.ToArray();n.AscensionLines=c.AscensionLines?.ToArray();Stacks.Recompute(n);
  }
  return n;
 }
 public static string ProtectAvatar(World w,Character c,int id,string cause)=>Has(c,"Avatar Immortality")?"Your avatar survives.":null;
 public static void MonthFive(World w,GameDate next){
  if(next.TotalMonths-w.Date.TotalMonths!=1||w.PlayerId==null||w.Player is not Character c)return;
  if(Has(c,"Protect Natal Treasure"))foreach(var i in c.Inventory.Where(x=>x.NatalBond>0))i.Integrity=100;
  if(Has(c,"Instant Herb Growth"))foreach(var h in w.HerbPlots.Where(x=>x.OwnerId==c.Id)){h.Growth=Math.Max(10000,h.Growth);h.Health=100;}
  if(c.ModProduction>1)foreach(var a in w.Abodes.Values.Where(x=>x.OwnerId==c.Id))foreach(var h in w.HerbPlots.Where(x=>x.LocationId==a.LocationId&&x.OwnerId==c.Id))h.Growth+=c.ModProduction-1;
  if(Has(c,"No Maintenance"))foreach(var i in c.Inventory.Where(x=>x.Kind==ItemKind.Puppet)){i.Integrity=100;foreach(var p in PuppetBodies.Own(i))p.Wear=0;}
 }
}
public sealed partial class Editor{
 public static bool AutoFive(object screen,Minigame g,Action<Minigame> done){
  var c=(Character)screen.GetType().GetProperty("Player").GetValue(screen);
  Stacks.Register107(g,c);var key=g.GetType().Name.Replace("Game","");if(!Stacks.Has(c,"Auto Complete Minigames")&&!Stacks.Has(c,"Auto "+key))return false;
  if(g.Finished)return false;
  try{
   if(g is FishingGame fish&&fish.Catches is List<(CatchKind Kind,double Quality)> catches){
    int casts=(int)typeof(FishingGame).GetField("casts",Flags).GetValue(fish);
    while(catches.Count<casts)catches.Add((CatchKind.Fish,1d));
   }
   if(g is HexagramGame hex)typeof(HexagramGame).GetField("clarity",Flags).SetValue(hex,1d);
   g.Settle(1,"Perfect result");
   MinigameMastery.Record(c,g);
  }catch(Exception e){GD.PrintErr(e.Message);return false;}
  Callable.From(()=>{if(GodotObject.IsInstanceValid((Control)screen)&&((Control)screen).IsInsideTree())done(g);}).CallDeferred();return true;
 }
}





