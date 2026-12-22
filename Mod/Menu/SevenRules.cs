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
 static Character P7(World w)=>w?.PlayerId!=null?w.Player:null;
 public static bool PauseStep(World w,string key)=>Has(P7(w),"Pause World Events")||key=="Month.Characters"&&Has(P7(w),"Freeze Character Ticks");
 public static bool ProtectNpc(World w,Character c)=>w.PlayerId!=null&&!w.IsPlayer(c)&&(Has(P7(w),"Prevent NPC Death")||Editor.FavoriteShield102(w,c));
 public static bool ProtectHouse(World w,Faction f)=>Has(P7(w),"No Sect Destruction")||f?.Id==P7(w)?.FactionId&&Has(P7(w),"Protect My Sect");
 public static bool QuietSky(World w)=>Has(P7(w),"Block Heavenly Calamities");
 public static bool NoWars(World w)=>Has(P7(w),"No New Sect Wars");
 public static List<MartialStance> StancesSeven(List<MartialStance> current,Character c)=>Has(c,"All Martial Stances")?MartialStances.All.ToList():current;
 public static int JealousSeven(int n,Character c)=>Has(c,"No Heavenly Jealousy")?0:n;
 public static int PeakLimit(int n,Faction f)=>f?.ModPeaks==true?9999:n;
 public static double FertilitySeven(double n,World w,Character a,Character b){
  var p=P7(w);if(p==null||a==p||b==p)return n;
  if(p.Deeds.TryGetValue("menu_population",out var max)&&max>0&&w.Living.Take(max).Count()>=max)return 0;
  return Math.Clamp(n*SixValue(p,"NPC birth rate"),0,1);
 }
 public static void CultivateSeven(World w,Character c){
  if(!Has(c,"Auto Breakthrough")||!c.Alive||w.PendingEvent!=null||!c.ActiveState.ReadyToAscend)return;
  if(c.ActiveState.Realm<MajorRealm.DeityTransformation)CultivationSystem.AttemptBreakthrough(w,c);
 }
 public static BloodPart PartSeven(BloodPart part,Character c)=>Has(c,"Custom Beast Part")&&c.Deeds.TryGetValue("menu_part",out var n)?(BloodPart)n:part;
 public static bool ShiftSeven(bool flag,Combatant f)=>flag||Has(f.C,"Permanent Beast Form")&&BeastShifting.KindOf(f.C)!=null;
 public static double ArmorSeven(Body b,string id,double n){
  if(!b.ModBones&&!b.ModOrgans)return n;var k=b.Find(id)?.Def.Kind;
  return (b.ModBones&&k==BodyPartKind.Bone)||(b.ModOrgans&&k==BodyPartKind.Organ)?0:n;
 }
 public static void MonthSeven(World w,GameDate next){
  if(next.TotalMonths!=w.Date.TotalMonths+1||P7(w) is not Character c||c.ModFive==null)return;
  if(Has(c,"Infinite Immortal Qi"))foreach(var x in c.AllPaths)x.State.ImmortalQi=1;
  if(Has(c,"Infinite Ghost Qi")&&c.IsGhost)c.ActiveState.Qi=c.ActiveState.QiRequired;
  if(Has(c,"No Heavenly Jealousy"))c.Jealousy=c.JealousyStirred=0;
  if(Has(c,"No Deal Penalties")){c.HeavensScorned=false;c.ScornedUntilYear=0;if(c.HeavenDeal!=null)c.HeavenDeal.Kept=true;}
  if(Has(c,"Clean Cultivation")){c.Turbidity=0;c.DaoHeart=100;c.Deeds.Remove("refine_seal");foreach(var x in c.AllPaths){x.State.StageNeck=0;x.State.UnsettledQi=0;}}
 }
}
