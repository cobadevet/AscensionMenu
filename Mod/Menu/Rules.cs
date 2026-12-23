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
 public static bool Recipe(bool result,Character c)=>result||c.ModRecipes;
 static double Factor(double n)=>n>0?Math.Clamp(n,.1,1000):1;
 public static double Travel101(double value,World w,Character c)=>value*SixValue(c,"Travel speed");
 public static double Seek101(double value,World w,Character c)=>Math.Clamp(value*SixValue(c,"Material discovery"),0,1);
 public static int Craft101(Character c,int months)=>months<=0?months:Math.Max(1,(int)Math.Ceiling(months/SixValue(c,"Crafting speed")));
 public static double Study10(double value,Character c)=>value*SixValue(c,"Art learning");
 public static double Recover10(double value,Character c)=>value*SixValue(c,"Recovery");
 public static double Quality10(double value,World w,Character c)=>value*SixValue(c,"Craft quality");
 public static double Harm106(double n,World w,Rng rng,Combatant a,Combatant b)=>Harm(n,w,a,b);
 public static double Harm(double n,World w,Combatant a,Combatant b)=>a.C.ModSlay?100000000:n*SixValue(b.C,"Damage taken")*Factor(a.C.ModDamage)*(a.C.ModCrit?2:1);
 public static double Guard(double n,World w,Combatant a)=>n*Factor(a.C.ModDefense);
 public static double Haste(double n,World w,Combatant a)=>n*Factor(a.C.ModSpeed);
 public static double Aim(double n,World w,Combatant a,Combatant b)=>b.C.ModDodge?0:a.C.ModSlay||Has(a.C,"Never miss")?1:n;
 public static int Cooldown(int n,Combatant a)=>a.C?.ModRecharge==true?0:n;
 public static double Sense(double n,Combatant a)=>a.C?.ModUnlimited==true&&a.MaxSense>0?a.MaxSense:n;
 public static double Ceiling(double n,Character c)=>c.ModNoLimit?100:n;
 public static double Survival(double n,Character c)=>c.ModSurvive||Has(c,"Sure Three as One")&&Defiance.Uniting(c,MajorRealm.WorldBearer)?1:n;
 public static bool Survived(Character c,bool survived)=>survived||c.ModSurvive;
 public static double BreakChance(double n,World w,Character c)=>c.ModNoNeck||Has(c,"Sure Three as One")&&Defiance.Uniting(c,MajorRealm.WorldBearer)?1:w.PlayerId!=null&&!w.IsPlayer(c)?Math.Clamp(n*SixValue(w.Player,"NPC breakthrough"),0,1):Math.Clamp(n*SixValue(c,"Breakthrough chance"),0,1);
 public static void ClearNeck(World w,Character c,CultivationState state){if(c.ModNoNeck){state.StageNeck=0;state.StageAsk=null;}}
 public static bool Quiet(Character c)=>c.ModQuiet;
 public static bool Victory(CombatSession session){
  if(session.Over)return false;
  var winner=session.Fighters.FirstOrDefault(x=>x.C.ModWin||Has(x.C,"Win simulated battles")&&Sim107(session));
  if(winner==null)return false;
  foreach(var f in session.Fighters)if(f.Side!=winner.Side)f.Surrendered=true;
  return true;
 }
 public static void Calendar(World w,GameDate next){MonthFive(w,next);MonthSeven(w,next);Month9(w,next);
  if(next.TotalMonths-w.Date.TotalMonths!=1||w.PlayerId==null||w.Player?.ModFreezeAge!=true)return;
  foreach(var c in w.Living)if(!w.IsPlayer(c))c.BirthDate=c.BirthDate.AddMonths(1);
 }
}
