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
  void Fight107(Node p){
   Note(p,"Press Insert during an active battle for health, recovery and victory controls.");
   Switch(p,"Never miss","Use full accuracy on standard hit checks. Deflections can still apply.");
   Switch(p,"Guaranteed escape","Flee successfully when you can act and are not resonating.");
   Switch(p,"Prevent enemy escape","Keep living opponents in combat when they try to flee.");
   Switch(p,"Battle epiphany","Activate the combat bonus after the first round outside sparring.");
   Switch(p,"Full robbery loot","Use the full loot rules when robbing a defeated foe.");
   Switch(p,"Win simulated battles","Make opponents concede when the player's fight is resolved without a battle overlay.");
   Switch(p,"Refresh quick actions","Clear soul and natal cooldowns and restore quick actions between turns.");
   Mult107(p,"Stone spoils","Multiply spirit stones received through combat loot.");
  }
  void Mini107(Node p){
   string[] modes={"Normal","Assisted","Perfect result","Auto complete"};
   int Current()=>Stacks.Has(hero,"Auto Complete Minigames")?3:Stacks.Has(hero,"Perfect results")?2:Stacks.Has(hero,"Assisted results")?1:0;
   var pick=Pick(p,"Result mode",modes,Current());pick.Name="Result107";
   Note(p,"Assisted raises low scores to 70%. Perfect sets success and full score after manual play. Auto skips play. Individual skips below still take priority.");
   Run107(p,"Apply result mode","Choose how manual challenges finish. Special rewards may depend on moves as well as score.",()=>{
    var list=(hero.ModFive??[]).Except(new[]{"Auto Complete Minigames","Assisted results","Perfect results"}).ToList();
    if(pick.Selected>0)list.Add(new[]{"","Assisted results","Perfect results","Auto Complete Minigames"}[pick.Selected]);
    hero.ModFive=list.ToArray();return modes[pick.Selected]+" selected.";});
  }
  void Check107(Node p){
   string Report(){
    var assemblies=AppDomain.CurrentDomain.GetAssemblies().Select(x=>x.GetName().Name).ToArray();
    var rows=new[]{("Breakthrough",typeof(CultivationSystem),"Advance"),("Battle resolution",typeof(CombatSession),"CheckEnd"),("Bloodlines",typeof(Bloodlines),"Recompute"),("Rare events",typeof(EventCatalog),"MaybeTrigger")};
    return "Ascension Menu 1.0.8 · target 0.14.13\n"+string.Join("\n",rows.Select(x=>x.Item1+" · "+(x.Item2.GetMethods(BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Instance|BindingFlags.Static).Any(m=>m.Name==x.Item3)?"present":"unavailable")))+
     "\nMeridian · "+(assemblies.Any(n=>n?.Contains("Meridian")==true)?"loaded":"not detected")+
     "\nHeaven Defier · "+(assemblies.Any(n=>n?.Contains("HeavenDefier",StringComparison.OrdinalIgnoreCase)==true)?"disable to prevent combat conflicts":"not detected");
   }
   Note(p,Report());
   var only=Check(p,"Show available sections only",config.Available107);only.TooltipText="Hide advanced sections that require a faction, inner world or living human body.";
   only.Toggled+=v=>{config.Available107=v;if(!OS.GetCmdlineUserArgs().Contains("--modtest"))Store();};
   Run107(p,"Export compatibility report","Save local feature checks without usernames, save data or file paths.",()=>{Atomic101(System.IO.Path.Combine(Storage,"compatibility107.txt"),Report());return "Compatibility report exported.";});
  }
 }
 static bool BattlePanel107(Control active){
  if(active.GetType().Name!="CombatOverlay")return false;
  if(active.GetNodeOrNull<Control>("Battle107") is {} old){old.QueueFree();return true;}
  if(active.GetType().GetField("session",Flags)?.GetValue(active) is not CombatSession s||s.Over)return false;
  var me=s.Fighters.FirstOrDefault(x=>s.World.IsPlayer(x.C));if(me==null)return false;
  var panel=Add(active,new PanelContainer{Name="Battle107",ZIndex=90,Position=new Vector2(24,44)});
  panel.AddThemeStyleboxOverride("panel",new StyleBoxFlat{BgColor=new Color("191c24"),BorderColor=new Color("bb9155"),BorderWidthTop=2,ContentMarginLeft=14,ContentMarginRight=14,ContentMarginTop=10,ContentMarginBottom=10});
  var col=Add(panel,new VBoxContainer());var row=Row(col);Grow(Add(row,Text("ASCENSION   /   COMBAT","ffda89")));Add(row,Btn("Close",()=>panel.QueueFree()));
  foreach(var f in s.Fighters.Where(x=>!x.Out).Take(8))Add(col,Text($"{f.C.FullName}   {f.C.Body.OverallHealth:0}%   Qi {f.Qi:0}/{f.MaxQi:0}"));
  void Act(string title,string hint,Action op){Add(col,Btn(title,()=>{
   if(s.Over||SaveSystem.WritingOut||active.GetType().GetField("session",Flags)?.GetValue(active)!=s){panel.QueueFree();return;}
   panel.QueueFree();op();active.GetType().GetMethod("Render",Flags,null,Type.EmptyTypes,null)?.Invoke(active,null);
  })).TooltipText=hint;}
  Act("Restore combat health","Heal injuries and refill blood.",()=>{me.C.Body.Heal(10000);me.C.Body.Blood=100;me.C.Body.Bleeding=0;});
  Act("Refill Qi & Sense","Refill both combat resources for this fight.",()=>{me.Qi=me.MaxQi;me.Sense=me.MaxSense;});
  Act("Clear bindings","Clear stun, root and seals.",()=>{me.Clear(StateKind.Stun);me.Clear(StateKind.Root);me.Clear(StateKind.Sealed);});
  Act("Win current battle","Force active opponents to concede. Resolve the outcome in the game.",()=>{foreach(var f in s.Fighters)if(f.Side!=me.Side&&!f.Out)f.Surrendered=true;typeof(CombatSession).GetMethod("CheckEnd",Flags)?.Invoke(s,null);});
  return true;
 }
 sealed partial class Manager {
 }
}
public static partial class Stacks {
 public static WeakReference<Control> Game107;
 public static bool Sim107(CombatSession s){
  if(s.Round>0||Game107==null||!Game107.TryGetTarget(out var screen)||!GodotObject.IsInstanceValid(screen))return false;
  var overlay=screen.GetType().GetField("overlay",BindingFlags.Instance|BindingFlags.NonPublic|BindingFlags.Public)?.GetValue(screen);
  return overlay?.GetType().Name!="CombatOverlay";
 }
 public static void BlockFlight107(CombatSession s){
  if(s.World.PlayerId==null||!Has(s.World.Player,"Prevent enemy escape"))return;
  var me=s.Fighters.FirstOrDefault(x=>s.World.IsPlayer(x.C));if(me==null)return;
  foreach(var f in s.Fighters)if(f.Side!=me.Side&&f.Fled&&!f.Down&&!f.FromVessel&&!f.Summoned.HasValue)f.Fled=false;
 }
 public static bool Escape107(CombatSession s,Combatant f,CombatAction a){
  if(a?.Type!=CombatActionType.Flee||f.Resonating||!Has(f.C,"Guaranteed escape"))return false;
  f.Fled=true;return true;
 }
 public static void Ready107(CombatSession s,Combatant f){if(Has(f.C,"Refresh quick actions")){f.SoulCooldown=0;f.NatalCooldown=0;f.QuickUsed=false;}}
 public static void Epiphany107(World w,CombatSession s,Combatant c){
  if(!s.Spar&&!c.Out&&!c.EpiphanyDone&&Has(c.C,"Battle epiphany")){c.EpiphanyDone=true;c.EpiphanyRounds=BattleEpiphany.Rounds;}
 }
 [ThreadStatic] static long before107;
 public static bool Take107(Character winner,Character loser,bool all){before107=loser.SpiritStones;return all||Has(winner,"Full robbery loot");}
 public static string Loot107(string text,World w,Character winner,Character loser){
  var delta=Math.Max(0,before107-loser.SpiritStones);double rate=SixValue(winner,"Stone spoils");
  if(delta>0&&rate>1){long extra=(long)Math.Min(1000000000,delta*(rate-1));winner.SpiritStones+=extra;text+=" Bonus stones +"+extra+".";}return text;
 }
 static readonly System.Runtime.CompilerServices.ConditionalWeakTable<Minigame,Character> Games107=new();
 public static void Register107(Minigame g,Character c){
  if(c!=null&&(Has(c,"Perfect results")||Has(c,"Assisted results")||Has(c,"Perfect tempering")||Has(c,"Safe tempering")))Games107.AddOrUpdate(g,c);
 }
 public static double Score107(Minigame g,double score){
  if(!Games107.TryGetValue(g,out var c))return score;
  if(g is MoveTemperingGame&&(Has(c,"Safe tempering")||Has(c,"Perfect tempering")))typeof(MoveTemperingGame).GetField("backlash",BindingFlags.NonPublic|BindingFlags.Instance)?.SetValue(g,0d);
  return Has(c,"Perfect results")||g is MoveTemperingGame&&Has(c,"Perfect tempering")?1:Has(c,"Assisted results")?Math.Max(.7,score):score;
 }
 public static bool Success107(Minigame g,bool ok)=>ok||Games107.TryGetValue(g,out var c)&&(Has(c,"Perfect results")||g is MoveTemperingGame&&Has(c,"Perfect tempering"));
 public static bool Trial107(bool ok,World w,Character c)=>ok||Has(c,"Open promotion trials");
 public static bool FreeArt107(Character c)=>Has(c,"No forbidden costs");
 public static bool Karma107(Character c,double amount,string why)=>amount<0&&why?.StartsWith("You give form to a demonic")==true&&Has(c,"No demonic toll");
 public static bool Infamy107(Character c,int amount,string why)=>amount>0&&why?.Contains("demonic",StringComparison.OrdinalIgnoreCase)==true&&Has(c,"No demonic toll");
 public static ArtAssessment Assess107(ArtAssessment a,World w,Character c)=>a.Possible&&Has(c,"Sure art creation")?a with{SuccessChance=1}:a;
}
