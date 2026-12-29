using System.Runtime.CompilerServices;
using Cultivation.Sim;
using Cultivation.Sim.Characters;
using Cultivation.Sim.Combat;
using Cultivation.Sim.Cultivation;
namespace AscensionMenu;

// The normal identity stays in Character. Only supplemental gifts live here.
public static partial class Stacks {
 public static double Infinite(double value,Combatant fighter)=>(fighter.C?.AscensionQi==true||fighter.C?.ModUnlimited==true)&&fighter.MaxQi>0?fighter.MaxQi:value;
 public static double Multiply(double value,Cultivation.Sim.Worlds.World w,Character c,CultivationPath path)=>value*(c.AscensionRate>0?Math.Clamp(c.AscensionRate,0.1,1000):1)*(c.FoundedLine!=null&&c.Bloodline==c.FoundedLine.Name?SixValue(c,"Line growth"):1);
 public static Cultivation.Sim.Bodies.Body.Wound NoDamage(Cultivation.Sim.Bodies.Body b,string part)=>new(b.Find(part)??b.Parts[0],0,false,false);
 public static List<string> NoSpiritualDamage()=>new();
 sealed class Cache {
  public string[] BodyIds,LineIds;
  public string PrimaryBody,PrimaryLine;
  public PhysiqueDef[] Bodies;
  public BloodlineDef[] Lines;
  public PhysiqueDef Source,Combined;
  public int Mask;
 }
 static readonly ConditionalWeakTable<Character,Cache> cache=new();
 static readonly Dictionary<string,BloodlineDef> known=Bloodlines.Every.ToDictionary(x=>x.Species);
 static readonly Dictionary<string,PhysiqueDef> bodies=GameData.Physiques.ToDictionary(x=>x.Id);
 static Cache Read(Character c){
  var v=cache.GetOrCreateValue(c);
  if(v.Bodies==null||v.BodyIds!=c.AscensionBodies||v.PrimaryBody!=c.PhysiqueId){
   v.PrimaryBody=c.PhysiqueId;v.BodyIds=c.AscensionBodies;
   v.Bodies=(v.BodyIds??[]).Distinct().Where(id=>id!=v.PrimaryBody&&id!=null&&bodies.ContainsKey(id)).Select(id=>bodies[id]).ToArray();
   v.Combined=null;
  }
  if(v.Lines==null||v.LineIds!=c.AscensionLines||v.PrimaryLine!=c.Bloodline){
   v.PrimaryLine=c.Bloodline;v.LineIds=c.AscensionLines;
   v.Lines=(v.LineIds??[]).Distinct().Where(id=>id!=v.PrimaryLine&&id!=null&&known.ContainsKey(id)).Select(id=>known[id]).ToArray();
  }
  return v;
 }
 static BloodlineDef[] Lines(Character c)=>c.AscensionLines==null?Array.Empty<BloodlineDef>():Read(c).Lines;
 internal static int[] Stats(PhysiqueDef p)=>[p.Strength,p.Agility,p.Constitution,p.Spirit,p.Comprehension,p.Luck,p.Charm];
 public static void Apply(Character c,CharacterBuild b,string[] extraBodies,string[] extraLines){
  c.AscensionBodies=extraBodies.Length>0?extraBodies:null;
  c.AscensionLines=extraLines.Length>0?extraLines:null;
  if(c.AscensionBodies==null&&c.AscensionLines==null)return;
  // Multi builds use the entered numbers as the base, before all gifts.
  if(c.DormantPhysiqueId!=null&&extraBodies.Contains(c.DormantPhysiqueId))c.DormantPhysiqueId=null;
  var primary=Stats(c.BornPhysique);
  for(int i=0;i<7;i++){
   var key=Attributes.Names[i];
   typeof(Attributes).GetProperty(key).SetValue(c.Attributes,Math.Max(1,b.Attributes[key]+primary[i]+c.BloodlineApplied.GetValueOrDefault(key)));
  }
  Recompute(c);
 }
 public static void Recompute(Character c){
  if(c.AscensionBodies==null&&c.AscensionLines==null)return;
  var a=new int[7];
  foreach(var p in Read(c).Bodies){
   var values=Stats(p);
   for(int i=0;i<7;i++)a[i]+=Math.Max(0,values[i]);
  }
  double scale=LineScale111(c);
  foreach(var line in Lines(c))for(int i=0;i<7;i++)a[i]+=(int)Math.Round(line.Attributes.GetValueOrDefault(Attributes.Names[i])*scale);
  c.Attributes.AscensionBonus=a;
 }
 public static PhysiqueDef Body(PhysiqueDef p,Character c){
  if(c.AscensionBodies==null)return p;
  var v=Read(c);if(v.Bodies.Length==0)return p;
  int mask=0;foreach(var affinity in c.Root.Affinities)mask|=1<<(int)affinity.Element;
  if(v.Combined!=null&&v.Source==p&&v.Mask==mask)return v.Combined;
  var combined=new PhysiqueDef{Id=p.Id,Name=p.Name+" (+"+v.Bodies.Length+")",Description=p.Description,Rarity=p.Rarity,Weight=p.Weight,
   Strength=p.Strength,Agility=p.Agility,Constitution=p.Constitution,Spirit=p.Spirit,Comprehension=p.Comprehension,Luck=p.Luck,Charm=p.Charm,
   CultivationMultiplier=p.CultivationMultiplier,LifespanYears=p.LifespanYears,BreakthroughBonus=p.BreakthroughBonus,
   TribulationBonus=p.TribulationBonus,TribulationFeast=p.TribulationFeast,Requires=new(p.Requires),Affinity=p.Affinity,ClosedPaths=new(p.ClosedPaths)};
  var tags=new HashSet<string>(p.Tags);
  double primarySynergy=p.Affinity is Element e&&c.Root.Has(e)?1.25:1;
  foreach(var x in v.Bodies){
   tags.UnionWith(x.Tags.Where(Positive));
   combined.Strength+=Math.Max(0,x.Strength);combined.Agility+=Math.Max(0,x.Agility);
   combined.Constitution+=Math.Max(0,x.Constitution);combined.Spirit+=Math.Max(0,x.Spirit);
   combined.Comprehension+=Math.Max(0,x.Comprehension);combined.Luck+=Math.Max(0,x.Luck);combined.Charm+=Math.Max(0,x.Charm);
   double affinity=x.Affinity is Element el&&c.Root.Has(el)?1.25:1;
   combined.CultivationMultiplier+=Math.Max(0,x.CultivationMultiplier*affinity-1)/primarySynergy;
   combined.LifespanYears+=Math.Max(0,x.LifespanYears);combined.BreakthroughBonus+=Math.Max(0,x.BreakthroughBonus);
   combined.TribulationBonus+=Math.Max(0,x.TribulationBonus);combined.TribulationFeast+=Math.Max(0,x.TribulationFeast);
  }
  combined.Tags=tags.ToList();v.Mask=mask;v.Source=p;v.Combined=combined;return combined;
 }
 public static bool Positive(string tag)=>tag is not ("slow_healing" or "frail_soul" or "porous" or "heaven_jealous" or "upkeep_demonic" or "upkeep_righteous" or "lapsed");
 public static double CombatArt(Character c,Element element){
  double result=Bloodlines.ArtPower(c,element);
  if(c.AscensionBodies==null)return result;
  var state=Read(c);
  var p=c.Physique;
  int matching=state.Bodies.Count(x=>x.Affinity==element&&x.Tags.Contains("elemental_arts"));
  // CombatSystem still applies the native single affinity factor after this call.
  if(p.Affinity==element&&p.Tags.Contains("elemental_arts")){
   if(state.Source?.Tags.Contains("elemental_arts")==true)matching++;
   return result*(1+0.15*matching)/1.15;
  }
  return result*(1+0.15*matching);
 }
 public static PhysiqueDef RetributionBody(Character c)=>c.AscensionBodies==null?c.BornPhysique:c.Physique;
 public static double Healing(double result,Character c){result*=Option111(c,16,1);
  if(c.AscensionLines!=null){double scale=LineScale111(c);foreach(var d in Lines(c))result+=Math.Max(0,d.Healing-1)*scale;}return result;
 }
 public static double Travel(double result,Character c){if(Option111(c,15)==1&&!MadePeoples.Has(c,"wings"))result*=1.3;
  if(c.AscensionLines!=null){double scale=LineScale111(c);foreach(var d in Lines(c))result+=Math.Max(0,d.Travel-1)*scale;}return result;
 }
 public static int Lifespan(int result,Character c){result+=(int)Option111(c,17);
  if(c.AscensionLines!=null&&c.BeastOrigin==null){double scale=LineScale111(c);foreach(var d in Lines(c))result+=(int)(d.Lifespan*scale);}return result;
 }
 public static double ArtPower(double result,Character c,Element element){
  if(c.AscensionLines!=null)foreach(var d in Lines(c))if(d.ArtElement is Element e&&FiveElements.Base(e)==FiveElements.Base(element))result+=d.ArtPower*LineScale111(c);
  return result;
 }
 public static double DaoInsight(double result,Character c,DaoPath path){
  if(c.AscensionLines!=null)foreach(var d in Lines(c))if(d.Dao==path)result+=d.DaoInsight*LineScale111(c);
  return result;
 }
 public static bool ResistsVenom(bool result,Character c)=>result||c.AscensionLines!=null&&c.BloodlinePurity>=30&&Lines(c).Any(x=>x.Species=="Frost Spider");
 static bool Matches(BloodlineDef d,Element attack){
  var e=d.ArtElement??Beasts.Kinds.FirstOrDefault(k=>k.Name==d.Species)?.Element;
  return e.HasValue&&e!=Element.Neutral&&FiveElements.Base(e.Value)==FiveElements.Base(attack);
 }
 public static double Ward(double result,Character c,Element attack){
  if(c.AscensionLines!=null&&c.BloodlinePurity>=30)foreach(var d in Lines(c))if(Matches(d,attack))result*=0.85;
  return result;
 }
 public static void AtStart(CombatSession session){
  foreach(var f in session.Fighters){
   var c=f.C;if(c.AscensionLines==null||c.BloodlinePurity<60||BloodAwakening.Wakes(c))continue;
   foreach(var enemy in session.Fighters)if(enemy.Side!=f.Side&&enemy.CowedRounds<=0&&enemy.C.IsBeast&&enemy.C.Realm<c.Realm&&Lines(c).Any(d=>Matches(d,Beasts.ElementOf(enemy.C))))enemy.CowedRounds=1;
  }
 }
 public static string Describe(string result,Character c)=>c.AscensionLines==null?result:result+" + "+string.Join(", ",Lines(c).Select(x=>x.Name));
}



