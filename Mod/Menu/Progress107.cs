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
  void Mult107(Node p,string key,string help,int max=100){
   var b=Field107(p,key+" ×","X107"+key.Replace(" ",""),Stacks.SixValue(hero,key),.1,max,help,.1);
   Run107(p,"Apply "+key,help+" One restores normal behavior.",()=>{Stacks.Rate107(hero,key,b.Value);return key+" ×"+b.Value;});
  }
  void Progress107(Node p){
   Note(p,Enlightenment.Holds(hero)?"Holding enlightenment · "+Enlightenment.FadesOn(hero):"No unused enlightenment.");
   Run107(p,"Grant enlightenment","Receive a new inspiration if you have none to spend.",()=>{Enlightenment.Grant(world,hero,"Meditation");return Enlightenment.Holds(hero)?"Enlightenment ready.":"Unavailable.";});
   Switch(p,"Keep enlightenment","Refresh the expiry of unspent inspiration monthly. Spending it still consumes it.");
   Mult107(p,"Enlightenment chance","Multiply the chance of gaining inspiration each month.");
   string Fill(bool one){
    var s=hero.ActiveState;
    for(int i=0;i<50;i++){s.Qi=Math.Max(s.Qi,s.QiRequired);if(s.IsFinalStage)break;int before=s.Stage;CultivationSystem.ClimbStages(world,hero);if(one||s.Stage==before)break;}
    return s.Title;
   }
   var row=Row(p);
   Run107(row,"Next stage","Fill Qi and attempt one minor stage.",()=>Fill(true));
   Run107(row,"Fill bottleneck","Fill the current realm without crossing into the next.",()=>Fill(false));
   string Advance(){
    if(world.PendingEvent!=null)return "Finish the current event first.";
    Fill(false);var s=hero.ActiveState;if(!s.AtBottleneck)return "Cannot advance at this stage.";
    var why=UpperRealm.CannotBreakThrough(world,hero,s.Realm+1)??Edition.Blocks(s.Realm+1);
    if(why!=null)return why;
    var method=typeof(CultivationSystem).GetMethod("Advance",BindingFlags.Static|BindingFlags.NonPublic,null,[typeof(World),typeof(Character),typeof(double),typeof(double?)],null);
    if(method==null)return "Advance is unavailable on this build.";
    return ((BreakthroughResult)method.Invoke(null,[world,hero,1d,null])).Message;
   }
   Risk(p,"Advance without trial",Advance);p.GetChild<Button>(-1).TooltipText="Fill this realm and use the successful breakthrough path. World restrictions apply.";
   More104(p,"Three Bodies & advanced roads",b=>{
    Note(b,Defiance.GateText(hero));
    void Unlock(){foreach(var path in new[]{CultivationPath.Qi,CultivationPath.Body,CultivationPath.Soul})if(!hero.Walks(path)&&Paths.CannotBegin(hero,path,world)==null)Paths.Begin(hero,path,world);}
    Run107(b,"Open eligible paths","Start every missing Qi, Body or Soul path your constitution permits.",()=>{Unlock();return "Eligible paths opened.";});
    Run107(b,"Fill active paths","Fill all active paths to their current realm bottleneck.",()=>{
     var old=hero.FocusPath;try{foreach(var (path,_) in hero.AllPaths.ToArray()){hero.FocusPath=path;Fill(false);}}finally{hero.FocusPath=old;}return "Paths filled.";});
    Risk(b,"Prepare Three Bodies",()=>{
     if(!hero.InUpperRealm||hero.IsUnited||hero.Faithful||Realms.PastGolden(hero.Realm)||world.PendingEvent!=null)return "Requires the upper world before choosing a road and no pending event.";
     Unlock();foreach(var (path,state) in hero.AllPaths.Where(x=>Defiance.IsTreasure(x.Path))){
      if(Realms.PastGolden(state.Realm))continue;state.Realm=MajorRealm.GoldenImmortal;state.Stage=state.Info.Stages;state.Qi=state.QiRequired;state.Foundation=Math.Max(state.Foundation,80);}
     Defiance.Refresh(hero);return Defiance.GateText(hero);});
    b.GetChild<Button>(-1).TooltipText="Raise open treasure paths to peak Golden Immortal. Does not ascend or start a trial.";
    var road=Pick(b,"Road",new[]{"Defiance","Faith"},0);
    Run107(b,"Choose advanced road","Choose one road at Golden Immortal. Does not merge incompatible paths.",()=>{
     if(hero.Realm!=MajorRealm.GoldenImmortal||hero.IsUnited||hero.Faithful)return "Requires Golden Immortal before the fork.";
     Faith.ChooseRoad(world,hero,road.Selected==0?Road.Defiance:Road.Faith);return hero.Road.ToString();});
    Switch(b,"Sure Three as One","Pass breakthrough and survival rolls when uniting the three paths.");
    Risk(b,"Unite Three Bodies",()=>{
     if(hero.Faithful||hero.IsUnited||!hero.InUpperRealm||!Defiance.Ready(hero)||hero.Road!=Road.Defiance)return "Choose Defiance and meet the Three Bodies requirements first.";
     return Defiance.CannotUnite(world,hero)??Advance();});
    b.GetChild<Button>(-1).TooltipText="Use the Defiance breakthrough after all required paths reach their peak.";
    Run107(b,"Advance road realm","Take one more step on a road already entered.",()=>hero.IsUnited||hero.Faithful?Advance():"Enter the advanced road first.");
   });
  }
  void Image107(Node p){
   var s=Field107(p,"Dharma stage","Image107",hero.DharmaStage,0,4,"Choose the image stage. Higher stages require a matching realm.");
   string Apply(int stage){if(DharmaImages.CannotHave(hero) is string reason)return reason;
    while(stage>0&&DharmaImages.StageRealm[stage]>DharmaImages.RealmOf(hero))stage--;
    hero.DharmaStage=stage;hero.DharmaXp=DharmaImages.StageXp[stage];s.Value=stage;return DharmaImages.StageName(stage);}
   Run107(p,"Set image stage","Apply the chosen stage and its corresponding experience.",()=>Apply((int)s.Value));
   Run107(p,"Advance image","Raise the Dharma Image one eligible stage.",()=>Apply(Math.Min(hero.DharmaStage+1,4)));
   Run107(p,"Max eligible image","Raise the image to the highest stage allowed by your realm.",()=>Apply(4));
  }
  void Insight107(Node p){
   Mult107(p,"Dao insight","Multiply positive insight credited through the character's Dao training.");
   Switch(p,"Instant Dao insight","Raise the Dao to 100 on the next positive insight. Other paths stay unchanged.");
   Run107(p,"Release devotion","Clear your current Dao commitment and restore normal limits.",()=>{hero.DevotedDao=null;hero.ModNoLimit=false;return "Devotion cleared.";});
  }
  void Arts107(Node p){
   Switch(p,"Stay Saint","Restore all profession levels to 100 at each monthly update.");
   Switch(p,"Masterpiece crafting","Force the masterpiece chance for eligible player crafts.");
   Switch(p,"Perfect craft quality","Raise the quality of new player crafts to 100%.");
   Switch(p,"Instant art learning","Shorten learning and attunement to the minimum duration.");
   Switch(p,"Instant art mastery","Give full mastery progress for each positive practice or battle gain.");
   Switch(p,"Ignore comprehension","Pass comprehension checks for techniques.");
   Switch(p,"Safe copying","Eliminate strain chance on copied techniques.");
   Switch(p,"No forbidden costs","Skip the price paid for forbidden techniques.");
   Switch(p,"No demonic toll","Suppress karma and infamy charges from creating demonic arts.");
   Switch(p,"Sure art creation","Guarantee the roll for a valid art design. Other requirements still apply.");
   Switch(p,"Safe tempering","Clear accumulated backlash when the manual tempering game finishes.");
   Switch(p,"Perfect tempering","Use a perfect score when settling a tempering minigame.");
   var art=Search(p,"Edit107","Search your learned techniques…",hero.Techniques.Select(x=>world.Techniques.GetValueOrDefault(x.TechniqueId)).Where(x=>x!=null),x=>x.Name);
   Note(p,"Refine creates a personal copy. Other characters keep the original art.");
   var grade=Field107(p,"New grade","NewArt107",7,1,7,"Grade of the new copy. The original remains available.");
   var safe=Check(p,"Remove forbidden and demonic traits",true);safe.TooltipText="Clear forbidden costs and demonic status on the new copy.";
   Run107(p,"Refine personal art","Create a full-quality copy with no comprehension requirement.",()=>{
    var t=Require(art());var copy=t.Clone();copy.Id=0;copy.CreatorId=hero.Id;
    copy.Name=t.Name+" · Refined";copy.Grade=(int)grade.Value;copy.Quality=1;copy.ComprehensionRequired=0;
    if(safe.ButtonPressed){copy.Forbidden=ForbiddenCost.None;copy.Demonic=false;}
    world.AddTechnique(copy);hero.Techniques.Add(new KnownTechnique{TechniqueId=copy.Id,Mastery=100});return copy.Name;});
   Risk(p,"Forget technique",()=>ArtCreation.Forget(world,hero,Require(art()).Id));p.GetChild<Button>(-1).TooltipText="Forget the selected technique through the game's removal rules.";
  }
  void Sect107(Node p){
   var f=world.FactionOf(hero);if(f==null){Note(p,"Join a sect or clan to edit standing.");return;}
   var mandate=Field107(p,"Mandate","Mandate107",f.Mandate,-50,50,"Adjust the leadership record used for elder approval.");
   var face=Field107(p,"Face","Face107",f.Face,-500,1000,"Set how this house is regarded by other factions.");
   Run107(p,"Apply standing","Change the current faction's mandate and face.",()=>{if(world.FactionOf(hero)!=f)return "Reopen this section after changing factions.";f.Mandate=(int)mandate.Value;f.Face=(int)face.Value;return "Standing updated.";});
   Switch(p,"Free sect exchange","Pay no contribution for library techniques or treasury items.");
   Switch(p,"Open promotion trials","Remove realm restrictions when asking for a promotion trial.");
   Mult107(p,"Contribution gain","Multiply positive changes to the player's contribution balance.");
  }
 }
}
public static partial class Stacks {
 public static double Inspired107(double chance,Character c)=>Math.Clamp(chance*SixValue(c,"Enlightenment chance"),0,1);
 public static int Learn107(int n,Character c)=>Has(c,"Instant art learning")?Math.Min(n,1):n;
 public static bool Understand107(bool ok,Character c)=>ok||Has(c,"Ignore comprehension");
 public static double Copy107(double n,Character c)=>Has(c,"Safe copying")?0:n;
 public static double Train107(double value,World w,Character c)=>value>0&&Has(c,"Instant art mastery")?100:value;
 public static double Master107(double n,Character c)=>Has(c,"Masterpiece crafting")?1:n;
 public static int Exchange107(int price,Faction f,Character c)=>Has(c,"Free sect exchange")?0:price;
 public static double Insight107(Character c,double value)=>value<=0?value:Has(c,"Instant Dao insight")?Math.Max(value,100):value*SixValue(c,"Dao insight");
 public static int Merit107(Character c,int n)=>n>c.Contribution&&c.ModFive!=null?(int)Math.Clamp(c.Contribution+((double)n-c.Contribution)*SixValue(c,"Contribution gain"),0,int.MaxValue):n;
}
